// Simulation in Unity world units. The browser supplies scene objects in build
// order and reads a compact render snapshot after each fixed time step.
#define EXPORT(name) extern "C" __attribute__((export_name(#name)))
namespace {
constexpr float dt = .02f;
enum Kind { Ground, Rock, Cactus, Spider, Weed, Dynamite, Sand, Key, Gate,
            Checkpoint, Entry, Exit, Player, Decoration, Pad };
enum Event { Jump=1, Damage=2, Collect=4, Open=8, Switch=16, Save=32,
             Respawn=64, Boom=128, Roll=256, Finish=512, Sink=1024 };

struct Body {
    int type, top;
    float x, y, w, h; // half extents
    float startX, startY, timer, vy, vx;
    bool touching;
    bool solid() const { return type == Rock || type == Ground; }
};
constexpr int maxObjects = 2048;
Body bodies[maxObjects];
int count, start, checkpoint, gate, pad, zones[2][2], events;
float x,y,vx,vy,stamina,axis,cooldown,sinking,knockback;
int jumpTicks;
int hp, top, zone;
bool hasKey, open, grounded, sprint;

float absf(float a) { return __builtin_fabsf(a); }
float minf(float a,float b) { return a<b?a:b; }
float maxf(float a,float b) { return a>b?a:b; }
bool near(const Body &b, float w, float h) {
    return absf(x-b.x)<b.w+w && absf(y-b.y)<b.h+h;
}
void resetPlayer() {
    x=bodies[checkpoint].startX;
    y=bodies[checkpoint].startY;
    hp=3;
    stamina=100;
    top=zone=0;
    grounded=sprint=open=false;
    jumpTicks=0;
    vx=vy=axis=cooldown=sinking=knockback=0;
    for(int i=0;i<count;i++) {
        Body &b=bodies[i];
        if(b.type==Pad) continue;
        b.x=b.startX;
        b.y=b.startY;
        b.timer=b.vy=b.vx=0;
        b.touching=false;
    }
    events|=Respawn;
}

// Resolve each axis separately. Small seams in tiled platforms should
// neither catch Abigail's feet nor let her slip through adjacent blocks.
void moveAxis(float &px,float &py,float w,float h,float dist,bool vertical,int layer) {
    if (!dist) return;
    float &p=vertical?py:px;
    float target=p+dist;
    for(int i=0;i<count;i++) {
        const Body &b=bodies[i];
        if (b.top!=layer || !(b.solid() || (b.type==Gate && !hasKey))) continue;
        if (vertical ? absf(px-b.x)>=w+b.w-.001f : absf(py-b.y)>=h+b.h-.001f) continue;
        float r=vertical?h+b.h:w+b.w;
        float c=vertical?b.y:b.x;
        if(dist>0 && p<=c-r+.001f) target=minf(target,c-r);
        if(dist<0 && p>=c+r-.001f) target=maxf(target,c+r);
    }
    p=target;
}

void move(int dx,int dy,int jump,int run) {
    if(top) {
        float speed=(dx && dy) ? 15.556f : 22.f;
        vx=dx*speed;
        vy=dy*speed;
        moveAxis(x,y,1,1,vx*dt,false,1);
        moveAxis(x,y,1,1,vy*dt,true,1);
        return;
    }
    // InputManager.asset specifies snap and 3 units/s for both sensitivity and gravity.
    if(dx*axis<0) axis=0;
    axis+=maxf(-3*dt,minf(3*dt,dx-axis));
    if(!sprint && (cooldown-=dt)<=0) stamina=minf(100,stamina+15*dt);
    if(run && grounded) sprint=true;
    if(sprint) {
        stamina=maxf(0,stamina-30*dt);
        if(!run || !stamina) { sprint=false; cooldown=1.5f; }
    }
    if(knockback<=0) {
        vx=axis*(sprint?10.f:8.f);
        if(jump==2 && (grounded || sinking)) {
            if(sinking) { vy=2; jumpTicks=3; }
            else { events|=Jump; jumpTicks=11; }
        }
    } else knockback-=dt;
    // ContinueJump uses elapsed time independently of Space release.
    if(sinking) {
        if(!jumpTicks) vy=-.35f;
    } else {
        if(jumpTicks) vy=(10+(11-jumpTicks)*.1f)*(sprint?1.05f:1);
        vy=maxf(vy-9.81f*3.5f*dt,-100);
    }
    if(jumpTicks) --jumpTicks;
    const float w=.4f,h=1.f;
    moveAxis(x,y,w,h,vx*dt,false,0);
    float nextY=y+vy*dt;
    moveAxis(x,y,w,h,vy*dt,true,0);
    grounded=false;
    if(absf(y-nextY)>.00001f) {
        grounded=vy<0;
        vy=0;
    }
}

void hurt(int n=1) {
    hp-=n;
    events|=Damage;
}

void chase(Body &b) {
    float dx=x-b.x,dy=y-b.y;
    float distance=__builtin_sqrtf(dx*dx+dy*dy);
    if(distance>25 || distance<.1f) return;
    // Stop the chase at a wall, just like SpiderChase's line-of-sight ray.
    for(int i=0;i<count;i++) {
        auto &wall=bodies[i];
        if(!wall.top || !wall.solid()) continue;
        float cx=wall.x-b.x,cy=wall.y-b.y;
        if(absf(cx-dx/2)>wall.w+absf(dx/2) || absf(cy-dy/2)>wall.h+absf(dy/2)) continue;
        if(absf(cx*dy-cy*dx)<=wall.w*absf(dy)+wall.h*absf(dx)) return;
    }
    moveAxis(b.x,b.y,.7f,.7f,dx*dt*10/distance,false,1);
    moveAxis(b.x,b.y,.7f,.7f,dy*dt*10/distance,true,1);
}

void interact() {
    zone=0;
    bool sand=false;
    for(int i=0;i<count;i++) {
        Body &b=bodies[i];
        if(b.top!=top) continue;
        switch(b.type) {
        case Entry: case Exit:
            // The second cave's entry extends to the lip of the upper ledge.
            if(near(b,top?2:.4f,top?1.5f:(b.y>10 && b.type==Entry ? 2.25f : 1.f)))
                zone=b.type-Entry+1;
            break;
        case Checkpoint:
            if(near(b,.4f,1) && checkpoint!=i) {
                checkpoint=i;
                events|=Save;
            }
            break;
        case Key:
            if(!hasKey && near(b,top?1.8f:.55f,1.2f)) {
                hasKey=true;
                events|=Collect|Save;
            }
            break;
        case Gate:
            if(absf(x-b.x)>7) open=false;
            if(hasKey && !open && absf(x-b.x)<=7) { open=true; events|=Open; }
            if(open && x>b.x+6) events|=Finish;
            break;
        case Cactus: case Spider: {
            if(b.type==Spider) chase(b);
            bool hit=b.type==Spider ? near(b,.9f,.9f) : near(b,top?.6f:.06f,.68f);
            if(hit && !b.touching) {
                hurt();
                float speed=__builtin_sqrtf(vx*vx+vy*vy);
                if(!top && knockback<=0 && speed>0) {
                    vx*=-8/speed;
                    vy*=-8/speed;
                    knockback=.1f;
                }
            }
            b.touching=hit;
            break;
        }
        case Weed:
            if(!b.timer && b.x>x && b.x-x<15 && b.y>y-1) {
                b.timer=dt;
                events|=Roll;
            }
            if(b.timer>0 && b.y>-20) {
                b.timer+=dt;
                if(b.vx>-6) b.vx-=6*dt;
                moveAxis(b.x,b.y,.72f,.72f,b.vx*dt,false,0);
                b.vy-=9.81f*dt;
                float next=b.y+b.vy*dt;
                moveAxis(b.x,b.y,.72f,.72f,b.vy*dt,true,0);
                if(b.y>next) b.vy*=-.8f;
                if(near(b,.65f,1.2f) && knockback<=0) {
                    vx=-14; vy=1.3f; knockback=.2f;
                }
            }
            break;
        case Dynamite:
            if(!b.timer && near(b,.45f,1)) b.timer=dt;
            if(b.timer>0 && b.timer<1) {
                b.timer+=dt;
                if(b.timer>=.5f && b.timer<.5f+dt) {
                    events|=Boom;
                    if(near(b,.85f,1.3f)) hurt(3);
                }
            }
            break;
        case Sand:
            if(near(b,.4f,1)) {
                sand=true;
                if(!sinking) events|=Sink;
                sinking+=dt;
                if(sinking>2) {hurt(); sinking=dt;}
            }
            break;
        }
    }
    if(!sand) sinking=0;
    if(hp<=0 || (!top && y < -10)) resetPlayer();
}

void changeView() {
    if(!zone) {
        if(!top && !hasKey && absf(x-bodies[gate].x)<=7 && near(bodies[pad],.4f,1)) {
            // RespawnPad returns the player to the key area without healing.
            x=bodies[pad].startX;
            y=bodies[pad].startY;
            for(int i=0;i<count;i++) {
                auto &b=bodies[i];
                if(b.type==Weed || b.type==Dynamite) {
                    b.x=b.startX; b.y=b.startY;
                    b.timer=b.vy=b.vx=0;
                }
            }
            events|=Respawn;
        }
        return;
    }
    top=1-top;
    const Body &target=bodies[zones[top][zone-1]];
    x=target.x;
    y=target.y;
    if(!top) {
        float floor=-100;
        for(int i=0;i<count;i++) {
            const Body &b=bodies[i];
            if(!b.top && b.solid() && absf(x-b.x)<b.w+.4f && b.y+b.h<=y)
                floor=maxf(floor,b.y+b.h);
        }
        y=floor+1;
    }
    vx=vy=axis=knockback=sinking=0;
    jumpTicks=0;
    grounded=false;
    events|=Switch;
}
}

