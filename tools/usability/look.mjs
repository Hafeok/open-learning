// Opens the app the way it is used at home, takes a picture of each screen and measures what can be measured.
// It finds what an eye skips: a button below the edge, a target too small for a finger, one drawing with two meanings.
// It never says that a screen is good. How to use it is in docs/udvikling.md.
//
//   dotnet run --project src/Fundament.App                              (leave it running)
//   node tools/usability/look.mjs /tmp/look                             (the screens in Screens, on every device)
//   node tools/usability/look.mjs /tmp/look --device=ipad fag/Matematik modul/tandhjul
//
// For a walk with taps, import open() from a script of your own. Playwright comes from tests/e2e, or from the machine.

import { createHash, randomUUID } from 'node:crypto';
import { mkdir, readFile, writeFile } from 'node:fs/promises';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';

const Site = process.env.FUNDAMENT ?? 'http://localhost:5080';

// The iPad on its side has the bars of Safari taken off. The numbers are CSS pixels.
export const Devices = {
    ipad: { viewport: { width: 1180, height: 700 }, hasTouch: true, isMobile: true },
    'ipad-portrait': { viewport: { width: 820, height: 1180 }, hasTouch: true, isMobile: true },
    phone: { viewport: { width: 390, height: 664 }, hasTouch: true, isMobile: true },
    screen: { viewport: { width: 1920, height: 1080 } },
};

export const Screens = [
    '', 'hjem', 'fag', 'fag/Matematik', 'fag/Matematik?alle=true', 'fag/Matematik/kort', 'koncept/tandhjul',
    'modul/tandhjul', 'modul/tandhjul/kilder', 'mit-trae', 'maal', 'mig', 'dyr', 'grundstoffer', 'kalejdoskop', 'hvorfor',
    'foraeldre',
];

const Begun = { taelle: 5, 'sammenligne-tal': 5, plus: 5, minus: 2 };

// The lowest that components.css and app.css use on purpose for a child: 64 on touch, three quarters of 76 with a mouse.
const Limits = { touch: 64, mouse: 57, gap: 8, text: 20 };

const require = createRequire(import.meta.url);

function playwright() {
    for (const name of ['../../tests/e2e/node_modules/@playwright/test', 'playwright']) {
        try {
            return require(name);
        } catch (e) {
            if (e.code !== 'MODULE_NOT_FOUND') {
                throw e;
            }
        }
    }
    throw new Error('Playwright is missing. Run npm install in tests/e2e.');
}

// A made-up child, by default one who has mastered the first concepts and is in the middle of one.
function someoneWith(answers) {
    const events = Object.entries(answers).flatMap(([concept, count], hour) => Array.from({ length: count }, (_, i) =>
        `<urn:uuid:${randomUUID()}> a f:TaskAnswered ; f:profile f:profil-1 ; f:device "look" ; f:concept f:${concept} ;
            f:task f:look-${concept}-${i} ; f:answer "1" ; f:correct true ;
            f:at "2026-01-01T0${hour}:00:0${i}Z"^^<http://www.w3.org/2001/XMLSchema#dateTime> .`));
    return `@prefix f: <https://example.org/fundament#> .\n${events.join('\n')}`;
}

/**
 * A browser with the app open. `child` is 'new', 'begun', or the number of right answers in each concept: { minus: 4 }.
 * go(route) moves inside the app: a reload would forget which child it is. look(name) takes the picture and measures.
 * press(locator) presses like a finger. Playwright's own tap waits for a grey button to wake up, and a child does not.
 */
export async function open({ device = 'ipad', child = 'begun', out = '/tmp/look' } = {}) {
    await mkdir(out, { recursive: true });
    const browser = await playwright().chromium.launch();
    const context = await browser.newContext({ ...Devices[device], locale: 'da-DK' });
    const page = await context.newPage();
    page.setDefaultTimeout(30_000);
    const screens = [];
    const errors = [];
    page.on('pageerror', e => errors.push(String(e)));
    page.on('console', m => m.type() === 'error' && errors.push(m.text()));

    const settle = async () => {
        await page.waitForFunction(() => document.querySelector('h1, main'));
        await page.evaluate(() => document.fonts.ready);
        await page.waitForTimeout(700); // The drawings come after the page. The network is never quiet: the app fetches all its content.
    };
    if (child !== 'new') {
        await page.goto(`${Site}/foraeldre/backup`);
        await page.getByLabel('Vælg fil').setInputFiles(
            { name: 'child.ttl', mimeType: 'text/turtle', buffer: Buffer.from(someoneWith(child === 'begun' ? Begun : child)) });
        await page.getByRole('status').waitFor();
    }
    await page.goto(Site);
    const door = page.locator('.app-who .f-who').first();
    await door.or(page.locator('.app-home')).first().waitFor();

    const go = async route => {
        if (route !== '' && await door.isVisible()) {
            await door.click();
            await page.locator('.app-home').waitFor();
        }
        await page.evaluate(to => Blazor.navigateTo(to), route === '' ? '/' : `/${route}`);
        await settle();
    };
    const look = async name => {
        await settle();
        const file = `${name.replace(/[^\w-]+/g, '-') || 'start'}--${device}.png`;
        await page.screenshot({ path: `${out}/${file}` });
        const measured = await page.evaluate(measure, { ...Limits, target: Devices[device].hasTouch ? Limits.touch : Limits.mouse });
        for (const control of measured.controls) {
            control.drawing &&= createHash('sha256').update(control.drawing).digest('hex').slice(0, 8);
        }
        const screen = { name, device, file, errors: errors.splice(0), ...measured };
        screens.push(screen);
        return screen;
    };
    const press = async locator => {
        await locator.scrollIntoViewIfNeeded();
        const box = await locator.boundingBox();
        const [x, y] = [box.x + box.width / 2, box.y + box.height / 2];
        await (Devices[device].hasTouch ? page.touchscreen.tap(x, y) : page.mouse.click(x, y));
        await page.waitForTimeout(400);
    };
    return { page, go, look, press, screens, close: () => browser.close() };
}

