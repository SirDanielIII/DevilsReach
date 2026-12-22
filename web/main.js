"use strict";
const canvas = document.querySelector("canvas"), ctx = canvas.getContext("2d");
const held = new Set(), mouse = {x:-1, y:-1}, down = code => held.has(code);
const images = new Map(), img = name => images.get(name);
let wasm, scene = 0, game, paused = false, previous = 0;

const saveName = "devils-reach.web.v1";
let progress = null;
try {
    const data = JSON.parse(localStorage.getItem(saveName));
    if (Number.isInteger(data?.scene) && data.scene > 0 && data.scene < 11) progress = data;
} catch { /* Private browsing can block storage. Keep saves for this session. */ }
function saveGame(data) {
    progress = {scene, ...data};
    try { localStorage.setItem(saveName, JSON.stringify(progress)); } catch {}
}
function hasSave() { return !!progress; }
function newGame() { enter(1); }
function continueGame() { enter(progress?.scene ?? 1, progress ?? {}); }
function nextScene() { enter((scene + 1) % GAME.tracks.length); }

const music = new Audio(), effects = new Set();
music.loop = true;
music.volume = .32;
function sound(name) {
    if (paused) return;
    const audio = new Audio("assets/" + name);
    audio.volume = .55;
    effects.add(audio);
    audio.onended = () => effects.delete(audio);
    audio.play().catch(audio.onended);
    return () => {
        audio.pause();
        effects.delete(audio);
    };
}
function stopEffects() {
    for (const audio of effects) audio.pause();
    effects.clear();
}
function playMusic() {
    if (music.paused && music.src)
        music.play().catch(() => {}); // Browsers may wait for the first gesture.
}
// QuitMenuController pauses via timeScale. Escape toggles the panel.
// Only the original QuitToMainMenu button remains on the panel.
function onMainMenu(x, y) {
    return Math.abs(x - 640) < 99.26 && Math.abs(y - 321.33) < 21.44;
}
function drawPause() {
    ctx.fillStyle = "rgba(0,0,0,.6862745)";
    ctx.fillRect(0, 0, 1280, 720);
    const file = onMainMenu(mouse.x, mouse.y) ? "story_button_1_hover.png" : "story_button_1.png";
    ctx.drawImage(img(file), 540.74, 299.89, 198.52, 42.88);
    ctx.font = "19.4px Roadstore";
    ctx.textAlign = "center";
    ctx.textBaseline = "middle";
    ctx.fillStyle = "#b0732a";
    ctx.fillText("main menu", 640, 321.33);
}

async function loadImage(name) {
    if (images.has(name)) return;
    const image = new Image();
    image.src = "assets/" + name;
    try { await image.decode(); }
    catch { throw Error("Missing or invalid image " + name); }
    images.set(name, image);
}
async function enter(index, save = {}) {
    stopEffects();
    scene = index;
    game = null;
    held.clear();
    paused = false;
    music.src = "assets/" + GAME.tracks[index];
    playMusic();
    // Keep the current frame visible until the next scene is ready.
    const files = GAME.images.filter(name =>
        name.startsWith("story_button") || name.startsWith("abigail_") ||
        (name.startsWith("story_") ? index === 0 || STORY[index] || GAME.levels[index] :
         name.startsWith("puzzle_") ? index === 2 || index === 6 : GAME.levels[index]));
    await Promise.all(files.map(loadImage));
    game = GAME.levels[index] ? makePlatform(index,save) :
        index === 2 || index === 6 ? makePuzzle(index) : makeStory(index);
    if (index) saveGame(save);
    previous = performance.now();
}

function pointer(e) {
    const box = canvas.getBoundingClientRect();
    mouse.x = (e.clientX-box.left)*1280/box.width;
    mouse.y = (e.clientY-box.top)*720/box.height;

}
canvas.addEventListener("pointermove",pointer);
canvas.addEventListener("pointerdown",e => {
    if (e.button || !game) return;
    canvas.focus();
    playMusic();
    pointer(e);
    if (!paused) game.click(mouse.x, mouse.y);
    else if (onMainMenu(mouse.x, mouse.y)) {
        game.save?.();
        enter(0);
    }
});
window.addEventListener("keydown",e => {
    if (e.altKey || e.metaKey || e.ctrlKey && !e.code.startsWith("Control")) return;
    const code = e.code;
    if (code.startsWith("Arrow") || code === "Space") e.preventDefault();
    if (e.repeat || !game) return;
    playMusic();
    if (code === "Escape" && scene) {
        held.clear();
        paused = !paused;
        return;
    }
    if (paused) return;
    held.add(code);
    game.key(code);
});
window.addEventListener("keyup",e => held.delete(e.code));
window.addEventListener("blur", () => held.clear());
function frame(now) {
    const dt = Math.min(.1, Math.max(0, (now-previous)/1000));
    previous = now;
    if (!paused) game?.update(dt);
    if (game) {
        ctx.save();
        ctx.fillStyle = "#30180e";
        ctx.fillRect(0,0,1280,720);
        game.draw(ctx);
        if (paused) drawPause();
        ctx.restore();
    }
    requestAnimationFrame(frame);
}
async function boot() {
    let bytes;
    if (location.protocol === "file:") {
        bytes = Uint8Array.from(atob(GAME.localWasm), c => c.charCodeAt(0));
    } else {
        const response = await fetch("game.wasm");
        if (!response.ok) throw Error("WebAssembly download failed.");
        bytes = await response.arrayBuffer();
    }
    const result = await WebAssembly.instantiate(bytes);
    wasm = result.instance.exports;
    wasm._initialize();
    await Promise.all(["Western","Poppins","Roadstore"].map(f => document.fonts.load("24px " + f)));
    await enter(0);
    requestAnimationFrame(frame);
}
boot().catch(console.error);
