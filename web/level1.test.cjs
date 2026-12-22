// Deterministic input replay for the first platforming level, including the cave.
const assert = require("node:assert/strict");
const fs = require("node:fs");
const Simulation = require("./simulation.js");
const api = new WebAssembly.Instance(
    new WebAssembly.Module(fs.readFileSync(__dirname + "/dist/game.wasm"))
).exports;
api._initialize();
const data = fs.readFileSync(__dirname + "/dist/data.js", "utf8");
const game = JSON.parse(data.slice(data.indexOf("{"), data.lastIndexOf("}") + 1));
const sim = new Simulation(api, game.levels[4]);
let state = sim.state, ticks = 0, events = 0;

function step(dx = 0, dy = 0, space = 0, sprint = 0, compass = 0) {
    events |= sim.tick(dx, dy, space, sprint, compass);
    state = sim.state;
    ticks++;
    assert(!(events & 64), "Unexpected respawn at tick " + ticks);
}

function move(target, axis = 0) {
    const dir = Math.sign(target - state[axis]);
    const tolerance = state[4] ? .22 : .075;
    for (let i = 0; (target - state[axis]) * dir > tolerance; ++i) {
        assert(i < 500, "Blocked moving toward " + target + " on axis " + axis);
        step(axis === 0 ? dir : 0, axis === 1 ? dir : 0);
    }
}

function land() {
    for (let i = 0; i < 250 && !state[9]; ++i) step();
    assert(state[9], "Failed to land at tick " + ticks);
}

function jump(target, sprint = 0) {
    for (let i = 0; i < 100; ++i) {
        const offset = target - state[0];
        const dx = Math.abs(offset) < .08 ? -Math.sign(state[2]) : Math.sign(offset);
        step(dx, 0, i === 0 ? 2 : 0, sprint);
        if (state[9]) return;
    }
    throw Error("Missed jump toward " + target);
}

// Briefly reverse direction to brake before standing still.
function wait(ticks) {
    step(-Math.sign(state[2]));
    for (let i = 0; i < ticks; ++i) step();
}

land();
move(-74); jump(-66);
move(-64); jump(-61);
move(-53); jump(-45);
move(-44); jump(-41); jump(-37.5); jump(-31);
move(-20.4); jump(-13, 1);
move(-11); jump(-9); jump(-5);
move(-4.1); jump(2, 1); jump(9);
move(25); jump(33);
move(41.8); wait(120); jump(51, 1);
move(58); jump(63); move(64.1); jump(73, 1);
move(79.2); jump(87);

// Alternate between the two sides of the rock shaft to reach the key.
move(97.7); jump(101.6);
move(101.3); jump(96.7);
move(96.9); jump(101.6, 1);
move(101.3); jump(95);
move(92.3); jump(85);
move(83); jump(80.3); jump(76.2);
assert(state[7], "Missing key");
assert(events & 32, "Missing save");

jump(85, 1);
move(87); jump(95);
move(96.5); jump(102, 1); jump(109); jump(117, 1);
move(117.7); jump(124); move(124); jump(131);
jump(136); move(138); land(); jump(148); jump(155);
move(155.5); jump(167, 1); move(168); jump(175, 1);
// Recover stamina for the final set of gaps and rolling tumbleweeds.
wait(360);
move(176); jump(181);
move(181.7); jump(187);
move(187.9); jump(197, 1);
move(201.8); jump(212, 1);
jump(216); jump(224, 1); jump(231);
jump(234); jump(236); move(249);

step(0, 0, 0, 0, 1);
assert(state[4], "Failed to enter cave");
// Alternate horizontal and vertical runs through the cave.
const turns = [
    -222.5, -44, -293, -34, -232, -24, -265, -14, -282, -4, -293, 16,
    -282, 6, -272, 16, -253, 26, -260, 36, -228.5
];
turns.forEach((target, i) => move(target, i % 2));
assert.equal(state[11], 2, "Missed exit");
step(0, 0, 0, 0, 1);
assert(!state[4], "Failed to exit cave");
land();
move(270); jump(278); move(303);
assert(events & 8, "Gate never opened");
assert(events & 512, "Level did not finish");
console.log("Level one finished after", ticks, "ticks with", state[5], "HP.");
