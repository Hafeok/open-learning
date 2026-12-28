// Dragging and drawing on the answers.

/**
 * Lets the tiles in the element be dragged to its slots. Tapping is handled by the component; a drag
 * only moves the tile here and reports the slot it was dropped on.
 */
export function enableDrag(root, listener) {
    const snap = parseFloat(getComputedStyle(document.documentElement).getPropertyValue('--snap')) || 40;
    const slots = () => [...root.querySelectorAll('[data-slot]')];
    let drag = null;

    const distance = (slot, x, y) => {
        const r = slot.getBoundingClientRect();
        return Math.hypot(Math.max(r.left - x, 0, x - r.right), Math.max(r.top - y, 0, y - r.bottom));
    };
    const nearest = (x, y) => slots()
        .map(slot => [slot, distance(slot, x, y)])
        .filter(([, d]) => d <= snap)
        .sort((a, b) => a[1] - b[1])[0]?.[0];

    root.addEventListener('pointerdown', e => {
        const tile = e.target.closest('[data-tile]');
        if (tile && !tile.disabled) {
            drag = { tile, x: e.clientX, y: e.clientY, moved: false };
            tile.setPointerCapture(e.pointerId);
        }
    });
    root.addEventListener('pointermove', e => {
        if (!drag) {
            return;
        }

        const dx = e.clientX - drag.x, dy = e.clientY - drag.y;
        if (!drag.moved && Math.hypot(dx, dy) < 10) {
            return;
        }

        drag.moved = true;
        drag.tile.style.transform = `translate(${dx}px,${dy}px)`;
        const near = nearest(e.clientX, e.clientY);
        slots().forEach(s => s.classList.toggle('is-near', s === near));
    });

    const end = e => {
        if (!drag) {
            return;
        }

        const { tile, moved } = drag;
        drag = null;
        tile.style.transform = '';
        slots().forEach(s => s.classList.remove('is-near'));
        if (!moved) {
            return;
        }

        // The click that follows a drag must not also pick the tile.
        const swallow = c => { c.stopPropagation(); c.preventDefault(); };
        window.addEventListener('click', swallow, { capture: true, once: true });
        setTimeout(() => window.removeEventListener('click', swallow, { capture: true }), 0);

        const slot = e.type === 'pointerup' ? nearest(e.clientX, e.clientY) : null;
        if (slot) {
            listener.invokeMethodAsync('OnDropped', Number(tile.dataset.tile), Number(slot.dataset.slot));
        }
    };
    root.addEventListener('pointerup', end);
    root.addEventListener('pointercancel', end);
}

/** Reports the cell under the pointer while it is down, so a shape can be drawn in one movement. */
export function enableDraw(root, listener) {
    let last = null;
    const report = e => {
        const cell = document.elementFromPoint(e.clientX, e.clientY)?.closest('[data-cell]');
        if (e.buttons && cell && root.contains(cell) && cell !== last) {
            last = cell;
            listener.invokeMethodAsync('OnDrawn', ...cell.dataset.cell.split(' ').map(Number));
        }
    };
    root.addEventListener('pointerdown', e => { last = null; report(e); });
    root.addEventListener('pointermove', report);
}

const wheels = new WeakMap();

/**
 * Lets the child turn a wheel: by dragging it, by tapping a tooth or with the arrow keys. It always comes to rest at a tooth.
 * Calls OnTurned(subject) when it rests, and on the way when the hand is slow enough to read what goes by.
 */
export function enableWheel(root, listener) {
    const count = Number(root.dataset.count), slots = Number(root.dataset.slots), step = 360 / slots;
    let turn = parseFloat(root.style.getPropertyValue('--turn')), told = Math.round(turn / step) % count;
    let drag = null, run = 0, waiting = 0;

    const tell = () => {
        const subject = ((Math.round(turn / step) % count) + count) % count;
        if (subject !== told && root.isConnected) {
            told = subject;
            listener.invokeMethodAsync('OnTurned', subject);
        }
    };
    const show = to => {
        turn = to;
        root.style.setProperty('--turn', `${turn}deg`);
        clearTimeout(waiting);
        waiting = setTimeout(tell, 90);
    };
    const rest = () => {
        clearTimeout(waiting);
        tell();
    };
    const glide = to => {
        const from = turn, id = ++run, begun = performance.now(), time = Math.min(1600, 250 + Math.abs(to - from) * 6);
        if (matchMedia('(prefers-reduced-motion: reduce)').matches) {
            show(to);
            rest();
            return;
        }

        const frame = now => {
            if (run !== id || !root.isConnected) {
                return;
            }

            const part = Math.min(1, Math.max(0, (now - begun) / time));
            show(from + (to - from) * (1 - (1 - part) ** 3));
            part < 1 ? requestAnimationFrame(frame) : rest();
        };
        requestAnimationFrame(frame);
    };
    const place = () => Math.round(turn / step);
    const angle = e => {
        const r = root.getBoundingClientRect();
        return Math.atan2(e.clientY - r.top - r.height / 2, e.clientX - r.left - r.width / 2) * 180 / Math.PI;
    };

    root.addEventListener('pointerdown', e => {
        run++;
        drag = { last: angle(e), moved: 0, slot: e.target.closest('[data-slot]')?.dataset.slot };
        root.setPointerCapture(e.pointerId);
    });
    root.addEventListener('pointermove', e => {
        if (!drag) {
            return;
        }

        const now = angle(e), by = ((now - drag.last + 540) % 360) - 180;
        drag.last = now;
        drag.moved += Math.abs(by);
        if (drag.moved > 2) {
            show(turn + by);
        }
    });
    const end = e => {
        if (!drag) {
            return;
        }

        const { moved, slot } = drag;
        drag = null;
        let to = place();
        if (e.type === 'pointerup' && moved <= 2 && slot !== undefined) {
            // The shorter way round.
            const ahead = (((Number(slot) - to) % slots) + slots) % slots;
            to += ahead > slots / 2 ? ahead - slots : ahead;
        }

        glide(to * step);
    };
    root.addEventListener('pointerup', end);
    root.addEventListener('pointercancel', end);
    root.addEventListener('keydown', e => {
        const by = { ArrowUp: -1, ArrowLeft: -1, ArrowDown: 1, ArrowRight: 1 }[e.key];
        if (by) {
            e.preventDefault();
            glide((place() + by) * step);
        }
    });

    wheels.set(root, subject => {
        let to = place() + 4;
        while (((to % count) + count) % count !== subject) {
            to++;
        }

        glide(to * step);
    });
}

/** Spins a wheel on to a subject. */
export function spinWheel(root, subject) {
    wheels.get(root)?.(subject);
}
