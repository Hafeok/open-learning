// The few things a page cannot do from .NET. No network calls belong here.

import { fetchFromPack, readBlob } from './content-cache.js';

// --- Speech -------------------------------------------------------------------------------------

// One player for all recordings: Safari only lets a player start on its own once a tap has started it.
const player = new Audio();
let source = null;

/** Plays a recording, from this device if it is there. Returns false when it cannot be played. */
export async function play({ path, sha256, pack, offset, size }) {
    stopSpeaking();
    const recording = await readBlob(sha256) ?? (pack ? await fetchFromPack(pack, offset, size) : null);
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

/** Scrolls no further than it takes to show all of the element. */
// The way onward also gets the focus, so Enter on a keyboard goes on without the mouse.
export function reveal(element) {
    element.scrollIntoView({ block: 'nearest' });
    element.querySelector('.f-btn--main')?.focus({ preventScroll: true });
}

export function beginStep() {
    scrollTo(0, 0);
    document.querySelector('main .f-btn--main')?.focus({ preventScroll: true });
}

// The answer button is grey until there is an answer. A press on it points at what is missing, without a word.
export function pointAtMissing() {
    const main = document.querySelector('main');
    const missing = main?.querySelector('[aria-label$=": tomt"], .f-answer')
        ?? [...main?.querySelectorAll('button:not(:disabled), input:not(:disabled), [tabindex="0"]') ?? []]
            .find(e => !e.matches('.f-btn--speech, [aria-disabled=true]') && !e.closest('.f-row.label'));
    if (missing) {
        missing.scrollIntoView({ block: 'nearest' });
        missing.classList.remove('is-missing');
        void missing.offsetWidth; // Lets the same place be pointed at once more.
        missing.classList.add('is-missing');
        setTimeout(() => missing.classList.remove('is-missing'), 1500);
    }
}

// Quick presses on the way onward are one press: the next would pass a step the child has not seen. An answer always counts, and
// it starts the clock, so the reply is not passed either. A key that is held down is one press too.
export function enableOneStep() {
    let last = -Infinity;
    document.addEventListener('click', e => {
        const button = e.target.closest?.('[data-once]');
        if (!button) {
            return;
        }

        if (button.dataset.once !== 'after' && e.timeStamp - last < 300) {
            e.preventDefault();
            e.stopPropagation();
        }
        last = e.timeStamp;
    }, true);
    document.addEventListener('keydown', e => {
        if (e.repeat && e.target.closest?.('[data-once]')) {
            e.preventDefault();
        }
    }, true);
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
    enableOneStep();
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
