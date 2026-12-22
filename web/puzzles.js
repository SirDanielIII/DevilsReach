// LampLight.cs uses world-space rays, right-facing local X, up to ten bounces.
const chapelRadians = degrees => degrees * Math.PI / 180;

function chapelEdges(data) {
    const edges = [];
    function box([x, y, w, h, angle], mirror) {
        const corners = [[-1,-1],[1,-1],[1,1],[-1,1]].map(([i,j]) => {
            const u = i*w/2, v = j*h/2, a = chapelRadians(angle);
            return [x + u*Math.cos(a) - v*Math.sin(a), y + u*Math.sin(a) + v*Math.cos(a)];
        });
        corners.forEach(([x,y], i) => {
            const [x2,y2] = corners[(i + 1) % 4];
            edges.push({x, y, ex:x2-x, ey:y2-y, mirror});
        });
    }
    data.mirrors.forEach(m => box(m,true));
    [...data.beams,...data.walls].forEach(b => box(b,false));
    return edges;
}

// Ray intersection with Target_Window's vertical CapsuleCollider2D.
function windowDistance([cx,cy,w,h], x,y,dx,dy) {
    const r = w/2, half = (h-w)/2;
    let hit = Infinity;
    for (const sign of [-1,1]) {
        const t = (cx + sign*r - x)/dx;
        if (t > 0 && Math.abs(y+dy*t-cy) <= half) hit = Math.min(hit,t);
        const u = cx-x, v = cy+sign*half-y;
        const d = dx*u + dy*v, sq = r*r - u*u - v*v + d*d;
        if (sq >= 0 && d > 0) hit = Math.min(hit, d-Math.sqrt(sq));
    }
    return hit;
}

function traceLamp(data, edges, lampX, angle) {
    const base = data.spotlight;
    let dx = Math.cos(chapelRadians(angle)), dy = Math.sin(chapelRadians(angle));
    let x = lampX + base.lightX*dy + base.lightY*dx;
    let y = base.lampY - base.lightX*dx + base.lightY*dy;
    const points = [[x,y]];
    for (let n = 0; n <= 10; n++) {
        let range = windowDistance(data.window,x,y,dx,dy), hit;
        for (const edge of edges) {
            const {ex,ey} = edge;
            const cross = dx*ey - dy*ex;
            if (Math.abs(cross) < 1e-8) continue;
            const u = edge.x - x, v = edge.y - y;
            const distance = (u*ey - v*ex) / cross;
            const fraction = (u*dy - v*dx) / cross;
            if (distance > 0.00001 && distance < range && fraction >= 0 && fraction <= 1) {
                hit = edge;
                range = distance;
            }
        }
        if (!hit) {
            const solved = Number.isFinite(range);
            const extent = solved ? range + 0.3 : 100;
            points.push([x+dx*extent,y+dy*extent]);
            return {points,solved};
        }
        x += dx*range;
        y += dy*range;
        if (!hit.mirror) {
            points.push([x,y]);
            break;
        }
        const {ex,ey} = hit;
        const length = Math.hypot(ex,ey);
        const nx = ey/length, ny = -ex/length;
        const dot = nx*dx + ny*dy;
        dx -= 2*dot*nx;
        dy -= 2*dot*ny;
        x -= Math.sign(dot)*nx*.01;
        y -= Math.sign(dot)*ny*.01;
        points.push([x,y]);
    }
    return {points,solved:false};
}

