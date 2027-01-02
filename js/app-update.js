// How far the browser is with a new version of the app itself. service-worker.published.js fetches it and tells
// how many files it has. While developing there is nothing to fetch.
let registration, notify;
let fetched = { done: 0, all: 0 };
let isChecking = true, isUnreachable = false, hasFailed = false;

const phase = () =>
    registration?.active && registration.waiting ? 'Ready'
        : registration?.installing ? 'Fetching'
            : hasFailed ? 'Failed'
                : isChecking ? 'Checking'
                    : isUnreachable ? 'Unreachable' : 'UpToDate';

const tell = () => notify(phase(), fetched.done, fetched.all);

function follow(worker) {
    if (!worker) {
        return;
    }
    fetched = { done: 0, all: 0 };
    hasFailed = false;
    worker.addEventListener('statechange', () => {
        hasFailed = worker.state === 'redundant' && !registration.waiting;
        tell();
    });
}

export async function watch(listener) {
    notify = (...state) => listener.invokeMethodAsync('Report', ...state);
    if (!navigator.serviceWorker) {
        return notify('Unavailable', 0, 0);
    }
    navigator.serviceWorker.addEventListener('message', event => {
        if (event.data?.all) {
            fetched = event.data;
            tell();
        }
    });
    registration = await navigator.serviceWorker.getRegistration() ?? await navigator.serviceWorker.ready;
    follow(registration.installing);
    registration.addEventListener('updatefound', () => {
        follow(registration.installing);
        tell();
    });
    await check();
}

/** Asks the host for a newer app now. Otherwise the browser waits until everything else is fetched. */
export async function check() {
    if (!registration) {
        return;
    }
    isChecking = true;
    isUnreachable = hasFailed = false;
    tell();
    try {
        await registration.update();
    } catch {
        isUnreachable = true;
    }
    isChecking = false;
    tell();
}

/** Lets the new app take over at once, and opens it. */
export function takeOver() {
    const worker = registration?.waiting;
    if (!worker) {
        return location.reload(); // It took over in the meantime.
    }
    worker.addEventListener('statechange', () => worker.state === 'activated' && location.reload());
    worker.postMessage('take over');
}
