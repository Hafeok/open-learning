// The published app, served as a static host would. Each test has its own host, so it can publish something
// new or disappear.
import { expect, test } from '@playwright/test';
import { createHash } from 'node:crypto';
import { readFile } from 'node:fs/promises';
import { createServer } from 'node:http';
import { extname } from 'node:path';

const site = new URL('../../artifacts/site/wwwroot/', import.meta.url);
const types = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.wasm': 'application/wasm', '.svg': 'image/svg+xml' };
const sha256 = (text, encoding) => createHash('sha256').update(text).digest(encoding);
const published = path => readFile(new URL(path, site), 'utf8');

const host = {
    async start() {
        this.changed = {};
        this.requests = [];
        this.server = createServer(async (request, response) => {
            const path = new URL(request.url, 'http://localhost').pathname.slice(1);
            this.requests.push(path);
            const read = async p => this.changed[p] ?? await readFile(new URL(p, site));
            const [file, body] = await read(path || 'index.html').then(b => [path || 'index.html', b])
                .catch(async () => ['index.html', await read('index.html')]);
            response.writeHead(200, { 'content-type': types[extname(file)] ?? 'application/octet-stream' }).end(body);
        });
        await new Promise(resolve => this.server.listen(0, resolve));
        this.url = `http://localhost:${this.server.address().port}/`;
    },
    async stop() {
        this.server.closeAllConnections();
        await new Promise(resolve => this.server.close(resolve));
    },
    /** Publishes a figure and a new content version. The hash can be made wrong. */
    async publishContent(version, damaged = false) {
        const manifest = JSON.parse(await published('content/manifest.json'));
        const figure = `<svg><title>${version}</title></svg>`;
        manifest.version = version;
        manifest.files.push({ path: 'figures/new.svg', sha256: sha256(damaged ? 'other' : figure, 'hex') });
        this.changed['content/figures/new.svg'] = figure;
        this.changed['content/manifest.json'] = JSON.stringify(manifest);
    },
};

const question = 'Hvorfor er en husbåd en båd, når et bådehus er et hus?';
const figure = 'house-and-boat';
const recordingOf = text => `content/speech/${sha256(text, 'hex').slice(0, 16)}.mp3`;
const recording = recordingOf(question);

/** The recordings of the module's texts that are published and not of its question, from the index of the build. */
const recordingsInside = async () => {
    const index = JSON.parse(await published('content/index.json'));
    const names = index.modules.find(m => m.summary.conceptId === 'sammensatte-ord').recordings;
    const paths = new Set(JSON.parse(await published('content/manifest.json')).files.map(f => `content/${f.path}`));
    return names.map(n => `content/speech/${n}.mp3`).filter(p => p !== recording && paths.has(p));
};

