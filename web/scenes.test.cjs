// Test the shipped scripts with their generated dialogue and puzzle parameters.
const assert = require("node:assert/strict");
const fs = require("node:fs");
const vm = require("node:vm");
const file = name => __dirname + "/dist/" + name;
let next = 0, held;
const context = vm.createContext({
    nextScene: () => ++next, sound() {}, down: code => held === code,
    hasSave: () => false, newGame: () => ++next, mouse: {x:0, y:0}
});
for (const script of ["data", "dialogue", "story", "puzzles"]) {
    vm.runInContext(fs.readFileSync(file(script + ".js"), "utf8"), context);
}
const {GAME, STORY} = vm.runInContext("({GAME, STORY})", context);
assert.deepEqual(Buffer.from(GAME.localWasm, "base64"), fs.readFileSync(file("game.wasm")));
assert.equal(GAME.tracks.length, 11);
for (const name of [...GAME.tracks, ...GAME.images]) assert(fs.existsSync(file("assets/" + name)), name);
context.makeStory(0).click(640,407);
assert.equal(next, 1);

let sentences = 0;
for (const scene of [1,3,5,7,9,10]) {
    const story = context.makeStory(scene);
    const {background, lines} = STORY[scene];
    assert(GAME.images.includes(background));
    const before = next;
    for (const [speaker, portrait, text] of lines) {
        assert(speaker && text && GAME.images.includes(portrait));
        story.key("Space");
        sentences++;
    }
    for (const end of STORY[scene].ends) story.key("Space");
    assert.equal(next, before);
    story.key("Space");
    assert.equal(next, before + 1);
}
assert.equal(sentences, 176);
const chapel = context.makePuzzle(2);
function hold(code, seconds) {
    held = code;
    chapel.key(held);
    for (let i = 0; i < 60 * seconds; i++) chapel.update(1/60);
    held = undefined;
}
hold("KeyA", 1);
chapel.key("ControlLeft");
hold("KeyA", 7);
hold("KeyD", .08);
hold("", 1);
for(let i=0;i<41;i++) {
    chapel.key("KeyX");
    hold("", .1);
}
chapel.key("KeyR");
chapel.click(640,645);
assert.equal(next, 8, "The beam must reach the window");
const saloon = context.makePuzzle(6);
saloon.click(481,193);
saloon.click(640,665);
assert.equal(next, 8);
saloon.key("Space");
for (const point of [[376,193],[799,193],[904,193],[481,369],[904,369],[693,545]]) {
    saloon.click(...point);
}
saloon.click(640,665);
assert.equal(next, 9, "All six shelves must match");
console.log("Assets, title, six cutscenes and both puzzle solutions passed.");
