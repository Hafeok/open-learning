// The content on this device. The browser only offers a cache on https and localhost; elsewhere the app
// works, but fetches the content every time.
const open = async () => 'caches' in window ? await caches.open('fundament-content') : null;
const url = key => new URL(`content-cache/${key}`, document.baseURI).href;

const find = async key => await (await open())?.match(url(key));

// One question for all of them: there are thousands, and asking for each takes seconds.
export async function findMissing(keys) {
    const cache = await open();
    if (!cache) {
        return []; // Nothing can be kept, so nothing is worth fetching before it is needed.
    }
    const here = new Set((await cache.keys()).map(request => request.url));
    return keys.filter(key => !here.has(url(key)));
}

export const readBlob = async key => await (await find(key))?.blob() ?? null;

/** A recording that is published together with others and is not on the device yet. Null when it cannot be fetched. */
export async function fetchFromPack(pack, offset, size) {
    try {
        const response = await fetch(new URL(`content/${pack}`, document.baseURI));
        return response.ok ? (await response.blob()).slice(offset, offset + size, 'audio/mpeg') : null;
    } catch {
        return null;
    }
}

export const read = async key => await (await find(key))?.text() ?? null;

export const write = async (key, text) => { await (await open())?.put(url(key), new Response(text)); };

export const writeSpeech = async (key, bytes) => {
    await (await open())?.put(url(key), new Response(bytes, { headers: { 'content-type': 'audio/mpeg' } }));
};

export async function remove(keys) {
    const cache = await open();
    await Promise.all(keys.map(key => cache?.delete(url(key))));
}

export async function keepOnly(keys) {
    const cache = await open();
    const kept = new Set(keys.map(url));
    for (const request of await cache?.keys() ?? []) {
        if (!kept.has(request.url)) {
            await cache.delete(request);
        }
    }
}
