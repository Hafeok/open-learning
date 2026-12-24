// The few things a page cannot do from .NET. No network calls belong here.

import { readBlob } from './content-cache.js';

// --- Speech -------------------------------------------------------------------------------------

// One player for all recordings: Safari only lets a player start on its own once a tap has started it.
const player = new Audio();
let source = null;

/** Plays a recording, from this device if it is there. Returns false when it cannot be played. */
export async function play(path, sha256) {
    stopSpeaking();
    const recording = await readBlob(sha256);
    source = recording && URL.createObjectURL(recording);
    player.src = source ?? new URL(`content/${path}`, document.baseURI).href;
    try {
        await player.play();
        return true;
    } catch (e) {
        // A new tap or a new screen stopped it. That is not a recording that is missing.
        return e.name === 'AbortError';
    }
}

// Only voices that run on the device: a remote voice would send the text to its vendor.
const danishVoice = () => speechSynthesis.getVoices().find(v => v.localService && /^da\b/i.test(v.lang));

/** The name of the local Danish voice, or null. Browsers load their voices after the page. */
export async function findVoice() {
    if (!('speechSynthesis' in window)) {
        return null;
    }

    for (let attempt = 0; attempt < 10 && speechSynthesis.getVoices().length === 0; attempt++) {
        await new Promise(resolve => setTimeout(resolve, 100));
    }

    return danishVoice()?.name ?? null;
}

/** Reads the text and reports the index of the word being said, and -1 at the end. */
export function speak(text, listener) {
    stopSpeaking();
    const utterance = new SpeechSynthesisUtterance(text);
    utterance.voice = danishVoice();
    utterance.lang = 'da-DK';
    utterance.rate = 0.9;
    utterance.onboundary = e => {
        if (e.name !== 'sentence') {
            listener.invokeMethodAsync('OnWord', text.slice(0, e.charIndex + 1).trimEnd().split(' ').length - 1);
        }
    };
    utterance.onend = utterance.onerror = () => listener.invokeMethodAsync('OnWord', -1);
    speechSynthesis.speak(utterance);
}

export function stopSpeaking() {
    window.speechSynthesis?.cancel();
    player.pause();
    if (source) {
        URL.revokeObjectURL(source);
        source = null;
    }
}

// --- Dragging tiles into slots --------------------------------------------------------------------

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

/** Scrolls no further than it takes to show all of the element. */
// The way onward also gets the focus, so Enter on a keyboard goes on without the mouse.
export function reveal(element) {
    element.scrollIntoView({ block: 'nearest' });
    element.querySelector('.f-btn--main')?.focus({ preventScroll: true });
}

// Three rising notes when a concept is mastered. Made here, so there is no file to fetch.
export function celebrate() {
    try {
        const audio = new (window.AudioContext ?? window.webkitAudioContext)();
        [523.25, 659.25, 783.99].forEach((pitch, i) => {
            const start = audio.currentTime + i * 0.14;
            const note = audio.createOscillator();
            const volume = audio.createGain();
            note.type = 'triangle';
            note.frequency.value = pitch;
            volume.gain.setValueAtTime(0.0001, start);
            volume.gain.exponentialRampToValueAtTime(0.18, start + 0.02);
            volume.gain.exponentialRampToValueAtTime(0.0001, start + 0.5);
            note.connect(volume).connect(audio.destination);
            note.start(start);
            note.stop(start + 0.55);
        });
        setTimeout(() => audio.close(), 1500);
    } catch {
        // No sound is not worth an error. The stone still falls into place.
    }
}

// --- This device ----------------------------------------------------------------------------------

export const readSetting = key => localStorage.getItem(key);
export const writeSetting = (key, value) => localStorage.setItem(key, value);

/** Asks the browser not to evict the log. Returns whether it promised. */
export const persist = async () => await navigator.storage?.persist?.() ?? false;

export function download(name, text) {
    const url = URL.createObjectURL(new Blob([text], { type: 'text/turtle;charset=utf-8' }));
    const link = Object.assign(document.createElement('a'), { href: url, download: name });
    link.click();
    setTimeout(() => URL.revokeObjectURL(url), 1000);
}

// A press that rests on a button with a name says the name and does not press the button.
export function enableNames(listener) {
    const rest = 600;
    let timer = 0;
    let start = null;
    let said = false;
    const stop = () => { clearTimeout(timer); start = null; };
    document.addEventListener('pointerdown', e => {
        const button = e.target.closest?.('[data-say]');
        said = false;
        stop();
        if (!button) {
            return;
        }
        start = { x: e.clientX, y: e.clientY };
        timer = setTimeout(() => {
            said = true;
            listener.invokeMethodAsync('Say', button.dataset.say);
        }, rest);
    }, true);
    document.addEventListener('pointermove', e => {
        if (start && Math.hypot(e.clientX - start.x, e.clientY - start.y) > 12) {
            stop();
        }
    }, true);
    for (const type of ['pointerup', 'pointercancel']) {
        document.addEventListener(type, stop, true);
    }
    document.addEventListener('click', e => {
        if (said) {
            said = false;
            e.preventDefault();
            e.stopPropagation();
        }
    }, true);
    document.addEventListener('contextmenu', e => {
        if (e.target.closest?.('[data-say]')) {
            e.preventDefault();
        }
    });
}

// --- The skill tree -----------------------------------------------------------------------------

export function enablePan(canvas) {
    let from = null;
    let isMoved = false;
    canvas.addEventListener('pointerdown', e => {
        isMoved = false;
        from = e.pointerType === 'mouse' && e.button === 0
            ? { x: e.clientX + canvas.scrollLeft, y: e.clientY + canvas.scrollTop, startX: e.clientX, startY: e.clientY } : null;
    });
    canvas.addEventListener('pointermove', e => {
        if (!from || !e.buttons) {
            from = null;
            canvas.classList.remove('is-held');
            return;
        }
        // A hand is never quite still, so a small move is still a press.
        if (isMoved || Math.hypot(e.clientX - from.startX, e.clientY - from.startY) > 6) {
            isMoved = true;
            canvas.classList.add('is-held');
            canvas.scrollTo(from.x - e.clientX, from.y - e.clientY);
        }
    });
    canvas.addEventListener('pointerup', () => { from = null; canvas.classList.remove('is-held'); });
    // The end of a drag is not a press on the module under the mouse.
    canvas.addEventListener('click', e => {
        if (isMoved) {
            e.stopPropagation();
            e.preventDefault();
            isMoved = false;
        }
    }, true);
}

export function showInTree(canvas, id) {
    const inner = canvas?.firstElementChild;
    if (!inner) {
        return;
    }
    const wasWhole = inner.style.zoom !== '';
    inner.style.zoom = '';
    if (id === null) {
        inner.style.zoom = Math.min(1, canvas.clientWidth / inner.offsetWidth, canvas.clientHeight / inner.offsetHeight);
        return;
    }
    const tile = document.getElementById(id);
    if (tile) {
        // The tile stands on its middle, so its left edge is where its middle is.
        canvas.scrollTo({
            left: inner.offsetLeft + tile.offsetLeft - canvas.clientWidth / 2,
            top: inner.offsetTop + tile.offsetTop + tile.offsetHeight / 2 - canvas.clientHeight / 2,
            behavior: wasWhole || matchMedia('(prefers-reduced-motion:reduce)').matches ? 'instant' : 'smooth',
        });
    }
}

export const jump = id => document.getElementById(id)?.scrollIntoView({ block: 'start', behavior: 'smooth' });
