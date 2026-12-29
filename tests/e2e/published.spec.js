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
        this.redirectsIndex = false;
        this.server = createServer(async (request, response) => {
            const path = new URL(request.url, 'http://localhost').pathname.slice(1);
            this.requests.push(path);
            if (this.redirectsIndex && path === 'index.html') {
                return response.writeHead(308, { location: '/' }).end();
            }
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
const recording = `content/speech/${sha256(question, 'hex').slice(0, 16)}.mp3`;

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
const cached = page => page.evaluate(async () => (await (await caches.open('fundament-content')).keys()).length);

const version = page => page.getByText(/^Indhold: /);
const ready = page => page.evaluate(() => navigator.serviceWorker.ready.then(r => r.active.state));

/** Publishes the content without the figures and recordings: there are thousands. */
const publishWithoutTheRest = async () => {
    const manifest = JSON.parse(await published('content/manifest.json'));
    manifest.files = manifest.files.filter(f => !/^(speech|figures)\//.test(f.path));
    host.changed['content/manifest.json'] = JSON.stringify(manifest);
};
/** Publishes a new app, where one file is different. */
const publishApp = async () => {
    const css = `${await published('app.css')}\n:root{--app-test:new}`;
    const assets = JSON.parse((await published('service-worker-assets.js')).replace(/^[^{]*|;\s*$/g, ''));
    assets.version = 'new';
    assets.assets.find(a => a.url === 'app.css').hash = `sha256-${sha256(css, 'base64')}`;
    host.changed['app.css'] = css;
    host.changed['service-worker-assets.js'] = `self.assetsManifest = ${JSON.stringify(assets)};`;
};
const title = page => page.evaluate(() => getComputedStyle(document.documentElement).getPropertyValue('--app-test'));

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

test('the first visit shows how far it is with opening', async ({ page }) => {
    await publishWithoutTheRest();
    const share = () => page.locator('.app-opening').evaluate(bar =>
        Math.round(100 * parseFloat(getComputedStyle(bar, '::before').width) / bar.clientWidth));
    const hold = async path => {
        const body = await readFile(new URL(path, site));
        let release;
        host.changed[path] = new Promise(resolve => { release = () => resolve(body); });
        return release;
    };
    const assembly = JSON.parse((await published('service-worker-assets.js')).replace(/^[^{]*|;\s*$/g, ''))
        .assets.find(a => /Fundament\.Domain\..*wasm$/.test(a.url)).url;
    const releaseApp = await hold(assembly);
    const releaseContent = await hold('content/index.json');

    await page.goto(host.url, { waitUntil: 'commit' });
    await expect.poll(share).toBeGreaterThan(30);
    expect(await share()).toBeLessThan(50);
    releaseApp();
    await expect.poll(share).toBeGreaterThan(70);
    expect(await share()).toBeLessThan(80);
    releaseContent();
    await expect(page.getByRole('heading', { name: 'Hvem er du?' })).toBeVisible();
    await expect(page.locator('.app-opening')).toHaveCount(0);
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

test('a subject without sound is not fetched, and its sound can be chosen again', async ({ page }) => {
    // Without the figures, because the recordings come after them and there are thousands.
    const manifest = JSON.parse(await published('content/manifest.json'));
    const names = JSON.parse(await published('content/index.json')).modules
        .find(m => m.summary.conceptId === 'sammensatte-ord').recordings.map(n => `speech/${n}.mp3`);
    const speech = manifest.files.filter(f => names.includes(f.path));
    manifest.files = manifest.files.filter(f => !/^(speech|figures|tree\/species)\//.test(f.path)).concat(speech);
    host.changed['content/manifest.json'] = JSON.stringify(manifest);
    const inside = speech.map(f => `content/${f.path}`).filter(p => p !== recording);
    expect(inside.length).toBeGreaterThan(5);
    const fetched = () => host.requests.filter(r => r.startsWith('content/speech/'));
    const sounds = () => page.evaluate(async () => (await (await caches.open('fundament-content')).matchAll())
        .filter(r => r.headers.get('content-type') === 'audio/mpeg').length);
    const danish = page.getByRole('button', { name: /^Dansk, \d+ MB$/ });
    const open = async () => {
        await page.goto(host.url);
        await page.getByRole('button', { name: 'Profil 1' }).click();
        await page.evaluate(() => Blazor.navigateTo('modul/sammensatte-ord'));
    };

    await page.goto(`${host.url}foraeldre/lyd`);
    await expect(danish).toHaveAttribute('aria-pressed', 'true');
    await expect.poll(sounds).toBe(speech.length);
    await danish.click();
    await expect(danish).toHaveAttribute('aria-pressed', 'false');
    await expect.poll(sounds).toBe(speech.length - inside.length);

    // Neither the next visit nor opening the module tells the host anything.
    host.requests = [];
    await open();
    await page.getByRole('button', { name: 'Se hvordan' }).click();
    await expect(page.getByRole('button', { name: 'Tilbage' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'Læs op' })).toHaveCount(0);
    await page.waitForTimeout(1000);
    expect(fetched()).toEqual([]);

    await page.goto(`${host.url}foraeldre/lyd`);
    await danish.click();
    await expect.poll(sounds).toBe(speech.length);
    expect(fetched().sort()).toEqual(inside.sort());
    host.requests = [];
    await open(); // The child is still at the step it left.
    await expect(page.getByRole('button', { name: 'Tilbage' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'Læs op' }).first()).toBeVisible();
    expect(fetched()).toEqual([]);
});

test('a site that is open to all waits with the sound until an adult chooses it', async ({ page }) => {
    const manifest = JSON.parse(await published('content/manifest.json'));
    const names = JSON.parse(await published('content/index.json')).modules
        .find(m => m.summary.conceptId === 'sammensatte-ord').recordings.map(n => `speech/${n}.mp3`);
    const speech = manifest.files.filter(f => names.includes(f.path));
    manifest.files = manifest.files.filter(f => !/^(speech|figures|tree\/species)\//.test(f.path)).concat(speech);
    manifest.speechIsChosen = true;
    host.changed['content/manifest.json'] = JSON.stringify(manifest);
    const inside = speech.map(f => `content/${f.path}`).filter(p => p !== recording);
    const fetched = () => host.requests.filter(r => r.startsWith('content/speech/')).sort();

    await page.goto(host.url);
    const choose = page.getByRole('link', { name: 'Til en voksen: Vælg, hvad der kan læses højt' });
    await expect(choose).toBeVisible();
    // The question is on the card, so it always has sound.
    await expect.poll(fetched).toContain(recording);
    await page.waitForTimeout(1000);
    expect(fetched().filter(f => inside.includes(f))).toEqual([]);

    await choose.click();
    const all = page.getByRole('button', { name: /^Alle fag, \d+ MB$/ });
    await expect(all).toHaveAttribute('aria-pressed', 'false');
    await all.click();
    await expect(all).toHaveAttribute('aria-pressed', 'true');
    await expect.poll(fetched).toEqual(expect.arrayContaining(inside));

    // The choice is remembered.
    await page.goto(host.url);
    await expect(page.getByRole('heading', { name: 'Hvem er du?' })).toBeVisible();
    await expect(choose).toHaveCount(0);
});

test('a recording in a pack is played before it is on the device', async ({ page }) => {
    await publishRecording();
    const sound = host.changed[recording];
    delete host.changed[recording];
    const manifest = JSON.parse(host.changed['content/manifest.json']);
    Object.assign(manifest.files.find(f => `content/${f.path}` === recording), { pack: 'packs/1.bin', offset: 3, size: sound.length });
    host.changed['content/manifest.json'] = JSON.stringify(manifest);
    // The background gets a damaged pack and keeps nothing of it, so the tap has to fetch it again.
    host.changed['content/packs/1.bin'] = 'damaged';
    await page.addInitScript(() => {
        window.played = [];
        window.Audio = class extends Audio {
            constructor() {
                super();
                this.addEventListener('ended', () => window.played.push(this.src));
            }
        };
    });
    await page.goto(host.url);
    await page.getByRole('button', { name: 'Profil 1' }).click();
    await page.evaluate(() => Blazor.navigateTo('modul/sammensatte-ord'));
    await expect.poll(() => host.requests).toContain('content/packs/1.bin');
    host.changed['content/packs/1.bin'] = Buffer.concat([Buffer.from('abc'), sound, Buffer.from('def')]);
    await page.getByRole('button', { name: 'Læs op' }).first().click();
    await expect.poll(() => page.evaluate(() => window.played)).toEqual([expect.stringMatching(/^blob:/)]);
    expect(host.requests).not.toContain(recording);
});

test('opens without a network from a host that redirects index.html', async ({ page, context }) => {
    host.redirectsIndex = true;
    await publishWithoutTheRest();
    await page.goto(host.url);
    await expect(page.getByRole('heading', { name: 'Hvem er du?' })).toBeVisible();
    await ready(page);
    await host.stop();
    await page.close();

    const offline = await context.newPage();
    await offline.goto(`${host.url}foraeldre`);
    await expect(version(offline)).toContainText('Der er ikke forbindelse');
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
    await publishWithoutTheRest();

    await page.goto(host.url);
    await expect(page.getByRole('heading', { name: 'Hvem er du?' })).toBeVisible();
    await ready(page);
    await page.reload();

    await publishApp();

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

test('the page for parents shows how far a new app is, continues after a break and lets it take over', async ({ page }) => {
    await publishWithoutTheRest();
    await page.goto(`${host.url}foraeldre`);
    const app = page.getByText(/^App'en: /);
    await expect(app).toContainText('Det er den nyeste.');

    // One file does not arrive, so the new app cannot be complete.
    await publishApp();
    const css = host.changed['app.css'];
    host.changed['app.css'] = 'damaged';
    await page.reload();
    await expect(app).toContainText('blev ikke hentet færdig');
    await expect(page.getByRole('button', { name: 'Skift til den nye udgave' })).toHaveCount(0);

    let release;
    host.changed['app.css'] = new Promise(resolve => { release = () => resolve(css); });
    host.requests = [];
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await expect(app).toContainText(/Henter, \d+ af \d+ filer/);
    const bar = page.getByRole('progressbar', { name: "App'en" });
    await expect.poll(() => bar.evaluate(b => b.max - b.value)).toBe(1);
    release();

    await expect(app).toContainText('hentet og klar');
    // The rest was kept from the first try.
    expect(host.requests.filter(r => r.startsWith('_framework/'))).toEqual([]);
    expect(await title(page)).toBe('');
    await page.getByRole('button', { name: 'Skift til den nye udgave' }).click();
    await expect.poll(() => title(page).catch(() => '')).toBe('new');
    await expect(app).toContainText('Det er den nyeste.');
});

test('the page of the design system is not published', async ({ page }) => {
    await page.goto(`${host.url}design`);
    await expect(page.getByRole('heading', { name: 'Den side findes ikke.' })).toBeVisible();
});