EXPORT(clearLevel) void clearLevel() { count=0; }
EXPORT(addBody) void addBody(int kind,int layer,float px,float py,float w,float h) {
    if(count>=maxObjects) __builtin_trap();
    if(kind==Player) start=count;
    if(kind==Gate) gate=count;
    if(kind==Pad) pad=count;
    if(kind==Entry || kind==Exit) zones[layer][kind-Entry]=count;
    bodies[count++]={kind,layer,px,py,w/2,h/2,px,py,0,0};
}
EXPORT(beginLevel) void beginLevel(int saved,int key,int health,float energy,float padX,float padY) {
    checkpoint=start;
    if(saved>=0 && saved<count && bodies[saved].type==Checkpoint) checkpoint=saved;
    hasKey=key;
    resetPlayer();
    bodies[pad].x=padX;
    bodies[pad].y=padY;
    if(health>0 && health<=3) hp=health;
    if(energy>=0 && energy<=100) stamina=energy;
}
EXPORT(step) int step(int dx,int dy,int jump,int run,int use) {
    events=0;
    if(use) changeView();
    move(dx,dy,jump,run);
    interact();
    return events;
}
EXPORT(snapshot) float *snapshot() {
    static float data[16];
    data[0]=x; data[1]=y; data[2]=vx; data[3]=vy; data[4]=top;
    data[5]=hp; data[6]=stamina; data[7]=hasKey; data[8]=open;
    data[9]=grounded; data[10]=jumpTicks; data[11]=zone;
    data[12]=checkpoint; data[13]=bodies[checkpoint].startX; data[14]=bodies[checkpoint].startY;
    data[15]=sinking;
    return data;
}
EXPORT(entityX) float entityX(int i) {return bodies[i].x;}
EXPORT(entityY) float entityY(int i) {return bodies[i].y;}
EXPORT(timer) float timer(int i) {return bodies[i].timer;}
