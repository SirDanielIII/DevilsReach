"use strict";

function makePlatform(scene, save) {
    const objects = GAME.levels[scene];
    const sim = new Simulation(wasm, objects, save);
    const effects = [[1,"jump"], [2,"damage"], [4,"correct_sound"], [8,"gate_opening"],
        [128,"dynamite"], [256,"tumbleweed"]];
    let stopSand, stopZone, currentZone = 0;
    let jump = false, use = false, facing = 1, angle = 0;
    let clock = 0, accumulator = 0, opening = 0;
    let camX = sim.state[0], camY = sim.state[1];
    const dirt = ctx.createPattern(img("dirt_lighted_up.png"),"repeat");
    const tile = img("dirt_lighted_up.png").width;
    const layer = [false,true].map(top => objects.map((o,i) => ({...o,i})).filter(o => o.top === top));

    function update(dt) {
        clock += dt;
        accumulator += dt;
        let events = 0;
        const dx = Number(down("KeyD") || down("ArrowRight")) - Number(down("KeyA") || down("ArrowLeft"));
        const dy = Number(down("KeyW") || down("ArrowUp")) - Number(down("KeyS") || down("ArrowDown"));
        while (accumulator >= .02) {
            events |= sim.tick(dx,dy,jump ? 2 : Number(down("Space")),
                down("ShiftLeft"), use);
            jump = use = false;
            accumulator -= .02;
        }
        const [x,y,vx,vy,top,,,,opened] = sim.state;
        if (events & 512) return nextScene();
        if (events & 32) saveProgress();
        if (sim.state[11] !== currentZone || events & 16) {
            stopZone?.();
            currentZone = sim.state[11];
            if (currentZone) stopZone = sound("transition_zone.mp3");
        }
        for (const [bit,name] of effects) if (events & bit) sound(name + ".mp3");
        if (events & 1024) {
            stopSand?.();
            stopSand = sound("quicksand.mp3");
        }
        if (!sim.state[15] && stopSand) {
            stopSand();
            stopSand = null;
        }
        if (events & (16|64)) {
            camX = x;
            camY = y;
        }
        if (vx) facing = Math.sign(vx);
        if (top && (vx || vy)) angle = Math.atan2(vx,vy);
        opening = opened ? Math.min(1,opening+dt*1.6) : 0;
        const smooth = 1-Math.exp(-dt*7);
        camX += (x + (top ? 0 : facing*2.4) - camX)*smooth;
        camY += (y + (top ? 0 : 1.5) - camY)*smooth;
    }

    function saveProgress() {
        const [,,,,,hp,stamina,key,,,,,checkpoint,x,y] = sim.state;
        saveGame({checkpoint,x,y,key,hp,stamina});
    }

    function draw(c) {
        const [x,y,vx,vy,top,,,key,,grounded] = sim.state;
        const scale = 720/(top ? 40 : 14);
        const X = a => 640+(a-camX)*scale, Y = a => 360-(a-camY)*scale;

        function sprite(file,px,py,w,h,r=0) {
            c.save();
            c.translate(X(px),Y(py));
            c.rotate(r);
            c.scale(w*scale,h*scale);
            c.drawImage(img(file),-.5,-.5,1,1);
            c.restore();
        }
        if (top) {
            c.save();
            c.translate(Math.round(X(0))%tile,Math.round(Y(0))%tile);
            c.fillStyle = dirt;
            c.fillRect(-tile,-tile,1280+tile*2,720+tile*2);
            c.restore();
        } else {
            c.drawImage(img("story_title.png"), 0, 0, 1280, 720);
            c.fillStyle="rgba(0,0,0,.754717)";
            c.fillRect(0,0,1280,720);
        }

        function terrain(o) {
            const a=X(o.x-o.w/2), b=Y(o.y+o.h/2), width=o.w*scale;
            c.save();
            c.beginPath();
            c.rect(a,b,width,o.h*scale);
            c.clip();
            c.fillStyle = "#8a4728";
            c.fillRect(a,b,width,o.h*scale);
            for(let i=0;i<o.w;i+=9.91) {
                if (a+i*scale>1280) break;
                if (a+(i+10)*scale>0)
                    c.drawImage(img("ground.png"),a+i*scale,b,9.91*scale+1,2.49*scale);
            }
            c.restore();
        }

        function portal(o) {
            // Extend the light above the rock lip where the compass can be used.
            const extra=!top && scene===8 && o.kind==="zone1" ? 2.5 : 0;
            const cx=X(o.x), cy=Y(o.y+extra);
            c.save();
            c.translate(cx,cy);
            const w=top?70:40, h=top?70:(o.h/2+extra)*scale;
            const glow=c.createLinearGradient(-w,0,w,0);
            glow.addColorStop(0,"#ffc40000");
            glow.addColorStop(.5,"#fff1a480");
            glow.addColorStop(1,"#ffc40000");
            c.fillStyle=glow;
            c.fillRect(-w,-h,2*w,2*h);
            c.fillStyle="#fff4ad";
            for(let i=0;i<35;i++) {
                const t=(i*.618+clock*.25)%1;
                c.globalAlpha=Math.sin(Math.PI*t);
                c.beginPath();
                c.arc(w*.7*Math.sin(15*i+t*4),h*(1-2*t),i%3+1,0,Math.PI*2);
                c.fill();
            }
            c.restore();
        }

        const visible = layer[top].filter(o =>
            ["weed","spider"].includes(o.kind) ||
            (Math.abs(X(o.x)-640) <= 660+Math.max(o.w,o.h,Math.abs(o.sw || 0))*scale/2 &&
             Math.abs(Y(o.y)-360) <= 400+Math.max(o.w,o.h,Math.abs(o.sh || 0))*scale/2));
        for (const o of visible) {
            if(o.kind==="ground") terrain(o);
            if(o.kind==="rock" || o.kind==="decor") {
                sprite(o.sprite,o.x,o.y,o.sw,o.sh,-o.angle*Math.PI/180);
            }
        }
        for(const o of visible) {
            const t=wasm.timer(o.i);
            switch(o.kind) {
                case "zone1": case "zone2": portal(o); break;
                case "gate": sprite(o.sprite,o.x,o.y+opening*o.h,o.sw,o.sh); break;
                case "key":
                    if(key) break;
                    // Fall through to draw the original stationary sprite.
                case "cactus": case "arrowprefab":
                    sprite(o.sprite,o.x,o.y,o.sw,o.sh,-o.angle*Math.PI/180);
                    break;
                case "spider": {
                    const a=wasm.entityX(o.i),b=wasm.entityY(o.i);
                    sprite(Math.floor(clock*9)%2 ? "spider_1.png" : "spider_2.png",
                        a,b,o.sw,o.sh,Math.atan2(b-y,x-a));
                    break;
                }
                case "weed":
                    if(t>0) sprite("tumbleweed.png",wasm.entityX(o.i),wasm.entityY(o.i),1.4,1.4,-t*100*Math.PI/180);
                    break;
                case "dynamite":
                    if(t>0 && t<1) {
                        c.save();
                        c.globalAlpha=t>.5 ? (1-t)*2 : .4;
                        c.fillStyle=t>.5?"#ffb13b":"#dc2015";
                        c.beginPath();
                        c.arc(X(o.x),Y(o.y),scale*(t<.5?1:t*2),0,Math.PI*2);
                        c.fill();
                        c.restore();
                    }
                    if(t<.5) sprite(o.sprite,o.x,o.y,o.sw,o.sh,-o.angle*Math.PI/180);
                    break;
                case "quicksand": {
                    const a=X(o.x-o.w/2),b=Y(o.y+o.h/2);
                    c.fillStyle="#cb8a45";
                    c.fillRect(a,b,scale*o.w,scale*o.h);
                    c.fillStyle="#ffdc87";
                    for(let i=0;i<o.w*4;i++)
                        c.fillRect(a+(i+.5)*scale/4,b+9+7*Math.sin(i*50+clock*3),7,3);
                    break;
                }
            }
        }
        const stride = Math.floor(clock*9)%2+1;
        if(top) {
            const file=(vx || vy) ? "abigail_run"+stride+"_top 1.png" : "abigail_idle_top.png";
            const size=scene===4?6.48:8.64;
            sprite(file,x,y,size,size,angle);
        } else {
            const pose=!grounded ? "jump" : vx ? "run"+stride : "idle";
            sprite("abigail_"+pose+".png",x+.05,y+.075,-facing*1.5,2.16);
        }
        drawHUD(c,scene,sim.state,X,Y,scale);
    }
    return {
        draw, update, click() {}, save:saveProgress,
        key(code) {
            if(code==="Space") jump=true;
            if(code==="KeyR") use=true;
        }
    };
}
