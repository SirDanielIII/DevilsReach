// Check the player values serialized in the Unity Player prefab and TimeManager.
const assert = require("node:assert/strict");
const fs = require("node:fs");
const Simulation = require("./simulation.js");
const api = new WebAssembly.Instance(
    new WebAssembly.Module(fs.readFileSync(__dirname + "/dist/game.wasm"))
).exports;
api._initialize();
const data = fs.readFileSync(__dirname + "/dist/data.js", "utf8");
const game = JSON.parse(data.slice(data.indexOf("{"), data.lastIndexOf("}") + 1));
for (const objects of Object.values(game.levels)) {
    for (const o of objects) assert(o.w>0 && o.h>0, "Invalid collider for " + o.kind);
}
const level = game.levels[4];
function spawn() {
    const sim = new Simulation(api, level);
    for (let i=0; i<100; ++i) sim.tick(0,0,0,0,0);
    assert.equal(sim.state[9], 1);
    return sim;
}
function close(actual, expected) {
    assert(Math.abs(actual-expected)<.001, actual + " expected " + expected);
}
const player = spawn();
player.tick(1,0,0,0,0);
close(player.state[2], 8 * 3 * .02);
for(let i=0; i<18; i++) player.tick(1,0,0,0,0);
close(player.state[2], 8);
player.tick(1,0,0,1,0);
close(player.state[2], 10);
close(player.state[6], 100 - 30 * .02);

function airborne(held) {
    const sim = spawn();
    const arc = [];
    for(let i=0; i<50; i++) {
        const events = sim.tick(0,0,i === 0 ? 2 : held,0,0);
        if (i===0) assert(events & 1);
        if (sim.state[9]) break;
        arc.push(sim.state[1]);
        if (i<=10) close(sim.state[3], 10 + i*.1 - 9.81*3.5*.02);
    }
    return arc;
}
const tap = airborne(0);
assert(tap.length > 25);
assert.deepEqual(tap, airborne(1), "Releasing Space must not cut the jump short");
const checkpoint = level.findIndex(o=>o.kind==="checkpoint");
const resumed = new Simulation(api,level,{checkpoint,hp:2,stamina:37,key:true});
close(resumed.state[0],level[checkpoint].x);
close(resumed.state[1],level[checkpoint].y);
assert.deepEqual([...resumed.state.slice(5,8)],[2,37,1]);
console.log("Input, sprint, jump, colliders and checkpoint restore passed.");
