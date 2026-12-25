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

export const read = async key => await (await find(key))?.text() ?? null;

export const write = async (key, text) => { await (await open())?.put(url(key), new Response(text)); };

export const writeSpeech = async (key, bytes) => {
    await (await open())?.put(url(key), new Response(bytes, { headers: { 'content-type': 'audio/mpeg' } }));
};

// The places opened here lie beside their recordings, so the browser never evicts one without the other. One entry
// each: two that are opened at once cannot overwrite each other.
const places = url('places/');

export const addPlace = async place => { await write(`places/${encodeURIComponent(place)}`, ''); };

export const readPlaces = async () => (await (await open())?.keys() ?? [])
    .filter(request => request.url.startsWith(places))
    .map(request => decodeURIComponent(request.url.slice(places.length)));

export async function keepOnly(keys) {
    const cache = await open();
    const kept = new Set(keys.map(url));
    for (const request of await cache?.keys() ?? []) {
        if (!kept.has(request.url) && !request.url.startsWith(places)) {
            await cache.delete(request);
        }
    }
}
