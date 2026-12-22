// Coordinates follow the 1920 x 1080 Unity canvases. Menu buttons use the
// scaled RectTransforms in MainMenu.unity, including the small Credits toggle.
function makeStory(scene) {
    const chapter = STORY[scene];
    const buttons = [
        {label:"New Game", x:960, y:610, w:429.87, h:92.86, art:1},
        {label:"Continue Game", x:960, y:740, w:429.87, h:92.86, art:1},
        {label:"Credits", x:1727.08, y:88.56, w:214.93, h:55.72, art:2}
    ];
    let credits = false, line = -1, open = false, slide = 0;

    function sprite(ctx, name, x, y, w, h) {
        const image = img(name);
        if (image) ctx.drawImage(image, x, y, w, h);
    }

    function heading(ctx, text, x, y, size, colour, align = "left") {
        ctx.font = size + "px Roadstore, serif";
        ctx.fillStyle = colour;
        ctx.textAlign = align;
        ctx.fillText(text, x, y);
    }

    // Use the Western SDF font's line height and TMP spacing in hundredths of an em.
    function paragraph(ctx, text, x, y, width, size, tracking, spacing, prompt = false) {
        ctx.save();
        ctx.font = (prompt ? "small-caps " : "") + size + "px Western, serif";
        ctx.letterSpacing = size * tracking / 100 + "px";
        ctx.wordSpacing = size * spacing / 100 + "px";
        ctx.fillStyle = "#fff";
        ctx.textAlign = prompt ? "center" : "left";
        const leading = size * (75.234375 / 90 + spacing / 100);
        const lines = [];
        for (const block of text.split("\n")) {
            let row = "";
            for (const part of block.split(/(?<=[ /])/)) {
                if (row && ctx.measureText((row + part).trimEnd()).width > width) {
                    lines.push({text:row.trimEnd(), gap:leading});
                    row = "";
                }
                row += part;
            }
            lines.push({text:row.trimEnd(), gap:leading + size * spacing / 100});
        }
        if (prompt) y -= (lines.length - 1) * leading / 2;
        for (const row of lines) {
            ctx.fillText(row.text, x, y);
            y += row.gap;
        }
        ctx.restore();
    }

    function buttonAt(x, y) {
        return buttons.findIndex((b, i) => (!credits || i === 2) &&
            Math.abs(1.5*x - b.x) < b.w/2 && Math.abs(1.5*y - b.y) < b.h/2);
    }

    function drawTitle(ctx) {
        sprite(ctx, "story_title.png", 0, 0, 1920, 1080);
        heading(ctx, "Devil's Reach", 517.43, 197.62, 128, "#553312");
        const hover = buttonAt(mouse.x, mouse.y);
        buttons.forEach((b, i) => {
            if (i === 2 && credits) {
                // CreditsPanel overlays the title and buttons, below its own toggle.
                ctx.fillStyle = "rgba(106,55,0,.9435)";
                ctx.fillRect(0, 0, 1920, 1080);
                heading(ctx, "Group Members", 73, 115.7, 40, "#fff");
                heading(ctx, "Additional Help", 698, 115.7, 40, "#fff");
                paragraph(ctx, CREDITS.members, 72, 179.2, 538.35, 36, 8, 10);
                paragraph(ctx, CREDITS.additional, 697, 179.2, 1169.1, 36, 8, 10);
            }
            const file = "story_button_" + b.art + (hover === i ? "_hover.png" : ".png");
            sprite(ctx, file, b.x-b.w/2, b.y-b.h/2, b.w, b.h);
            const size = i === 2 ? 30 : 42;
            heading(ctx, b.label, b.x, b.y + size*.365, size, "#b0732a", "center");
        });
    }

    function drawChapter(ctx) {
        sprite(ctx, chapter.background, 0, 0, 1920, 1080);
        if (line < 0 && chapter.prompt) {
            // The chapel's world-space prompt disappears on the first Space.
            paragraph(ctx, chapter.prompt, 499, 185, 565, 44.57, 10, 10, true);
        }
        if (slide <= 0 || line < 0) return;
        const [speaker, portrait, sentence] = chapter.lines[line];
        // DialogueBox.controller blends both the character and panel between
        // the closed and open anchored Y positions over a quarter second.
        const y = 540 + 1487.6089 + (380.7 - 1487.6089) * slide;
        sprite(ctx, "story_button_2.png", 110, y-125, 1700, 250);
        sprite(ctx, portrait, -95.66, y-833.46, 819.2, 692.8);
        heading(ctx, speaker, 215.17, y-57.3, 40, "#c0722c");
        paragraph(ctx, sentence, 328.48, y+4.85, 1409.14, 38, 2, 0);
    }

    return {
        draw(ctx) {
            ctx.save();
            ctx.scale(2/3, 2/3);
            ctx.textBaseline = "alphabetic";
            if (chapter) drawChapter(ctx);
            else drawTitle(ctx);
            ctx.restore();
        },
        update(dt) {
            slide = Math.max(0, Math.min(1, slide + (open ? 4 : -4) * dt));
        },
        click(x, y) {
            if (chapter) return;
            const index = buttonAt(x, y);
            if (index === 0) newGame();
            if (index === 1) hasSave() ? continueGame() : newGame();
            if (index === 2) credits = !credits;
        },
        key(code) {
            if (!chapter || code !== "Space") return;
            if (open && chapter.ends.includes(line)) open = false;
            else if (line + 1 === chapter.lines.length) nextScene();
            else {
                line++;
                open = true;
            }
        }
    };
}