// Runs in the page.
function measure(limits) {
    const root = document.documentElement;
    const isSeen = e => e.checkVisibility({ opacityProperty: true, visibilityProperty: true }) && e.getBoundingClientRect().width > 0;
    // What lies outside a list that scrolls, or a tree that is dragged, is not covered. It is further on.
    const isCutOff = (e, x, y) => {
        for (let p = e.parentElement; p && p !== document.body; p = p.parentElement) {
            const box = p.getBoundingClientRect();
            if (getComputedStyle(p).overflowX !== 'visible' && (x < box.left || x > box.right || y < box.top || y > box.bottom)) {
                return true;
            }
        }
        return false;
    };
    const nameOf = e => (e.getAttribute('aria-label') ?? e.labels?.[0]?.innerText ?? e.innerText ?? '').replace(/\s+/g, ' ').trim();
    const controls = [...document.querySelectorAll('a[href], button, input, select, textarea, summary, [role=slider], [tabindex="0"]')]
        .filter(isSeen).map(e => {
            const box = (e.labels?.[0] ?? e).getBoundingClientRect();
            const [x, y] = [box.x + box.width / 2, box.y + box.height / 2];
            const isAway = isCutOff(e, x, y);
            const isInside = x >= 0 && y >= 0 && x < innerWidth && y < innerHeight && !isAway;
            const top = isInside ? document.elementFromPoint(x, y) : null;
            const drawings = e.querySelectorAll('svg');
            return {
                name: nameOf(e), isMain: e.classList.contains('f-btn--main') || !!e.querySelector('.f-btn--main'),
                x: Math.round(box.x), y: Math.round(box.y), width: Math.round(box.width), height: Math.round(box.height),
                isBelow: box.bottom > innerHeight + 1, isAway, isBeside: !isAway && (box.right > innerWidth + 1 || box.x < -1),
                coveredBy: top && !e.contains(top) && !top.contains(e) ? `${top.tagName.toLowerCase()}.${top.className.baseVal ?? top.className}` : null,
                drawing: e.matches('.f-btn') && drawings.length === 1 ? drawings[0].innerHTML : null,
                hasWords: e.innerText?.trim().length > 0, isSaid: !!e.closest('[data-say]') || e.matches('.f-btn--speech'),
            };
        });

    const texts = [];
    const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT);
    while (walker.nextNode()) {
        const parent = walker.currentNode.parentElement;
        const text = walker.currentNode.textContent.trim();
        if (text && !parent.closest('svg, script, style') && isSeen(parent)) {
            const box = parent.getBoundingClientRect();
            const range = document.createRange();
            range.selectNodeContents(walker.currentNode);
            const lines = new Set([...range.getClientRects()].map(r => Math.round(r.y))).size;
            texts.push({ text, isBroken: lines > text.split(/[\s-]+/).length, size: parseFloat(getComputedStyle(parent).fontSize), isAtOnce: box.y < innerHeight && box.bottom > 0 && !isCutOff(parent, box.x + box.width / 2, box.y + box.height / 2) });
        }
    }

    const cut = [...document.querySelectorAll('main *, header *, footer *')].filter(e => !e.closest('svg') && isSeen(e)
        && getComputedStyle(e).overflowX !== 'visible' && e.childElementCount === 0 && e.scrollWidth > e.clientWidth + 1 && e.innerText);
    const close = [];
    const atOnce = controls.filter(c => !c.isBelow && !c.isBeside && !c.isAway);
    atOnce.forEach((a, i) => atOnce.slice(i + 1).forEach(b => {
        const [dx, dy] = [Math.max(a.x, b.x) - Math.min(a.x + a.width, b.x + b.width), Math.max(a.y, b.y) - Math.min(a.y + a.height, b.y + b.height)];
        if (Math.max(dx, dy) < limits.gap - 1 && Math.max(dx, dy) > -4) {
            close.push(`${a.name} | ${b.name}`);
        }
    }));
    return {
        heading: document.querySelector('h1')?.innerText ?? null,
        pages: +(root.scrollHeight / innerHeight).toFixed(1),
        isWide: root.scrollWidth > innerWidth + 1,
        choices: atOnce.length,
        words: texts.filter(t => t.isAtOnce).flatMap(t => t.text.split(/\s+/)).length,
        nameless: controls.filter(c => !c.name).length,
        mains: controls.filter(c => c.isMain).map(c => c.name),
        mainsBelow: controls.filter(c => c.isMain && c.isBelow).map(c => c.name),
        small: controls.filter(c => Math.min(c.width, c.height) < limits.target).map(c => `${c.name} ${c.width}x${c.height}`),
        covered: controls.filter(c => c.coveredBy).map(c => `${c.name} (${c.coveredBy})`),
        beside: controls.filter(c => c.isBeside).map(c => c.name),
        silent: controls.filter(c => !c.hasWords && !c.isSaid).map(c => c.name),
        close, cut: [...cut.map(e => e.innerText), ...texts.filter(t => t.isBroken).map(t => `${t.text} (broken inside a word)`)],
        smallText: [...new Set(texts.filter(t => t.size < limits.text).map(t => `${t.size}px ${t.text.slice(0, 40)}`))],
        controls,
    };
}

