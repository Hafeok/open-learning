// A kaleidoscope. Two mirrors meet in the middle of the picture with an angle of 180 / axes degrees between them.
// Only what lies between them is real. Every other pixel is folded back in there, one reflection at a time,
// just like light between two real mirrors. Behind the mirrors lies coloured glass, and the light the child draws.

const VERTEX = `#version 300 es
in vec2 corner;
void main() { gl_Position = vec4(corner, 0., 1.); }`;

const FRAGMENT = `#version 300 es
precision highp float;
uniform vec2 size;      // pixels
uniform float axes;     // the real piece is 180 / axes degrees wide
uniform float unfolded; // 0: only the real piece. 1: every reflection
uniform float alone;    // 1: the reflections are dimmed, so the real piece stands out
uniform float turn;     // how far the glass is turned behind the mirrors
uniform float seed;
uniform float glass;    // how much light there is behind the glass
uniform float reach;    // half the width of the drawing, in units of the picture
uniform sampler2D drawing;
out vec4 color;

const float PI = 3.14159265;

mat2 rotation(float a) { float c = cos(a), s = sin(a); return mat2(c, s, -s, c); }

vec2 random(vec2 p) {
    vec3 q = fract(p.xyx * vec3(.1031, .1030, .0973) + seed * .137);
    q += dot(q, q.yzx + 33.33);
    return fract((q.xx + q.yz) * q.zy);
}

// Deep colours that still differ side by side: ruby, amber, emerald, turquoise, sapphire, violet, rose.
vec3 jewel(float t) {
    float i = floor(fract(t) * 7.);
    if (i < 1.) return vec3(.95, .05, .16);
    if (i < 2.) return vec3(1., .52, .04);
    if (i < 3.) return vec3(.02, .72, .36);
    if (i < 4.) return vec3(.02, .74, .86);
    if (i < 5.) return vec3(.06, .22, .98);
    if (i < 6.) return vec3(.48, .10, .95);
    return vec3(1., .22, .62);
}

// Broken glass: cut pieces with a bevel along every edge. Gives the light through it, and in w the glint on it.
vec4 shards(vec2 p, float layer) {
    vec2 cell = floor(p), inside = p - cell, id, nearest;
    float best = 9.;
    for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) {
        vec2 g = vec2(x, y), r = g + random(cell + g + layer * 17.) * .9 + .05 - inside;
        float d = dot(r, r);
        if (d < best) { best = d; nearest = r; id = cell + g; }
    }
    float edge = 9.;
    vec2 facing = vec2(0.);
    for (int y = -2; y <= 2; y++) for (int x = -2; x <= 2; x++) {
        vec2 g = floor(inside + nearest) + vec2(x, y), r = g + random(cell + g + layer * 17.) * .9 + .05 - inside;
        vec2 between = r - nearest;
        if (dot(between, between) < 1e-4) continue;
        float d = dot(.5 * (r + nearest), normalize(between));
        if (d < edge) { edge = d; facing = normalize(between); }
    }
    vec2 pick = random(id + layer * 31. + 5.);
    float blur = fwidth(edge) + .003;
    float bevel = 1. - smoothstep(.0, .085, edge);
    float cut = 1. - smoothstep(.085 - blur, .085 + blur, edge);
    float seam = 1. - smoothstep(.014, .014 + blur, edge);

    // The light falls through each piece at its own slant. That is what makes flat colour look like glass.
    vec2 slant = normalize(pick - .5 + 1e-3);
    float through = .55 + .75 * dot(nearest, slant) + .35 * smoothstep(.05, .6, edge);
    float lit = dot(facing, normalize(vec2(-.5, .85)));
    vec3 tint = jewel(pick.x);
    vec3 passed = tint * max(through, .12) * (1. + cut * (.25 + .9 * lit));

    // A thin line of gold holds the pieces together.
    vec3 gold = vec3(1., .66, .22) * (.42 + .75 * max(lit, 0.) + .25 * max(-lit, 0.));
    float flash = pow(max(0., sin(turn * 5. + pick.y * 40. + dot(nearest, slant) * 4.)), 60.);
    float glint = cut * pow(max(lit, 0.), 5.) * .22 * (.3 + bevel) + flash * .16;
    return vec4(mix(passed, gold, seam), glint);
}

void main() {
    // The real piece opens downwards, towards the one who looks.
    vec2 p = (2. * gl_FragCoord.xy - size) / min(size.x, size.y);
    float radius = length(p), angle = atan(p.x, -p.y), width = PI / axes;
    float bounces = round(angle / width);
    float folded = angle - bounces * width;
    if (mod(abs(bounces), 2.) > .5) folded = -folded;
    vec2 real = radius * vec2(sin(folded), -cos(folded));

    vec2 near = rotation(turn) * real;
    vec4 front = shards(near * 3.1 + vec2(3.1, 1.7) + seed, 1.);
    vec4 back = shards(rotation(-turn * 1.7) * real * 1.5 + vec2(1.3, 4.1) + seed, 2.);
    float light = dot(back.rgb, vec3(.4, .4, .2));
    vec3 through = front.rgb * (.35 + 1.5 * light + .55 * back.rgb) + .07 * back.rgb;
    float lamp = 1.5 - .3 * radius + 1.5 * exp(-radius * radius * 9.);
    vec3 picture = (through * lamp + front.w * (.4 + front.rgb)) * glass;

    // The drawing glows: the same light again, softer and softer, and white in the middle of the line.
    vec2 at = near / reach * .5 + .5;
    vec3 line = textureLod(drawing, at, 0.).rgb;
    float core = smoothstep(.80, 1., textureLod(drawing, at, 3.).a);
    vec3 glow = textureLod(drawing, at, 2.5).rgb * .5 + textureLod(drawing, at, 4.).rgb * .8 + textureLod(drawing, at, 5.5).rgb * 1.1;
    picture += line * 1.1 + core * .9 + glow * 1.2;

    // A mirror swallows a little of the light every time.
    picture *= pow(.965, abs(bounces));
    float pixel = 2. / min(size.x, size.y);
    float outside = (abs(angle) - width * .5) * radius;
    float isReflection = smoothstep(-pixel, pixel, outside);
    picture *= mix(1., .09, isReflection * alone);

    // The reflections come one after the other, out from the real piece.
    float open = mix(width * .5, PI + .3, unfolded);
    float front2 = (open - abs(angle)) * radius;
    picture *= smoothstep(-pixel, pixel, front2);
    picture += vec3(1., .95, .85) * exp(-abs(front2) * 26.) * step(.0, front2) * step(unfolded, .995) * .8;

    // The two mirrors, seen from the edge.
    float ray = abs(outside);
    float silver = 1. - smoothstep(pixel * 1.2, pixel * 2.6, ray);
    float shown = mix(.38, 1., alone);
    picture = mix(picture, vec3(.93, .96, 1.), silver * shown);
    picture += vec3(.62, .78, 1.) * exp(-ray * 42.) * .5 * alone;

    picture *= 1. - .34 * smoothstep(.75, 2.1, radius);

    // Strong light turns towards white instead of being cut off.
    picture += max(max(picture.r, max(picture.g, picture.b)) - 1., 0.) * .18;
    color = vec4(pow(1. - exp(-picture * 1.7), vec3(.95)), 1.);
}`;

