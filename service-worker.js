/* Manifest version: X/pEcXGX */
// Keeps the app's own files on the device, so it opens without a network. A new version is fetched whole
// and takes over when every window with the old one is closed, or when an adult asks for it on the page for parents. The content has its own cache and is left alone.
self.importScripts('./service-worker-assets.js');

const prefix = 'fundament-app-';
const cacheName = prefix + self.assetsManifest.version;
const base = new URL('./', self.location).href;
const assets = self.assetsManifest.assets.filter(a => !/^content\/|^service-worker/.test(a.url));
const known = new Set(assets.map(a => new URL(a.url, base).href));

self.addEventListener('install', event => event.waitUntil(install()));

// Every file that arrives is kept, so a visit that ends halfway is continued by the next. The browser checks each
// against its hash, and the cache belongs to this version, so what is in it is right.
async function install() {
    const cache = await caches.open(cacheName);
    const here = new Set((await cache.keys()).map(request => request.url));
    const missing = assets.filter(a => !here.has(new URL(a.url, base).href));
    let done = assets.length - missing.length;
    const fetchSome = async () => {
        for (let asset = missing.shift(); asset; asset = missing.shift()) {
            await keep(cache, new Request(asset.url, { integrity: asset.hash, cache: 'no-cache' }));
            done++;
            await tell(done);
        }
    };
    await tell(done);
    await Promise.all(Array.from({ length: 6 }, fetchSome));
}

/** Some hosts redirect index.html to the folder, and the browser refuses to open a page with a response that was redirected. */
async function keep(cache, request) {
    const response = await fetch(request);
    if (!response.ok) {
        throw new TypeError(`${request.url} answered ${response.status}`);
    }
    await cache.put(request, response.redirected ? new Response(response.body, { headers: { 'content-type': response.headers.get('content-type') } }) : response);
}

/** Tells the open windows how many files are here. js/app-update.js listens. */
async function tell(done) {
    for (const client of await self.clients.matchAll({ type: 'window', includeUncontrolled: true })) {
        client.postMessage({ done, all: assets.length });
    }
}

self.addEventListener('message', event => {
    if (event.data === 'take over') {
        event.waitUntil(self.skipWaiting());
    }
});

self.addEventListener('activate', event => event.waitUntil(
    caches.keys().then(keys => Promise.all(
        keys.filter(key => key.startsWith(prefix) && key !== cacheName).map(key => caches.delete(key))))));

self.addEventListener('fetch', event => {
    const url = event.request.mode === 'navigate' ? new URL('index.html', base).href : event.request.url;
    if (event.request.method === 'GET' && known.has(url)) {
        event.respondWith(caches.open(cacheName)
            .then(cache => cache.match(url))
            .then(cached => cached ?? fetch(event.request)));
    }
});