/** Publishes a recording of the question. The hash can be made wrong. */
const publishRecording = async (damaged = false) => {
    const sound = await readFile(new URL('./tone.mp3', import.meta.url));
    const manifest = JSON.parse(await published('content/manifest.json'));
    manifest.version = 'recorded';
    // Without the figures, because the recordings come after them and there are thousands.
    manifest.files = manifest.files.filter(f => !/^(speech|figures)\//.test(f.path) || f.path === `figures/${figure}.svg`);
    manifest.files.push({ path: recording.slice('content/'.length), sha256: sha256(damaged ? 'other' : sound, 'hex') });
    host.changed[recording] = sound;
    host.changed['content/manifest.json'] = JSON.stringify(manifest);
};
/** The cache finds a file by its hash, so two equal files take up one place in it. */
const differentFiles = () => new Set(JSON.parse(host.changed['content/manifest.json']).files.map(f => f.sha256)).size;
const cached = page => page.evaluate(async () =>
    (await (await caches.open('fundament-content')).keys()).filter(r => !r.url.includes('/places/')).length);

const version = page => page.getByText(/^Indhold: /);
const ready = page => page.evaluate(() => navigator.serviceWorker.ready.then(r => r.active.state));

test.beforeEach(() => host.start());
test.afterEach(() => host.server.listening ? host.stop() : undefined);

test('opens and saves without a network after the first visit', async ({ page, context }) => {
    await page.goto(`${host.url}foraeldre`);
    await expect(version(page)).toContainText('Det er det nyeste.');
    await ready(page);
    await host.stop();
    await page.close();

    const offline = await context.newPage();
    await offline.goto(host.url);
    await offline.getByRole('button', { name: 'Profil 1' }).click();
    await offline.getByRole('link', { name: 'Alle fag' }).click();
    await offline.getByRole('link', { name: 'Fysik', exact: true }).click();
    await offline.getByRole('link', { name: 'Hele kortet' }).click();
    await offline.getByRole('button', { name: /^Sammenhænge, Kræfter og maskiner/ }).click();
    await offline.getByRole('link', { name: /^Udveksling/ }).click();
    await offline.getByRole('button', { name: 'Vælg som mål' }).click();
    await offline.waitForURL('**/kort'); // The app goes there once the goal is saved.
    await offline.goto(`${host.url}foraeldre`);
    await expect(offline.getByRole('heading', { name: 'På vej mod Udveksling' })).toBeVisible();
    await expect(version(offline)).toContainText('Der er ikke forbindelse');
});

test('new content is used from the next screen, and only what changed is fetched', async ({ page }) => {
    await page.goto(`${host.url}foraeldre`);
    await expect(version(page)).toContainText('Det er det nyeste.');
    await host.publishContent('new');
    host.requests = [];

    await page.reload();
    await expect(version(page)).toContainText('Nyt indhold er hentet');
    await expect(version(page)).not.toContainText('Indhold: new');
    // The figures, the recordings and the species of the first visit can still be on their way in the background.
    expect(host.requests.filter(r => /^content\/(?!speech\/|tree\/species\/|figures\/(?!new))/.test(r)).sort()).toEqual(['content/figures/new.svg', 'content/manifest.json']);

    await page.getByRole('link', { name: 'Luk' }).click();
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(version(page)).toContainText('Indhold: new');
});

test('figures and recordings are fetched in the background and work without a network', async ({ page, context }) => {
    await publishRecording();
    await page.goto(`${host.url}foraeldre`);
    await expect(version(page)).toContainText('Det er det nyeste.');
    await expect(page.getByText(/^Oplæsning: 1 af /)).toBeVisible();
    await expect.poll(() => host.requests.includes(recording)).toBe(true);
    const files = differentFiles();
    await expect.poll(() => cached(page)).toBe(files + 1);
    await ready(page);
    await host.stop();
    await page.close();

    const offline = await context.newPage();
    await offline.addInitScript(() => {
        window.played = [];
        window.Audio = class extends Audio {
            constructor() {
                super();
                this.addEventListener('ended', () => window.played.push(this.src));
            }
        };
    });
    await offline.goto(host.url);
    await offline.getByRole('button', { name: 'Profil 1' }).click();
    await expect(offline.getByRole('heading', { level: 1 })).not.toHaveText('Hvem er du?');
    await offline.evaluate(() => Blazor.navigateTo('modul/sammensatte-ord'));
    await offline.getByRole('button', { name: 'Læs op' }).first().click();
    await expect.poll(() => offline.evaluate(() => window.played)).toEqual([expect.stringMatching(/^blob:/)]);
    await offline.getByRole('button', { name: 'Se hvordan' }).click();
    await expect(offline.locator('.app-figure svg')).toBeVisible();
});

test('the recordings of a module come when it is opened, and then work without a network', async ({ page, context }) => {
    // Without the figures, because the recordings come after them and there are thousands.
    const manifest = JSON.parse(await published('content/manifest.json'));
    manifest.files = manifest.files.filter(f => !/^(figures|tree\/species)\//.test(f.path));
    host.changed['content/manifest.json'] = JSON.stringify(manifest);
    const inside = await recordingsInside();
    const all = manifest.files.filter(f => f.path.startsWith('speech/')).length;
    const fetched = () => new Set(host.requests.filter(r => r.startsWith('content/speech/')));
    expect(inside.length).toBeGreaterThan(5);

    await page.goto(host.url);
    await page.getByRole('button', { name: 'Profil 1' }).click();
    await expect.poll(() => fetched().has(recording)).toBe(true);
    // The background is done when everything but the recordings of the unopened places is on the device.
    let before = -1;
    await expect.poll(() => { const same = before === fetched().size; before = fetched().size; return same; }, { intervals: [1000] }).toBe(true);
    expect(before).toBeLessThan(all / 5);
    expect(inside.filter(r => fetched().has(r))).toEqual([]);

    await page.evaluate(() => Blazor.navigateTo('modul/sammensatte-ord'));
    await expect.poll(() => inside.filter(r => !fetched().has(r))).toEqual([]);
    expect(fetched().size).toBeLessThan(all / 5);
    const count = fetched().size;
    await expect.poll(() => page.evaluate(async () => (await (await caches.open('fundament-content')).matchAll())
        .filter(r => r.headers.get('content-type') === 'audio/mpeg').length)).toBe(count);
    await ready(page);

    // The next visit fetches none of them again.
    host.requests = [];
    await page.reload();
    await page.getByRole('button', { name: 'Profil 1' }).click();
    await page.evaluate(() => Blazor.navigateTo('modul/sammensatte-ord'));
    await expect(page.getByRole('button', { name: 'Se hvordan' })).toBeVisible();
    await page.waitForTimeout(1000);
    expect([...fetched()]).toEqual([]);
    await host.stop();
    await page.close();

    const offline = await context.newPage();
    await offline.addInitScript(() => {
        window.started = [];
        window.Audio = class extends Audio {
            constructor() {
                super();
                this.addEventListener('playing', () => window.started.push(this.src));
            }
        };
    });
    await offline.goto(host.url);
    await offline.getByRole('button', { name: 'Profil 1' }).click();
    await offline.evaluate(() => Blazor.navigateTo('modul/sammensatte-ord'));
    await offline.getByRole('button', { name: 'Se hvordan' }).click();
    await offline.getByRole('button', { name: 'Læs op' }).first().click();
    await expect.poll(() => offline.evaluate(() => window.started)).toEqual([expect.stringMatching(/^blob:/)]);
});

test('a damaged recording does not stop new content', async ({ page }) => {
    await publishRecording(true);
    await page.goto(`${host.url}foraeldre`);
    await expect(version(page)).toContainText('Indhold: recorded');
    await expect.poll(() => host.requests.includes(recording)).toBe(true);
    const files = differentFiles();
    await expect.poll(() => cached(page)).toBe(files);
});

test('damaged content is not used', async ({ page }) => {
    await page.goto(`${host.url}foraeldre`);
    await expect(version(page)).toContainText('Det er det nyeste.');
    await host.publishContent('new', true);
    await page.reload();
    await expect(version(page)).toContainText('Det nyeste passer ikke');
    await page.getByRole('link', { name: 'Luk' }).click();
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(version(page)).not.toContainText('Indhold: new');
});

test('a new app takes over when the old one is closed', async ({ page, context }) => {
    // Without the figures and recordings: the browser waits until they are fetched before it looks for a new app.
    const manifest = JSON.parse(await published('content/manifest.json'));
    manifest.files = manifest.files.filter(f => !/^(speech|figures)\//.test(f.path));
    host.changed['content/manifest.json'] = JSON.stringify(manifest);

    const title = p => p.evaluate(() => getComputedStyle(document.documentElement).getPropertyValue('--app-test'));
    await page.goto(host.url);
    await expect(page.getByRole('heading', { name: 'Hvem er du?' })).toBeVisible();
    await ready(page);
    await page.reload();

    const css = `${await published('app.css')}\n:root{--app-test:new}`;
    const assets = JSON.parse((await published('service-worker-assets.js')).replace(/^[^{]*|;\s*$/g, ''));
    assets.version = 'new';
    assets.assets.find(a => a.url === 'app.css').hash = `sha256-${sha256(css, 'base64')}`;
    host.changed['app.css'] = css;
    host.changed['service-worker-assets.js'] = `self.assetsManifest = ${JSON.stringify(assets)};`;

    await page.reload();
    await page.evaluate(async () => {
        const registration = await navigator.serviceWorker.ready;
        while (!registration.waiting) {
            await new Promise(resolve => setTimeout(resolve, 50));
        }
    });
    await page.reload();
    expect(await title(page)).toBe('');
    await page.close();

    // The browser needs a moment to retire the old one, and a window that opens before that keeps it alive.
    let next;
    await expect(async () => {
        await next?.close();
        await new Promise(resolve => setTimeout(resolve, 500));
        next = await context.newPage();
        await next.goto(host.url);
        expect(await title(next)).toBe('new');
    }).toPass();
    await expect(next.getByRole('heading', { name: 'Hvem er du?' })).toBeVisible();
});

test('the page of the design system is not published', async ({ page }) => {
    await page.goto(`${host.url}design`);
    await expect(page.getByRole('heading', { name: 'Den side findes ikke.' })).toBeVisible();
});