function makePuzzle(scene) {
    const data = puzzleData[scene];
    const tints = new Map();
    let dismissed = false;
    const css = color => "rgb(" + color.map(v => Math.round(255*v)).join(",") + ")";
    function art(name, tint) {
        const original = img("puzzle_" + name + ".png");
        if (!original || !tint) return original;
        const key = name + tint;
        if (!tints.has(key)) {
            const canvas = document.createElement("canvas");
            canvas.width = original.width;
            canvas.height = original.height;
            const c = canvas.getContext("2d");
            c.drawImage(original,0,0);
            c.globalCompositeOperation = "multiply";
            c.fillStyle = tint;
            c.fillRect(0,0,canvas.width,canvas.height);
            c.globalCompositeOperation = "destination-in";
            c.drawImage(original,0,0);
            tints.set(key,canvas);
        }
        return tints.get(key);
    }
    function sprite(c, image, x, y, w, h) {
        if (image) c.drawImage(image,x-w/2,y-h/2,w,h);
    }
    function camera([cx,cy,scale]) {
        return {X:x => 640+(x-cx)*scale, Y:y => 360-(y-cy)*scale, scale};
    }
    const game = scene === 2 ? chapel() : saloon();

    function layout() {
        const view = game.view();
        const labels = [];
        for (const item of data.labels) {
            const advance = item.text === "Continue";
            if (advance ? !game.complete() : !view) continue;
            if (dismissed && (item.text === "Dismiss" || item.text.startsWith("Welcome"))) continue;
            const {X,Y,scale} = advance ? camera([0,0,1]) : view;
            const x = X(item.x), y = Y(item.y);
            if (x < 0 || x > 1280) continue;
            labels.push({...item, x, y, width:item.width*scale, height:item.height*scale, size:item.size*scale});
        }
        return labels;
    }
    function over(item,x,y) {
        return item.button && Math.abs(x-item.x)<item.width/2 && Math.abs(y-item.y)<item.height/2;
    }
    function label(ctx,item) {
        const {x,y,size,width,height,text,color,button} = item;
        if (button) {
            const file = over(item,mouse.x,mouse.y) ? "story_button_1_hover.png" : "story_button_1.png";
            sprite(ctx,img(file),x,y,width,height);
        }
        ctx.fillStyle = color;
        ctx.font = size + "px " + (button ? "Roadstore" : "Western");
        ctx.textAlign = "center";
        ctx.textBaseline = "middle";
        const lines = [];
        for (const row of (item.uppercase ? text.toUpperCase() : text).split("\n")) {
            let line = "";
            for (const word of row.split(" ")) {
                if (line && ctx.measureText(line+" "+word).width>width) {
                    lines.push(line);
                    line = "";
                }
                line += (line?" ":"") + word;
            }
            lines.push(line);
        }
        lines.forEach((line,i) => ctx.fillText(line,x,y+(i-(lines.length-1)/2)*size*1.1));
    }
    return {
        update:game.update,
        key:game.key,
        draw(ctx) {
            ctx.save();
            game.draw(ctx);
            for (const item of layout()) label(ctx,item);
            ctx.restore();
        },
        click(x,y) {
            const button = layout().find(item => over(item,x,y));
            if (button?.text === "Continue") return nextScene();
            if (button?.text === "Dismiss") dismissed = true;
            game.click(x,y);
        },
    };

    function chapel() {
        const edges = chapelEdges(data);
        const view = camera(data.cameras["Main Camera (1)"]);
        const {X,Y,scale} = view;
        const base = data.spotlight;
        const left = Math.max(...data.walls.filter(([x]) => x<60).map(([x,,w]) => x+w/2));
        const right = Math.min(...data.walls.filter(([x]) => x>101).map(([x,,w]) => x-w/2));
        const floor = Math.max(...data.walls.filter(([,y]) => y < -10).map(([,y,,h])=>y+h/2));
        const lid = base.y + .25*(5.4681396/2-.0055618286);
        let [x,y] = data.spawn;
        let lamp = base.x, angle = base.angle, facing = 1, walking = false;
        let attached = false, joint = 0, outside = false, solvedView = false;
        let vy = 0, barrelSpeed = 0, axis = 0, grounded = true;
        let elapsed = 0, remaining = 0, jump = -1, repeat = 0, stopRotate;
        let sprint = false, stamina = 100, recover = 0;
        let ray = traceLamp(data,edges,lamp,angle);

        function grab() {
            if (attached) {
                attached = false;
                barrelSpeed = 0;
            } else {
                sound("object_sliding.mp3");
                if (Math.hypot(x-lamp,y-base.y) <= 1.5) {
                    attached = true;
                    joint = x-lamp;
                }
            }
        }
        function turn(direction) {
            angle = (angle+direction+360)%360;
            repeat = .05;
            ray = traceLamp(data,edges,lamp,angle);
        }
        function key(code) {
            if (code === "KeyR") {
                outside = !outside;
                solvedView = outside && ray.solved;
            }
            if (code === "ControlLeft") grab();
            if (attached && (code==="KeyZ" || code==="KeyX")) {
                stopRotate?.();
                stopRotate = sound("lamp_rotate.mp3");
                if (repeat<=0) turn(code==="KeyZ" ? 1 : -1);
            }
            if (!outside && code === "Space" && grounded && !attached) {
                jump = 0;
                grounded = false;
                sound("jump.mp3");
            }
        }
        const clamp = (n,lo,hi) => Math.min(hi,Math.max(lo,n));
        function physics(dt) {
            if (outside) return;
            const horizontal = Number(down("KeyD") || down("ArrowRight")) -
                               Number(down("KeyA") || down("ArrowLeft"));
            if (axis*horizontal<0) axis=0;
            axis += clamp(horizontal-axis,-3*dt,3*dt);
            if (axis) facing = -Math.sign(axis);
            if (!down("ShiftLeft") || stamina<=0) sprint = false;
            else if (grounded && stamina>0) sprint = true;
            if (sprint) {
                stamina = Math.max(0,stamina-30*dt);
                recover = 1.5;
            } else if ((recover -= dt) <= 0) stamina = Math.min(100,stamina+15*dt);
            const velocity = axis*(sprint ? 10 : 8);
            // Player.prefab has a 0.1-scale 8x20 box centered at (-.5,-.75).
            const margin = .015, start = left+.45+margin, end = right-.35-margin;
            walking = axis !== 0;
            if (attached) {
                // The fixed joint keeps the original player offset. The spotlight
                // has frozen Y, unit drag, and five times the player's mass.
                barrelSpeed = (velocity + base.mass*barrelSpeed/(1+dt))/(1+base.mass);
                const target = lamp + barrelSpeed*dt;
                lamp = clamp(target,
                    Math.max(start-joint,left+base.width/2-base.offsetX+margin),
                    Math.min(end-joint,right-base.width/2-base.offsetX-margin));
                if (lamp !== target) barrelSpeed = 0;
                x = lamp+joint;
                ray = traceLamp(data,edges,lamp,angle);
                return;
            }
            const center = lamp+base.offsetX;
            const low = center-base.width/2-.35, high = center+base.width/2+.45;
            let next = clamp(x+velocity*dt,start,end);
            if (y-1.08<lid-.001) {
                if (x<=low) next = Math.min(next,low-margin);
                if (x>=high) next = Math.max(next,high+margin);
            }
            x = next;
            if (jump >= 0) {
                vy = (10+jump/.2)*(sprint ? 1.05 : 1);
                jump += dt;
                if (jump>.2) jump=-1;
            }
            vy -= 9.81*3.5*dt;
            let foot = x>low && x<high ? lid : floor;
            let head = Infinity;
            for (const [bx,by,w,h,a] of data.beams) {
                const hw = (a ? h : w)/2, hh = (a ? w : h)/2;
                if (x+.35<=bx-hw || x-.45>=bx+hw) continue;
                if (y>by) foot=Math.max(foot,by+hh);
                else head=Math.min(head,by-hh);
            }
            y += vy*dt;
            grounded = y<=foot+1.08+margin;
            if (grounded) {
                y = foot+1.08+margin;
                vy = 0;
            } else if (y>head-.925-margin) {
                y = head-.925-margin;
                vy = 0;
            }
        }
        function update(dt) {
            elapsed += dt;
            remaining += dt;
            while (remaining>=.02) {
                physics(.02);
                remaining -= .02;
            }
            if (!down("KeyZ") && !down("KeyX") && stopRotate) {
                stopRotate();
                stopRotate = null;
            }
            if (attached) {
                if (repeat<=0 && (down("KeyZ") || down("KeyX"))) turn(down("KeyZ") ? 1 : -1);
                repeat -= dt;
            }
        }
        function draw(ctx) {
            if (outside) {
                sprite(ctx,art(solvedView ? "correctImage" : "incorrectImage"),640,360,1280,720);
                return;
            }
            sprite(ctx,art("church_background"),640,360,1280,720);
            ctx.fillStyle = "#89351b";
            ctx.fillRect(0,0,1280,Y(4.86));
            ctx.fillRect(0,Y(floor),1280,720-Y(floor));
            sprite(ctx,art("shelf"),X(80.4517),Y(7.26),42.79*scale,4.76*scale);
            for (const [bx,by,w,h,a] of data.beams) {
                ctx.save();
                ctx.translate(X(bx),Y(by));
                ctx.rotate(-chapelRadians(a));
                sprite(ctx,art("shelf"),0,0,w*scale,h*scale);
                ctx.restore();
            }
            for (const [mx,my,w,h,a] of data.mirrors) {
                ctx.save();
                ctx.translate(X(mx),Y(my));
                ctx.rotate(-chapelRadians(a));
                ctx.fillStyle = "#6baeee";
                ctx.fillRect(-w*scale/2,-h*scale/2,w*scale,h*scale);
                ctx.restore();
            }
            sprite(ctx,art("window","#34ceec"),X(101.348),Y(2.4471),1.186*scale,2.335*scale);
            ctx.beginPath();
            for (const [px,py] of ray.points) ctx.lineTo(X(px),Y(py));
            ctx.strokeStyle = "#d1be3c";
            ctx.lineWidth = .21796*scale;
            ctx.stroke();
            sprite(ctx,art("barrel","#675f5f"),X(lamp),Y(base.y),4.51*.25*scale,5.37*.25*scale);
            ctx.save();
            ctx.translate(X(lamp),Y(base.lampY));
            ctx.rotate(chapelRadians(90-angle));
            sprite(ctx,art("lamp_2","#e5e5e5"),0,0,5.13*.0625*scale,10.75*.0625*scale);
            ctx.restore();
            ctx.save();
            ctx.translate(X(x),Y(y));
            ctx.scale(facing,1);
            const pose = !grounded ? "jump" : walking ? "run"+(Math.floor(elapsed*9)%2+1) : "idle";
            sprite(ctx,img("abigail_"+pose+".png"),0,0,1.5*scale,2.16*scale);
            ctx.restore();
        }
        return {view:() => outside ? null : view,draw,update,key,click:grab,complete:() => solvedView};
    }

    function saloon() {
        // SetColour and CombineColour average only the referenced bottles.
        function mix(colours) {
            if (!colours.length) return null;
            return [0,1,2].map(i => colours.reduce((n,c) => n+c[i],0)/colours.length);
        }
        const groups = data.shelves.map(group => ({
            ...group, target:mix(group.keep.map(j => group.colours[j]))
        }));
        let side = 0;
        const view = () => camera(data.cameras[side<0 ? "LeftCamera" : side>0 ? "RightCamera" : "Main Camera"]);
        function recalculate(group) {
            group.current = mix(group.colours.filter((_,j) => group.intact[j]));
            // CombineColour deactivates an empty group. PuzzleCorrect still
            // compares the renderer's last material colour while inactive.
            if (group.current) group.matches = group.current.every((v,j) => v===group.target[j]);
        }
        function reset() {
            for (const group of groups) {
                group.intact = [true,true,true];
                recalculate(group);
            }
        }
        reset();
        const complete = () => !side && groups.every(group => group.matches);
        function key(code) {
            if (code==="Space") reset();
            if (side) {
                if (code==="KeyR") side = 0;
            } else if (code==="KeyA" || code==="ArrowLeft") side = -1;
            else if (code==="KeyD" || code==="ArrowRight") side = 1;
        }
        function over(x,y,bottle) {
            const {X,Y,scale} = view();
            const [a,b,w,h] = bottle.box;
            return Math.abs(x-X(a))<=w*scale/2 && Math.abs(y-Y(b))<=h*scale/2;
        }
        function click(x,y) {
            if (side) return;
            for (const group of groups) {
                const j = group.bottles.findIndex((b,i) => group.intact[i] && over(x,y,b));
                if (j!==-1) {
                    group.intact[j] = false;
                    sound("broken_bottle.mp3");
                    recalculate(group);
                    return;
                }
            }
        }
        function draw(ctx) {
            const {X,Y,scale} = view();
            if (side) {
                sprite(ctx,art("bottleSide"),X(side<0 ? -73.69 : 72.31),Y(2),3.82*7*scale,2.15*7*scale);
            } else {
                sprite(ctx,art("bottleFront"),640,360+650*2/3,3840,2160);
            }
            for (const part of data.wood) {
                if (X(part.x)<0 || X(part.x)>1280) continue;
                const image = art(part.sprite,css(part.color));
                if (image) sprite(ctx,image,X(part.x),Y(part.y),image.width*part.sx*scale/100,
                                  image.height*part.sy*scale/100);
            }
            function bottle(x,y,tint) {
                sprite(ctx,art("bottle_Custom",tint),X(x),Y(y),2.16*scale,2.7*scale);
            }
            for (const group of groups) {
                if (side) {
                    if (group.current && X(group.side[0])>0 && X(group.side[0])<1280)
                        bottle(...group.side,css(group.current));
                } else {
                    ctx.fillStyle = css(group.target);
                    ctx.fillRect(X(group.pin[0])-2.25*scale,Y(group.pin[1])-scale/6,4.5*scale,scale/3);
                    group.bottles.forEach((b,i) => {
                        if (group.intact[i]) bottle(b.x,b.y,over(mouse.x,mouse.y,b) ? "#9a5d02" : "");
                    });
                }
            }
        }
        function update() {
            if (!side) {
                side = Number(down("ArrowRight") || down("KeyD")) -
                       Number(down("ArrowLeft") || down("KeyA"));
            }
        }
        return {draw,update,click,key,complete,view};
    }
}
