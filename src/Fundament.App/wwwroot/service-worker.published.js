// Keeps the app's own files on the device, so it opens without a network. A new version is fetched whole
// and takes over when every window with the old one is closed. The content has its own cache and is left alone.
self.importScripts('./service-worker-assets.js');

const prefix = 'fundament-app-';
const cacheName = prefix + self.assetsManifest.version;
const base = new URL('./', self.location).href;
const assets = self.assetsManifest.assets.filter(a => !/^content\/|^service-worker/.test(a.url));
const known = new Set(assets.map(a => new URL(a.url, base).href));

self.addEventListener('install', event => event.waitUntil(
    caches.open(cacheName).then(cache => cache.addAll(
        assets.map(a => new Request(a.url, { integrity: a.hash, cache: 'no-cache' }))))));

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
