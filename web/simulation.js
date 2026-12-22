// Keep in sync with Kind in game.cpp. Each body keeps its scene array index.
class Simulation {
    constructor(api, objects, save = {}) {
        this.api = api;
        api.clearLevel();
        const kinds = ["ground", "rock", "cactus", "spider", "weed", "dynamite",
            "quicksand", "key", "gate", "checkpoint", "zone1", "zone2", "player", "decor", "pad"];
        for (const o of objects) {
            const kind = o.sprite === "ground.png" || o.kind === "arrowprefab" ? "decor" : o.kind;
            const rotated = o.angle % 180 > 45 && o.angle % 180 < 135;
            if (!kinds.includes(kind)) throw new Error("Unknown level object " + kind);
            api.addBody(kinds.indexOf(kind), Number(o.top), o.cx ?? o.x, o.cy ?? o.y,
                rotated ? o.h : o.w, rotated ? o.w : o.h);
        }
        const pad = objects.find(o => o.kind === "pad");
        api.beginLevel(save.checkpoint ?? -1, Number(save.key || 0),
            save.hp ?? 3, save.stamina ?? 100, pad.px, pad.py);
        this.view = new Float32Array(api.memory.buffer, api.snapshot(), 16);
    }
    tick(dx, dy, jump, run, use) {
        return this.api.step(dx, dy, jump, run, use);
    }
    get state() {
        this.api.snapshot();
        return this.view;
    }
}
if (typeof module !== "undefined") module.exports = Simulation;
