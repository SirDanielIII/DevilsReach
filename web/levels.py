"""Convert the two Unity levels and their prefab overrides to browser data."""
from functools import lru_cache
from math import atan2, degrees
from pathlib import Path
import re
import yaml
from PIL import Image

ASSETS = Path(__file__).resolve().parents[1] / 'ABIGAIL' / 'Assets'


def read(path):
    doc = re.split(r'^--- !u!\d+ &(-?\d+).*$', path.read_text(encoding='utf-8-sig'), flags=re.M)
    loader = getattr(yaml, 'CSafeLoader', yaml.SafeLoader)
    return {int(i): next(iter(yaml.load(s, Loader=loader).items()))
            for i, s in zip(doc[1::2], doc[2::2])}


def paths():
    result = {}
    for meta in ASSETS.rglob('*.meta'):
        with meta.open(encoding='utf-8-sig') as f:
            m = re.search('guid: (\\w+)', f.read(150))
        if m:
            result[m[1]] = meta.with_suffix('')
    return result

def level(number, files):
    scene = read(ASSETS / 'Scenes' / f'Level{number}.unity')

    @lru_cache(None)
    def world(i):
        if not i:
            return 0, 0, 1, 1, ''
        _, v = scene[i]
        x, y, w, h, path = world(v['m_Father']['fileID'])
        pos, scale = v['m_LocalPosition'], v['m_LocalScale']
        name = scene[v['m_GameObject']['fileID']][1]['m_Name']
        return x+w*pos['x'], y+h*pos['y'], w*scale['x'], h*scale['y'], path+'/'+name

    def override(instance):
        props = prefab(instance['m_SourcePrefab']['guid']).copy()
        for m in instance['m_Modification']['m_Modifications']:
            name = m['propertyPath']
            props[name] = m['objectReference'] if name == 'm_Sprite' else m['value']
        return props

    @lru_cache(None)
    def prefab(guid):
        data = read(files[guid])
        props = {}
        for t, v in data.values():
            if t == 'PrefabInstance':
                return override(v)
            if t == 'Transform' and not v['m_Father']['fileID']:
                for k in ('m_LocalPosition', 'm_LocalScale', 'm_LocalRotation'):
                    props.update({k+'.'+a: b for a, b in v[k].items()})
            if t == 'SpriteRenderer':
                props.update({k: v[k] for k in ('m_Sprite','m_SortingOrder','m_FlipX','m_FlipY')})
            if t == 'BoxCollider2D' and 'm_Size.x' not in props:
                props.update({'m_Size.'+a: b for a, b in v['m_Size'].items()})
                props.update({'m_Offset.'+a: b for a, b in v['m_Offset'].items()})
        return props

    @lru_cache(None)
    def sprite_size(path):
        if not path:
            return 1, 1
        with Image.open(path) as image:
            return image.width / 100, image.height / 100

    objects = []
    # Added colliders distinguish maze walls from background rock sprites.
    added = {scene[v['m_GameObject']['fileID']][1]['m_PrefabInstance']['fileID']
             for t,v in scene.values() if t == 'BoxCollider2D' and 'm_GameObject' in v}
    for i,(t,v) in scene.items():
        if t == 'MonoBehaviour' and 'respawnPosition' in v:
            pad = v['respawnPosition']
            objects.append(dict(kind='pad', x=pad['x'], y=pad['y'], w=0, h=0, top=False))
        if t == 'Transform' and 'm_Father' in v:
            x, y, w, h, path = world(i)
            name = path.split('/')[-1]
            if name.startswith(('TransitionZone_', 'TransitionZoneTop_', 'Checkpoint1', 'Checkpoint2', 'TumbleweedSpawnPoint')):
                kind = ('zone' + name[-1] if name.startswith('Transition') else
                        'checkpoint' if name.startswith('Checkpoint') else 'weed')
                objects.append(dict(kind=kind, x=x, y=y, w=w, h=h, top='Top' in name))
        if t != 'PrefabInstance':
            continue
        props = override(v)
        if not props.get('m_IsActive', 1):
            continue
        name = files[v['m_SourcePrefab']['guid']].stem
        x,y,w,h,path = world(v['m_Modification']['m_TransformParent']['fileID'])
        x += w*props['m_LocalPosition.x']
        y += h*props['m_LocalPosition.y']
        w *= props['m_LocalScale.x']
        h *= props['m_LocalScale.y']
        sprite = files.get(props['m_Sprite'].get('guid'))
        sw, sh = sprite_size(sprite)
        # A number of rocks are flipped around X/Y. Use the full rotation
        # when locating their colliders independently of the sprite centers.
        qx, qy, qz, qw = (props['m_LocalRotation.'+a] for a in 'xyzw')
        xx, xy = 1-2*(qy*qy+qz*qz), 2*(qx*qy-qw*qz)
        yx, yy = 2*(qx*qy+qw*qz), 1-2*(qx*qx+qz*qz)
        angle = round(degrees(atan2(yx, xx))) % 360
        if xx*yy < xy*yx:
            sh = -sh
        ox, oy = w*props.get('m_Offset.x',0), h*props.get('m_Offset.y',0)
        kind = name.split()[0].lower()
        if kind.startswith('butte'):
            kind = 'decor' if 'Bottom' in name and i not in added else 'rock'
        if kind.startswith('cactus'):
            kind = 'cactus'
        if name == 'Player (Top)':
            continue
        # Both cave maps are placed west of the side-view worlds (which
        # start at x=-116). Some cave walls and keys are parented elsewhere.
        objects.append(dict(kind=kind,x=x,y=y,top='TopDown' in path or x < -160,
                            cx=x+xx*ox+xy*oy, cy=y+yx*ox+yy*oy,
                            w=abs(w)*props.get('m_Size.x',sw),h=abs(h)*props.get('m_Size.y',abs(sh)),
                            sprite=sprite.name if sprite else None, angle=angle,
                            sw=w*sw*(-1 if props.get('m_FlipX') else 1),
                            sh=h*sh*(-1 if props.get('m_FlipY') else 1),
                            order=props.get('m_SortingOrder',0)))
    pad = next(o for o in objects if o['kind']=='pad')
    pad['px'], pad['py'], pad['w'], pad['h'], _ = next(
        world(i) for i,(tag,v) in scene.items()
        if tag == 'Transform' and 'm_Father' in v and world(i)[4].endswith('/Respawn Pad'))
    return sorted(objects,key=lambda o:o.get('order',0))

