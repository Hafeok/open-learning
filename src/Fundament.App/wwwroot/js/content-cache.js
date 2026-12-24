// The content on this device. The browser only offers a cache on https and localhost; elsewhere the app
// works, but fetches the content every time.
const open = async () => 'caches' in window ? await caches.open('fundament-content') : null;
const url = key => new URL(`content-cache/${key}`, document.baseURI).href;

const find = async key => await (await open())?.match(url(key));

export const has = async key => await find(key) !== undefined;

export const readBlob = async key => await (await find(key))?.blob() ?? null;

export const read = async key => await (await find(key))?.text() ?? null;

export const write = async (key, text) => { await (await open())?.put(url(key), new Response(text)); };

export const writeSpeech = async (key, bytes) => {
    await (await open())?.put(url(key), new Response(bytes, { headers: { 'content-type': 'audio/mpeg' } }));
};

export async function keepOnly(keys) {
    const cache = await open();
    const kept = new Set(keys.map(url));
    for (const request of await cache?.keys() ?? []) {
        if (!kept.has(request.url)) {
            await cache.delete(request);
        }
    }
}
