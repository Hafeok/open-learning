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