const TEXTURE = 1536;
const TURN_PER_SECOND = 0.13;
const UNFOLD_SECONDS = 1.6;

const compile = (gl, type, source) => {
    const shader = gl.createShader(type);
    gl.shaderSource(shader, source);
    gl.compileShader(shader);
    if (!gl.getShaderParameter(shader, gl.COMPILE_STATUS) && !gl.isContextLost()) {
        throw new Error(gl.getShaderInfoLog(shader));
    }
    return shader;
};

/** Starts the picture on a canvas, and tells the listener when the child begins to draw. */
export function start(canvas, axes, listener) {
    const gl = canvas.getContext('webgl2', { antialias: false, alpha: false, powerPreference: 'high-performance' });
    if (!gl) {
        throw new Error('This device has no WebGL 2');
    }

    const still = matchMedia('(prefers-reduced-motion: reduce)').matches;
    const paper = document.createElement('canvas');
    paper.width = paper.height = TEXTURE;
    const pen = paper.getContext('2d');
    pen.lineCap = 'round';

    let at = {};
    let reach = 2;
    let sharpness = Math.min(devicePixelRatio, 2);
    let turning = !still;
    let turn = 0.4;
    let seed = 1;
    let glass = 1;
    let alone = 0;
    let wantsAlone = false;
    let unfolded = still ? 1 : 0;
    let hasDrawing = false;
    let isDrawn = false; // The texture holds what is on the paper.
    let hue = 40;
    let frame = 0;
    let before = 0;
    let slow = 0;
    const strokes = new Map();

    const prepare = () => {
        const program = gl.createProgram();
        gl.attachShader(program, compile(gl, gl.VERTEX_SHADER, VERTEX));
        gl.attachShader(program, compile(gl, gl.FRAGMENT_SHADER, FRAGMENT));
        gl.linkProgram(program);
        gl.useProgram(program);
        gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
        gl.bufferData(gl.ARRAY_BUFFER, new Float32Array([-1, -1, 3, -1, -1, 3]), gl.STATIC_DRAW);
        const corner = gl.getAttribLocation(program, 'corner');
        gl.enableVertexAttribArray(corner);
        gl.vertexAttribPointer(corner, 2, gl.FLOAT, false, 0, 0);
        at = Object.fromEntries(['size', 'axes', 'unfolded', 'alone', 'turn', 'seed', 'glass', 'reach']
            .map(name => [name, gl.getUniformLocation(program, name)]));
        gl.bindTexture(gl.TEXTURE_2D, gl.createTexture());
        gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
        gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE);
        gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE);
        isDrawn = false;
    };

    const fit = () => {
        const { clientWidth: width, clientHeight: height } = canvas;
        if (!width || !height) {
            return;
        }
        canvas.width = Math.round(width * sharpness);
        canvas.height = Math.round(height * sharpness);

        // The drawing keeps its place on the paper when the window changes, so the paper only ever grows.
        const needed = Math.hypot(width, height) / Math.min(width, height) * 1.02;
        if (needed > reach || !hasDrawing) {
            if (hasDrawing) {
                const old = document.createElement('canvas');
                old.width = old.height = TEXTURE;
                old.getContext('2d').drawImage(paper, 0, 0);
                pen.clearRect(0, 0, TEXTURE, TEXTURE);
                const side = TEXTURE * reach / needed;
                pen.drawImage(old, (TEXTURE - side) / 2, (TEXTURE - side) / 2, side, side);
                isDrawn = false;
            }
            reach = needed;
        }
        wake();
    };

    const render = now => {
        frame = 0;
        const passed = Math.min((now - before) / 1000, 0.1);
        before = now;
        const towards = (value, goal, seconds) => still ? goal
            : Math.abs(goal - value) < 0.002 ? goal : value + (goal - value) * (1 - Math.exp(-passed / seconds));
        turn += turning ? passed * TURN_PER_SECOND : 0;
        glass = towards(glass, hasDrawing ? 0.2 : 1, 0.5);
        alone = towards(alone, wantsAlone ? 1 : 0, 0.18);
        unfolded = Math.min(1, unfolded + passed / UNFOLD_SECONDS);

        if (!isDrawn) {
            gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, paper);
            gl.generateMipmap(gl.TEXTURE_2D);
            isDrawn = true;
        }
        gl.viewport(0, 0, canvas.width, canvas.height);
        gl.uniform2f(at.size, canvas.width, canvas.height);
        gl.uniform1f(at.axes, axes);
        gl.uniform1f(at.unfolded, 1 - (1 - unfolded) ** 3);
        gl.uniform1f(at.alone, alone);
        gl.uniform1f(at.turn, turn);
        gl.uniform1f(at.seed, seed);
        gl.uniform1f(at.glass, glass);
        gl.uniform1f(at.reach, reach);
        gl.drawArrays(gl.TRIANGLES, 0, 3);

        // A small computer draws fewer pixels rather than fewer pictures.
        slow = passed > 0.028 ? slow + 1 : Math.max(0, slow - 1);
        if (slow > 25 && sharpness > 0.6) {
            slow = 0;
            sharpness = Math.max(0.6, sharpness * 0.8);
            fit();
        }
        if (turning || unfolded < 1 || alone !== (wantsAlone ? 1 : 0) || glass !== (hasDrawing ? 0.2 : 1) || strokes.size) {
            wake();
        }
    };

    // Nothing is drawn while nothing moves, so the battery lasts.
    const wake = () => {
        if (!frame) {
            frame = requestAnimationFrame(now => {
                before = Math.max(before, now - 17);
                render(now);
            });
        }
    };

    const place = e => {
        const box = canvas.getBoundingClientRect();
        const scale = 2 / Math.min(box.width, box.height);
        return { x: (e.clientX - box.left - box.width / 2) * scale, y: (box.top + box.height / 2 - e.clientY) * scale };
    };

    // The finger draws on the paper behind the mirrors. Every reflection of the line is drawn there too,
    // so the pattern is still whole when the paper has turned a little.
    const line = (from, to, thickness) => {
        const middle = TEXTURE / 2;
        const unit = middle / reach;
        const width = Math.PI / axes;
        pen.strokeStyle = `hsl(${hue} 100% 55%)`;
        pen.lineWidth = thickness * unit;
        pen.beginPath();
        for (let image = 0; image < 2 * axes; image++) {
            const spot = ({ x, y }) => {
                const radius = Math.hypot(x, y);
                const angle = Math.atan2(x, -y);
                const seen = (image % 2 ? -angle : angle) + image * width + turn;
                return [middle + radius * Math.sin(seen) * unit, middle - radius * Math.cos(seen) * unit];
            };
            pen.moveTo(...spot(from));
            pen.lineTo(...spot(to));
        }
        pen.stroke();
        isDrawn = false;
    };

    const down = e => {
        canvas.setPointerCapture(e.pointerId);
        const spot = place(e);
        strokes.set(e.pointerId, { spot, thickness: 0.03 });
        line(spot, { x: spot.x + 0.0005, y: spot.y }, 0.03);
        if (!hasDrawing) {
            hasDrawing = true;
            listener.invokeMethodAsync('OnDrawing');
        }
        wake();
    };

    const move = e => {
        const stroke = strokes.get(e.pointerId);
        if (!stroke) {
            return;
        }
        for (const event of e.getCoalescedEvents?.().length ? e.getCoalescedEvents() : [e]) {
            const spot = place(event);
            const length = Math.hypot(spot.x - stroke.spot.x, spot.y - stroke.spot.y);
            if (length < 0.004) {
                continue;
            }
            // A quick hand draws a thin line.
            stroke.thickness += (Math.max(0.012, 0.036 - length * 0.22) - stroke.thickness) * 0.25;
            hue = (hue + length * 130) % 360;
            line(stroke.spot, spot, stroke.thickness);
            stroke.spot = spot;
        }
        wake();
    };

    const up = e => strokes.delete(e.pointerId);
    const lost = e => e.preventDefault();
    const restored = () => {
        prepare();
        wake();
    };

    prepare();
    canvas.addEventListener('pointerdown', down);
    canvas.addEventListener('pointermove', move);
    canvas.addEventListener('pointerup', up);
    canvas.addEventListener('pointercancel', up);
    canvas.addEventListener('webglcontextlost', lost);
    canvas.addEventListener('webglcontextrestored', restored);
    const watcher = new ResizeObserver(fit);
    watcher.observe(canvas);

    const clear = () => {
        pen.clearRect(0, 0, TEXTURE, TEXTURE);
        hasDrawing = false;
        isDrawn = false;
        strokes.clear();
        fit();
    };

    return {
        isTurning: () => turning,
        setAxes(count) {
            axes = count;
            unfolded = still ? 1 : 0;
            wake();
        },
        setTurning(on) {
            turning = on;
            wake();
        },
        setAlone(on) {
            wantsAlone = on;
            wake();
        },
        shake() {
            seed = 1 + Math.random() * 60;
            clear();
            unfolded = still ? 1 : 0;
            wake();
        },
        clear,
        stop() {
            cancelAnimationFrame(frame);
            frame = -1;
            watcher.disconnect();
            gl.getExtension('WEBGL_lose_context')?.loseContext();
        },
    };
}
