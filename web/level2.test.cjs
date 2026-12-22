// Replay the second platforming level at 50 Hz using only keyboard inputs.
const assert = require("node:assert/strict");
const fs = require("node:fs");
const Simulation = require("./simulation.js");
const api = new WebAssembly.Instance(
    new WebAssembly.Module(fs.readFileSync(__dirname + "/dist/game.wasm"))
).exports;
api._initialize();
const data = fs.readFileSync(__dirname + "/dist/data.js", "utf8");
const game = JSON.parse(data.slice(data.indexOf("{"), data.lastIndexOf("}") + 1));
const sim = new Simulation(api, game.levels[8]);
let state = sim.state, ticks = 0, events = 0;

function step(dx = 0, dy = 0, space = 0, sprint = 0, compass = 0) {
    events |= sim.tick(dx, dy, space, sprint, compass);
    state = sim.state;
    ticks++;
    assert(!(events & 64), "Unexpected respawn at tick " + ticks);
}

function wait(n) {
    for (let i = 0; i < n; ++i) step();
}

function move(target, jump = false, sprint = false) {
    const dir = Math.sign(target - state[0]);
    for (let i = 0; (target - state[0]) * dir > .04; ++i) {
        assert(i < 200, "Blocked moving toward " + target);
        step(dir, 0, jump && !i ? 2 : 0, sprint);
    }
}

function stop(n = 1) {
    // Tap the opposite key to brake via InputManager's axis snap.
    step(-Math.sign(state[2]));
    wait(n);
}

function land() {
    stop();
    for (let i = 0; i < 120 && !state[9] && !state[15]; ++i) step();
    assert(state[9] || state[15], "Failed to land at tick " + ticks);
}

function goTo(x, y) {
    // At 22 units per second the maximum top-down step is .44 units.
    const direction = d => Math.abs(d) < .225 ? 0 : Math.sign(d);
    for (let i = 0; i < 500; ++i) {
        const dx = direction(x - state[0]), dy = direction(y - state[1]);
        if (!dx && !dy) return;
        step(dx, dy);
    }
    throw Error("Blocked toward " + [x, y]);
}

// Clear the dynamite and zigzag up the ledges at the cave entrance.
move(-76.7);
move(-68.4, true);
move(-60.3, true); stop(13);
move(-49, true, true);
move(-40.4, true, true); land();
move(-38.7, true); land();
move(-42.3, true); land();
move(-41.4); move(-37.8, true); land();
move(-42, true); land();
move(-45.3, true); land();
move(-39.1, true, true); land();
move(-33, true); land();
move(-28.5, true); land();

assert.equal(state[11], 1, "Missed entry");
step(0, 0, 0, 0, 1);
assert(state[4], "Failed to enter maze");
for (const point of [
    [-279, -86], [-256, -86], [-256, -84], [-242, -84], [-242, -18],
    [-241, -18], [-241, 34], [-243, 34], [-243, 36], [-247, 36],
    [-247, 54], [-242, 54], [-242, 72], [-294, 72], [-294, 53]
]) goTo(...point);
assert(state[7] && (events & 4), "Missing key");
goTo(-294, 75);
goTo(-225, 75);
assert.equal(state[11], 2, "Missed exit");
step(0, 0, 0, 0, 1);
assert(!state[4], "Failed to exit maze");

// Clear the cactus columns, resting for stamina between sprints.
move(-9.8); land();
move(-4, true, true); land();
move(3.6, true, true); land(); wait(330);
move(12, true, true); land();
move(20, true, true); land();
move(30, true, true); land(); wait(400);
move(35.8, true); land();
move(44, true, true); land();
move(50); move(59.8, true, true); land(); wait(340);
move(67.6, true, true); land();
move(76, true, true); land();
move(83, true); land();

// Drop to the dynamite tunnel and jump repeatedly to escape the sand.
move(91.5); land();
move(80.4);
assert(state[13] > 80, "Missed tunnel checkpoint");
move(72, true); land();
assert(events & 1024, "Missed quicksand");
for (let i = 0; i < 26; ++i) step(1, 0, i % 6 === 0 ? 2 : 0);
move(81); land();
move(84); move(92, true);
move(97); move(105, true); land();
move(116, true); land();

// Cross the long stretch of quicksand and run through the gate.
move(118.7);
move(125.5, true);
move(133, true); land();
move(137, true); land();
move(145.3, true, true);
move(151, true, true); land();
move(152);
move(166, true, true);
move(174.85, true, true);
move(205, true);
assert(events & 8, "Gate never opened");
assert(events & 512, "Level did not finish");
console.log("Level two finished after", ticks, "ticks with", state[5], "HP.");
