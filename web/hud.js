// Match the World Space canvases' centered, wrapped TextMesh Pro labels.
function drawInstruction(c, label, x, y, scale) {
    const size = label.size * scale;
    c.font = (label.italic ? "italic " : "") + size + "px Poppins, sans-serif";
    c.fillStyle = label.colour;
    c.textAlign = "center";
    c.textBaseline = "alphabetic";
    const lines = [];
    for (const paragraph of label.text.split("\n")) {
        let row = "";
        for (const word of paragraph.split(" ")) {
            const next = row ? row + " " + word : word;
            if (row && c.measureText(next).width > label.width * scale) {
                lines.push(row);
                row = word;
            } else row = next;
        }
        lines.push(row);
    }
    // Poppins-Regular SDF's line height is 102 at a 68 point em.
    const first = y + size * .35 - (lines.length - 1) * size * .75;
    lines.forEach((line, i) => c.fillText(line, x, first + i * size * 1.5));
}

let keyIcon;
function hudKey() {
    if (!keyIcon) {
        const key = img("key.png");
        keyIcon = document.createElement("canvas");
        keyIcon.width = key.width;
        keyIcon.height = key.height;
        const c = keyIcon.getContext("2d");
        c.drawImage(key, 0, 0);
        c.globalCompositeOperation = "multiply";
        c.fillStyle = "#ffd700";
        c.fillRect(0, 0, key.width, key.height);
        c.globalCompositeOperation = "destination-in";
        c.drawImage(key, 0, 0);
    }
    return keyIcon;
}

function drawHUD(c, scene, state, X, Y, scale) {
    const {labels, bars, pad} = hudData[scene];
    const [x,,,,,health,stamina,hasKey] = state;
    const objects = GAME.levels[scene];
    const locked = !hasKey && Math.abs(x - objects.find(o => o.kind === "gate").x) <= 7;
    c.save();
    if (locked) {
        const ground = objects.find(o => o.kind === "ground" && Math.abs(o.x - pad.x) < o.w / 2);
        const top = pad.y + pad.h / 2;
        c.fillStyle = pad.colour;
        c.fillRect(X(pad.x - pad.w / 2), Y(top), pad.w * scale, (top - ground.y - ground.h / 2) * scale);
    }
    for (const label of labels) {
        if (label.locked && !locked) continue;
        const px = X(label.x), py = Y(label.y);
        if (Math.abs(px - 640) > 640 + label.width * scale / 2 || Math.abs(py - 360) > 520) continue;
        drawInstruction(c, label, px, py, scale);
    }
    c.scale(1280 / 1920, 720 / 1080);
    function barImage(rect, file) {
        c.drawImage(img(file), rect.x - rect.w / 2, rect.y - rect.h / 2, rect.w, rect.h);
    }
    function fill(rect, fraction) {
        c.fillStyle = rect.colour;
        c.fillRect(rect.x - rect.w / 2, rect.y - rect.h / 2, rect.w * fraction, rect.h);
    }
    barImage(bars.UIBarBackground, "hud_bar_background.png");
    fill(bars.HealthBar, health / 3);
    fill(bars.StaminaBar, Math.round(stamina) / 100);
    barImage(bars.UIBarBorder, "hud_bar_top.png");
    const key = bars.KeyUI;
    c.translate(key.x, key.y);
    c.rotate(key.angle);
    c.globalAlpha = hasKey ? 1 : .3;
    c.drawImage(hudKey(), -key.w / 2, -key.h / 2, key.w, key.h);
    c.restore();
}