/** All the pictures of a device on one sheet, for the first look. */
async function sheet(app, out, device) {
    const pictures = await Promise.all(app.screens.map(async s =>
        `<figure><img src="data:image/png;base64,${(await readFile(`${out}/${s.file}`)).toString('base64')}"><figcaption>${s.name || 'start'}</figcaption></figure>`));
    const page = await app.page.context().browser().newPage({ viewport: { width: 1800, height: 1000 } });
    await page.setContent(`<style>body{display:grid;grid-template-columns:repeat(4,1fr);gap:16px;font:20px sans-serif}figure{margin:0}img{width:100%;border:1px solid}</style>${pictures.join('')}`);
    await page.screenshot({ path: `${out}/sheet--${device}.png`, fullPage: true });
}

/** The same drawing under several names, and the same name on several drawings, over all the screens. */
export function meanings(screens) {
    const pairs = screens.flatMap(s => s.controls.filter(c => c.drawing && c.name).map(c => ({ ...c, name: c.name.split(':')[0] })));
    const several = (key, value) => [...Map.groupBy(pairs, key)]
        .map(([k, group]) => [k, [...new Set(group.map(value))]]).filter(([, values]) => values.length > 1);
    return {
        drawings: several(p => p.drawing, p => p.name).map(([, names]) => names),
        names: several(p => p.name, p => p.drawing).map(([name]) => name),
    };
}

/** Names no finger can ask for, and on how many screens. One that is silent everywhere is one fault, not noise. */
export function silence(screens) {
    const names = screens.flatMap(s => [...new Set(s.silent)]);
    return [...Map.groupBy(names, n => n)].map(([name, group]) => [name, group.length]).sort((a, b) => b[1] - a[1]).slice(0, 10);
}

/** A table to begin from. The whole of it is in report.json. */
export function summary(screens) {
    const list = values => values.length === 0 ? '' : `${values.length}: ${values.slice(0, 3).join('; ')}`;
    const lines = [
        `Small: under ${Limits.touch} px on touch, ${Limits.mouse} with a mouse. Close: under ${Limits.gap} px apart.`, '',
        '| Screen | Device | Screens long | Choices | Words | Main | Main below | Small | Covered or outside | Close | Cut | Silent | Small text | Errors |',
        '|---|---|---|---|---|---|---|---|---|---|---|---|---|---|',
        ...screens.map(s => `| ${[s.name || 'start', s.device, `${s.pages}${s.isWide ? ', too wide' : ''}`, s.choices, s.words, s.mains.length,
            list(s.mainsBelow), list(s.small), list([...s.covered, ...s.beside]), list(s.close), list(s.cut), list(s.silent),
            list(s.smallText), list(s.errors)].map(c => String(c).replace(/\s+/g, ' ').replaceAll('|', '/')).join(' | ')} |`),
    ];
    const { drawings, names } = meanings(screens);
    return [...lines, '', 'One drawing, several names:', ...drawings.map(d => `- ${d.join(', ')}`), '',
        'One name, several drawings:', ...names.map(n => `- ${n}`), '',
        'Silent when a finger rests on it, by number of screens:', ...silence(screens).map(([name, count]) => `- ${name}: ${count}`), ''].join('\n');
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
    const options = process.argv.slice(2);
    const flag = name => options.find(o => o.startsWith(`--${name}=`))?.split('=')[1];
    const [out = '/tmp/look', ...routes] = options.filter(o => !o.startsWith('--'));
    const devices = flag('device')?.split(',') ?? Object.keys(Devices);
    const screens = (await Promise.all(devices.map(async device => {
        const app = await open({ device, out, child: flag('child') ?? 'begun' });
        try {
            for (const route of routes.length > 0 ? routes : Screens) {
                await app.go(route);
                await app.look(route);
            }
            await sheet(app, out, device);
        } finally {
            await app.close();
        }
        return app.screens;
    }))).flat();
    await writeFile(`${out}/report.json`, JSON.stringify(screens, null, 1));
    await writeFile(`${out}/report.md`, summary(screens));
    console.log(summary(screens));
}
