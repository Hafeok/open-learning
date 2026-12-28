// Figures the child can move. The svg says what moves in its data- attributes, and this file is the only thing that reads them.
// One number drives the whole figure. A track says what a part does along the way: "0:0,0 10:120,0" is a move from 0,0 to 120,0
// while the number goes from 0 to 10. The attributes are described in the README of the design system.

const numbers = text => text.trim().split(/[\s,]+/).map(Number);

const track = text => text.trim().split(/\s+/).map(stop => {
    const [at, values] = stop.split(':');
    return [Number(at), values.split(',').map(Number)];
});

/** What the track says at a value: straight lines between its stops, and still outside them. */
const at = (stops, value) => {
    const next = stops.findIndex(s => s[0] >= value);
    if (next === 0 || next < 0) {
        return stops.at(next)[1];
    }

    const [[from, a], [to, b]] = [stops[next - 1], stops[next]];
    return a.map((x, i) => x + (b[i] - x) * (value - from) / (to - from));
};

/** Makes the figure in the element follow the slider, the knob in the drawing and the button that sets it going. */
export function enableLive(root) {
    const svg = root.querySelector('svg[data-live]');
    const slider = root.querySelector('input[type=range]');
    const [go, pause] = root.querySelectorAll('button');
    const [from, to] = numbers(svg.dataset.live);
    const range = to - from;
    const step = Number(svg.dataset.step) || 0;
    const isLoop = 'loop' in svg.dataset;
    const time = (Number(svg.dataset.time) || 5) * 1000;
    const start = Number(svg.dataset.start ?? from);

    // --- What the number does ---

    let way = 1; // 1 while the number grows, and -1 while it falls.
    const inside = v => isLoop ? from + (((v - from) % range) + range) % range : Math.min(to, Math.max(from, v));
    const parts = [...svg.querySelectorAll('[data-move],[data-turn],[data-size],[data-show],[data-way],[data-count]')].map(element => {
        const d = element.dataset;
        const [x, y] = d.around ? numbers(d.around) : [0, 0];
        const [move, turn, size, count] = [d.move, d.turn, d.size, d.count].map(t => t && track(t));
        const show = d.show ? numbers(d.show) : [-Infinity, Infinity];
        const phase = Number(d.phase) || 0;
        const decimals = Number(d.decimals) || 0;
        return value => {
            const v = phase ? inside(value + phase * range) : value;
            if (move || turn || size) {
                let how = move ? `translate(${at(move, v).join(' ')})` : '';
                how += turn ? ` rotate(${at(turn, v)[0]} ${x} ${y})` : '';
                how += size ? ` translate(${x} ${y}) scale(${at(size, v).join(' ')}) translate(${-x} ${-y})` : '';
                element.setAttribute('transform', how.trim());
            }

            if (d.show || d.way) {
                const isThere = v >= show[0] && v < show[1] && (!d.way || Number(d.way) === way);
                element.setAttribute('visibility', isThere ? 'visible' : 'hidden');
            }

            if (count) {
                element.textContent = at(count, v)[0].toFixed(decimals).replace('.', ',').replace('-', '−');
            }
        };
    });

    let value = start;
    const set = wanted => {
        // In a loop the number jumps from one end to the other, so the short way round is the way it went.
        const gone = isLoop ? inside(wanted - value + from + range / 2) - from - range / 2 : inside(wanted) - value;
        way = Math.sign(Math.round(gone / range * 1e6)) || way;
        value = inside(wanted);
        const shown = step ? from + Math.round((value - from) / step) * step : value;
        parts.forEach(part => part(shown));
        slider.value = shown;
    };

    // --- The button ---

    let playing = 0;
    const stop = () => {
        cancelAnimationFrame(playing);
        playing = 0;
        swap(pause, go);
    };
    // The one that is hidden cannot keep the focus of the keyboard.
    const swap = (old, fresh) => {
        const hadFocus = document.activeElement === old;
        old.hidden = true;
        fresh.hidden = false;
        if (hadFocus) {
            fresh.focus();
        }
    };
    pause.addEventListener('click', stop);
    go.addEventListener('click', () => {
        if (!isLoop && value >= to) {
            set(from);
        }

        swap(go, pause);
        let last = null;
        const frame = now => {
            // The figure can be gone: the child went on while it moved.
            if (!root.isConnected) {
                return;
            }

            set(value + (last === null ? 0 : range * (now - last) / time));
            last = now;
            if (!isLoop && value >= to) {
                stop();
                back();
            } else {
                playing = requestAnimationFrame(frame);
            }
        };
        playing = requestAnimationFrame(frame);
    });

    // --- The slider and the knob ---

    const back = () => {
        if ('spring' in svg.dataset) {
            set(start);
            way = 1; // At rest it looks as it did at first.
            set(start);
        }
    };
    slider.addEventListener('change', back);
    slider.min = from;
    slider.max = to;
    slider.step = step || range / 200;
    slider.addEventListener('input', () => {
        stop();
        set(Number(slider.value));
    });

    svg.querySelectorAll('[data-grip]').forEach(grip => {
        const [x, y] = numbers(grip.dataset.grip);
        grip.classList.add('f-grip');
        grip.insertAdjacentHTML('beforeend',
            `<g class="f-knob" transform="translate(${x} ${y})"><circle r="44" fill="transparent"/><circle class="f-knob-face" r="19"/>` +
            '<path d="M-11 0H11M0 -11V11M-8 -3L-11 0L-8 3M8 -3L11 0L8 3M-3 -8L0 -11L3 -8M-3 8L0 11L3 8"/></g>');

        const point = e => new DOMPoint(e.clientX, e.clientY).matrixTransform(svg.getScreenCTM().inverse());
        const pull = grip.dataset.turn ? turnPull(grip) : movePull(grip);
        let drag = null;
        grip.addEventListener('pointerdown', e => {
            stop();
            drag = pull(point(e));
            grip.setPointerCapture(e.pointerId);
            e.preventDefault();
        });
        grip.addEventListener('pointermove', e => drag && set(drag(point(e))));
        const letGo = () => {
            drag = null;
            back();
        };
        grip.addEventListener('pointerup', letGo);
        grip.addEventListener('pointercancel', letGo);
    });

    /** Pulling a part round its middle. Its track is one straight line, so every degree is worth the same. */
    function turnPull(grip) {
        const [x, y] = numbers(grip.dataset.around);
        const stops = track(grip.dataset.turn);
        const slope = (stops.at(-1)[1][0] - stops[0][1][0]) / (stops.at(-1)[0] - stops[0][0]);
        const angle = p => Math.atan2(p.y - y, p.x - x) * 180 / Math.PI;
        return first => {
            let last = angle(first);
            let v = value;
            return p => {
                const now = angle(p);
                v += (((now - last + 540) % 360) - 180) / slope;
                last = now;
                if (!isLoop) {
                    v = inside(v);
                }

                return v;
            };
        };
    }

    /** Pulling a part along its track. Where the track crosses itself, the part stays on the way it was on. */
    function movePull(grip) {
        const stops = track(grip.dataset.move);
        return first => {
            const [x, y] = at(stops, value);
            let v = value;
            return p => {
                const [wx, wy] = [x + p.x - first.x, y + p.y - first.y];
                let best = Infinity;
                let found = v;
                for (let i = 1; i < stops.length; i++) {
                    const [[va, [ax, ay]], [vb, [bx, by]]] = [stops[i - 1], stops[i]];
                    const [dx, dy] = [bx - ax, by - ay];
                    const share = Math.min(1, Math.max(0, ((wx - ax) * dx + (wy - ay) * dy) / (dx * dx + dy * dy || 1)));
                    const here = va + share * (vb - va);
                    const away = Math.abs(here - v) / range;
                    const cost = Math.hypot(ax + share * dx - wx, ay + share * dy - wy) + 60 * (isLoop ? Math.min(away, 1 - away) : away);
                    if (cost < best) {
                        [best, found] = [cost, here];
                    }
                }

                return v = found;
            };
        };
    }

    set(start);
}
