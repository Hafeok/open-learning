import { expect, test } from '@playwright/test';
import { createHash } from 'node:crypto';
import { readFile } from 'node:fs/promises';

const hashed = (path, body) => ({ path, sha256: createHash('sha256').update(body).digest('hex') });
const figure = '<svg viewBox="0 0 10 10" role="img" aria-label="Testfigur"><path d="M0 0h10v10z"/></svg>';
const manifest = JSON.parse(await readFile(new URL('../../src/Fundament.App/wwwroot/content/manifest.json', import.meta.url), 'utf8'));
const heavy = await readFile(new URL('./age.ttl', import.meta.url), 'utf8');
const forms = await readFile(new URL('./forms.ttl', import.meta.url), 'utf8');
const animals = await readFile(new URL('./animals.tree', import.meta.url), 'utf8');
const silhouettes = '<svg><symbol id="tree-lion" viewBox="0 0 512 512"><path d="M0 0h512v512z"/></symbol></svg>';
const tree = {
    'figures/tree.svg': silhouettes,
    'tree/animals.tree': animals,
    'tree/species.index': '01 1 Mammalia\n',
    'tree/species/01.tree': 'Mammalia\n Muridae\n  Mus\n   musculus\n',
};
const elements = await readFile(new URL('./elements.table', import.meta.url), 'utf8');
const sizes = await readFile(new URL('./sizes.ttl', import.meta.url), 'utf8');
const match = await readFile(new URL('./match.ttl', import.meta.url), 'utf8');
const line = await readFile(new URL('./line.ttl', import.meta.url), 'utf8');
const plane = await readFile(new URL('./plane.ttl', import.meta.url), 'utf8');
const turns = await readFile(new URL('./turns.ttl', import.meta.url), 'utf8');
const written = await readFile(new URL('./written.ttl', import.meta.url), 'utf8');
const sentence = await readFile(new URL('./sentence.ttl', import.meta.url), 'utf8');
const fill = await readFile(new URL('./fill.ttl', import.meta.url), 'utf8');
const evidence = await readFile(new URL('./evidence.ttl', import.meta.url), 'utf8');
const mirror = await readFile(new URL('./mirror.ttl', import.meta.url), 'utf8');
const dream = await readFile(new URL('./dream.ttl', import.meta.url), 'utf8');
const attempts = await readFile(new URL('./try.ttl', import.meta.url), 'utf8');
const module = await readFile(new URL('./module.ttl', import.meta.url), 'utf8');

test.beforeEach(async ({ page, context }) => {
    // Nothing may leave the device: any request to another origin fails the test.
    context.on('request', r => {
        if (!/^(http:\/\/localhost:5080|data:|blob:)/.test(r.url())) {
            throw new Error(`Request to another origin: ${r.url()}`);
        }
    });
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/'))
        .concat(hashed('curriculum/age.ttl', heavy), hashed('modules/test.ttl', module), hashed('figures/test.svg', figure),
            ...Object.entries(tree).map(([path, body]) => hashed(path, body)));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, files } }));
    await context.route('**/content/curriculum/age.ttl', route => route.fulfill({ body: heavy }));
    await context.route('**/content/modules/test.ttl', route => route.fulfill({ body: module }));
    await context.route('**/content/figures/test.svg', route => route.fulfill({ body: figure }));
    for (const [path, body] of Object.entries(tree)) {
        await context.route(`**/content/${path}`, route => route.fulfill({ body }));
    }
    await page.goto('/');
});

const chooseProfile = async (page, name = 'Profil 1') => {
    // A child who is alone on the device and has begun is not asked.
    const door = page.getByRole('button', { name });
    await expect(door.or(page.locator('.app-home'))).toBeVisible();
    if (await door.isVisible()) {
        await door.click();
    }

    await expect(page.getByRole('heading', { level: 1 })).not.toHaveText('Hvem er du?');
};

const openConcept = async (page, subject, concept) => {
    await page.getByRole('link', { name: 'Alle fag' }).click();
    await page.locator(`a[href="fag/${subject}"]`).click(); // By id: a label can change, an id never does.
    await page.getByRole('link', { name: 'Hele kortet' }).click();
    await page.getByRole('link', { name: concept }).click();
};

const openTasks = async page => {
    await page.goto('/');
    await chooseProfile(page);
    await openConcept(page, 'Sprog', /^Sammensatte ord/);
    await page.getByRole('link', { name: 'Gå i gang' }).click();
};

const place = async (page, tile, slot) => {
    await page.getByRole('button', { name: tile, exact: true }).click();
    await page.getByRole('button', { name: new RegExp(`^Felt ${slot}:`) }).click();
};

// After a wrong answer the tiles stay where the child put them. A tap on a slot takes its tile out.
const empty = async (page, count) => {
    for (let slot = 1; slot <= count; slot++) {
        await expect(page.getByRole('button', { name: `Felt ${slot}: tomt` })).toHaveCount(0);
        await page.getByRole('button', { name: new RegExp(`^Felt ${slot}:`) }).click();
        await expect(page.getByRole('button', { name: `Felt ${slot}: tomt` })).toBeVisible();
    }
};

const cut = async (page, first) => {
    await page.getByRole('button', { name: `Det første ord holder op efter ${first}`, exact: true }).click();
    await page.getByRole('button', { name: 'Svar' }).click();
};

// Everything between the header and the footer is seen at once, and neither lies on top of it.
const expectAllOnScreen = async page => {
    for (const part of ['header', 'main', 'footer']) {
        await expect(page.locator(`.f-screen > ${part}`)).toBeInViewport({ ratio: 1 });
    }
    const [header, content, footer] = await Promise.all(
        ['header', 'main > .f-stack', 'footer'].map(part => page.locator(`.f-screen > ${part}`).boundingBox()));
    expect(content.y).toBeGreaterThanOrEqual(header.y + header.height);
    expect(content.y + content.height).toBeLessThanOrEqual(footer.y);
};

// Two presses on the way onward faster than this are one, for the second would pass a step the child has not seen.
const onward = async (page, name) => {
    await page.waitForTimeout(300);
    await page.getByRole('button', { name, exact: true }).click();
};

const answer = page => page.getByRole('button', { name: 'Svar' }).click();
const next = page => onward(page, 'Næste opgave');

test('explanation, wrong answer, foundation and back, mastery @touch', async ({ page }) => {
    await openTasks(page);
    await expect(page.getByText('Et spørgsmål?')).toBeVisible();
    // Not everyone reads yet, so a button is a drawing with a name for the screen reader.
    await expect(page.locator('main .f-btn--icon')).toHaveCount(2);
    await expect(page.locator('main .f-btn--icon')).toHaveText(['', '']);
    await page.getByRole('button', { name: 'Se hvordan' }).click();
    await expect(page.getByRole('img', { name: 'Testfigur' })).toBeVisible();
    await onward(page, 'Næste');
    await onward(page, 'Prøv selv');

    // Wrong order: a hint, no answer given away, and a step down that leads back to the same task.
    await place(page, 'båd', 1);
    await place(page, 'hus', 2);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink 1.');
    await page.getByRole('link', { name: 'Gå et skridt ned: Læse ord' }).click();
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Læse ord');
    await page.getByRole('link', { name: 'Tilbage til Sammensatte ord' }).click();

    // What the child had answered is still there, so it can be put right.
    await empty(page, 2);
    await place(page, 'hus', 1);
    await place(page, 'båd', 2);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi 1.');
    await expect(page.getByRole('img', { name: '1 af 5 rigtige' })).toBeVisible();
    await next(page);

    for (const first of ['brand', 'is', 'sol']) {
        await cut(page, first);
        await next(page);
    }

    await cut(page, 'sne');
    await onward(page, 'Se, hvad du har bygget');
    await expect(page.getByRole('status')).toContainText('Nu kan du bygge videre på Sammensatte ord.');
    await expect(page.getByRole('link', { name: 'Videre til Maskinord' })).toBeVisible();

    await page.goto('/foraeldre');
    const months = ['januar', 'februar', 'marts', 'april', 'maj', 'juni', 'juli', 'august', 'september', 'oktober', 'november', 'december'];
    const today = await page.evaluate(() => { const d = new Date(); return [d.getDate(), d.getMonth(), d.getFullYear()]; });
    await expect(page.locator('section').filter({ has: page.getByRole('heading', { name: 'Mestret' }) }))
        .toContainText(`${today[0]}. ${months[today[1]]} ${today[2]}`);
});

test('a module says where its facts come from, and which pages someone has read @touch', async ({ page }) => {
    await openTasks(page);
    await page.getByRole('link', { name: 'Hvor ved vi det fra?' }).click();
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Hvor ved vi det fra?');
    await expect(page.getByRole('listitem').filter({ hasText: 'En husbåd er en båd, man bor på.' })).toContainText('Læst 25.12.2026');
    await expect(page.getByRole('listitem').filter({ hasText: 'En båd flyder.' })).toContainText('Ikke læst igennem endnu');
    const link = page.getByRole('link', { name: 'Husbåd, example.org' });
    await expect(link).toHaveAttribute('target', '_blank');
    await expect(link).toHaveAttribute('rel', 'noopener noreferrer');
    expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
    await page.getByRole('link', { name: 'Tilbage til Sammensatte ord' }).click();
    await expect(page.getByText('Et spørgsmål?')).toBeVisible();
});

test('the way around stays on one line in a narrow window, also under a long subject name', async ({ page }) => {
    await openTasks(page);
    await page.getByRole('button', { name: 'Se hvordan' }).click();
    await page.locator('.app-trail .f-node span').evaluate(name => name.textContent = 'Håndværk og design');
    for (const width of [820, 744]) {
        await page.setViewportSize({ width, height: 1180 });
        for (const name of ['Til opgaven', 'Hvor ved vi det fra?']) {
            await expect(page.locator('.f-screen > header').getByLabel(name)).toBeVisible();
        }
        expect((await page.locator('.f-screen > header').boundingBox()).height).toBeLessThan(100);
    }
});

test('the child goes back to an answer and makes it again @touch', async ({ page }) => {
    await openTasks(page);
    await page.getByRole('button', { name: 'Til opgaven' }).click();
    const back = page.getByRole('button', { name: 'Tilbage', exact: true });
    const forward = page.getByRole('button', { name: 'Næste', exact: true });
    await expect(page.getByRole('button', { name: 'Svar' })).toBeVisible();
    await expect(back).toHaveCount(0);

    // A wrong answer the child left is there with its tiles, and so is the right one after it.
    await place(page, 'båd', 1);
    await place(page, 'hus', 2);
    await answer(page);
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await page.getByRole('button', { name: 'En anden opgave' }).click();
    await cut(page, 'brand');
    await next(page);
    await expect(page.getByRole('img', { name: '1 af 5 rigtige' })).toBeVisible();

    await back.click();
    await expect(page.getByRole('button', { name: 'Det første ord holder op efter brand', exact: true })).toHaveAttribute('aria-pressed', 'true');
    await back.click();
    await expect(page.getByRole('button', { name: 'Felt 1: båd' })).toBeVisible();
    await expect(back).toHaveCount(0);
    for (const button of [forward, page.getByRole('button', { name: 'Svar' })]) {
        await expect(button).toBeInViewport({ ratio: 1 });
    }

    // Made again, it counts. The answer that was right already does not count twice.
    await empty(page, 2);
    await place(page, 'hus', 1);
    await place(page, 'båd', 2);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi 1.');
    await expect(page.getByRole('img', { name: '2 af 5 rigtige' })).toBeVisible();
    await next(page);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja.');
    await expect(page.getByRole('img', { name: '2 af 5 rigtige' })).toBeVisible();

    // The way forward ends at the task the child came from.
    await next(page);
    await expect(forward).toHaveCount(0);
    await cut(page, 'is');
    await expect(page.getByRole('img', { name: '3 af 5 rigtige' })).toBeVisible();
});

test('a tile can be dragged to a slot', async ({ page }) => {
    await openTasks(page);
    await page.getByRole('button', { name: 'Til opgaven' }).click();
    for (const [tile, slot] of [['hus', 1], ['båd', 2]]) {
        const target = await page.getByRole('button', { name: new RegExp(`^Felt ${slot}:`) }).boundingBox();
        await page.getByRole('button', { name: tile, exact: true }).hover();
        await page.mouse.down();
        await page.mouse.move(target.x + 20, target.y + 20, { steps: 5 });
        await page.mouse.up();
        await expect(page.getByRole('button', { name: `Felt ${slot}: ${tile}` })).toBeVisible();
    }

    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja.');
});

test('answers with a number or a figure, by choice @touch', async ({ page, context }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/'))
        .concat(hashed('modules/forms.ttl', forms), hashed('figures/test.svg', figure));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'forms', files } }));
    await context.route('**/content/modules/forms.ttl', route => route.fulfill({ body: forms }));
    await page.goto('/');
    await expect(page.getByRole('heading', { name: 'Hvem er du?' })).toBeVisible();
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: forms')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Hvor mange er der? Gange' }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();

    // A wrong number stays, so it can be put right. The pad and a real keyboard both work.
    const field = page.getByLabel('Dit svar');
    await expect(page.getByRole('img', { name: 'Testfigur' })).toBeVisible();

    // Every key of the pad is on the screen beside the figure, also on an iPad held sideways.
    const { width, height } = page.viewportSize();
    await page.setViewportSize({ width: 1080, height: 810 });
    for (const digit of '1234567890') {
        await expect(page.getByRole('button', { name: digit, exact: true })).toBeInViewport({ ratio: 1 });
    }
    await page.setViewportSize({ width, height });

    // A long number is shown in groups, all of it, and it stops at nine digits.
    await field.pressSequentially('1234567890');
    await expect(field).toHaveValue('123.456.789');
    expect(await field.evaluate(input => input.scrollWidth <= input.clientWidth)).toBe(true);
    for (let i = 0; i < 9; i++) {
        await field.press('Backspace');
    }
    await expect(field).toHaveValue('');
    await page.getByRole('button', { name: '1', exact: true }).click();
    await page.getByRole('button', { name: '3', exact: true }).click();
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink n1.');
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await expect(field).toHaveValue('13');
    await page.getByRole('button', { name: 'Slet' }).click();
    await field.press('2');
    await field.press('Enter');
    await expect(page.getByRole('status')).toContainText('Ja. Fordi n1.');
    await next(page);
    await expect(page.getByText('Byg et tårn med to klodser')).toBeVisible();

    // The choice is the child's, and it is remembered. Both forms count.
    await page.getByRole('button', { name: 'Figur' }).click();
    await expect(page.getByText('Fyld 12 felter.')).toBeVisible();
    await page.getByRole('button', { name: '2 rækker med 5' }).click();
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Vink g1.');
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    const from = await page.getByRole('button', { name: '1 række med 1' }).boundingBox();
    const to = await page.getByRole('button', { name: '4 rækker med 3' }).boundingBox();
    await page.mouse.move(from.x + 20, from.y + 20);
    await page.mouse.down();
    await page.mouse.move(to.x + 20, to.y + 20, { steps: 8 });
    await page.mouse.up();
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi g1.');
    await expect(page.getByRole('img', { name: '2 af 5 rigtige' })).toBeVisible();
    await page.goto('/');
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Hvor mange er der? Gange' }).click();
    await expect(page.getByRole('button', { name: 'Figur' })).toHaveAttribute('aria-pressed', 'true');
});

test('a mirror follows what the child does, and the child makes the image alone @touch', async ({ page, context }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/mirror.ttl', mirror));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'mirror', files } }));
    await context.route('**/content/modules/mirror.ttl', route => route.fulfill({ body: mirror }));
    await context.route('**/js/kaleidoscope*.js', async route => { // As on a slow machine: the buttons are there before the picture is.
        await new Promise(resolve => setTimeout(resolve, 1000));
        await route.continue();
    });
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: mirror')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Hvad gør et spejl? Spejling og symmetri' }).click();
    const figureCell = (row, column) => page.getByRole('button', { name: `Figur: række ${row}, felt ${column}` });
    const imageCell = (row, column) => page.getByRole('button', { name: `Spejlbillede: række ${row}, felt ${column}` });

    // In the explanation both sides follow each other. The home screen leads straight into it.
    await expect(imageCell(1, 3)).toHaveAttribute('aria-pressed', 'true');
    await figureCell(1, 2).click();
    await expect(imageCell(1, 2)).toHaveAttribute('aria-pressed', 'true');
    await imageCell(1, 3).click();
    await expect(figureCell(1, 1)).toHaveAttribute('aria-pressed', 'false');

    // Two mirrors: a smaller angle gives more pictures. What the child draws can be wiped out again.
    await onward(page, 'Næste');
    await expect(page.getByText('6 billeder', { exact: true })).toBeVisible();
    await page.getByRole('button', { name: 'Flere spejlbilleder' }).click();
    await expect(page.getByText('8 billeder', { exact: true })).toBeVisible();
    await expect(page.getByRole('button', { name: 'Stop' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'Visk ud' })).toBeDisabled();
    await page.locator('canvas').click();
    await page.getByRole('button', { name: 'Visk ud' }).click();
    await expect(page.getByRole('button', { name: 'Visk ud' })).toBeDisabled();

    // Paper hides its word from the mirror until the child turns it. Clear plastic shows it on both sides.
    await onward(page, 'Næste');
    await expect(page.getByRole('img', { name: 'I spejlet ses arkets tomme bagside' })).toBeVisible();
    await page.getByRole('button', { name: 'Vend arket' }).click();
    await expect(page.getByRole('img', { name: 'Ordet bil vender ind mod spejlet' })).toBeVisible();
    await page.getByRole('button', { name: 'Gennemsigtig plast' }).click();
    await page.getByRole('textbox', { name: 'Skriv et ord' }).fill('TUT');
    await expect(page.getByRole('img', { name: 'Ordet TUT står spejlvendt både på plasten og i spejlet' })).toBeVisible();

    // In a task the figure stays as it is. A copy is wrong, and it stays, so it can be put right.
    await onward(page, 'Prøv selv');
    await expect(figureCell(1, 1)).toHaveCount(0);
    for (const [row, column] of [[1, 1], [2, 1], [2, 2]]) {
        await imageCell(row, column).click();
    }
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink m1.');
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    for (const [row, column] of [[1, 1], [2, 1], [1, 3], [2, 3]]) {
        await imageCell(row, column).click();
    }
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi m1.');
    await next(page);

    // The tallest board fits on an iPad held sideways, with the button beside it.
    const { width, height } = page.viewportSize();
    await page.setViewportSize({ width: 1080, height: 810 });
    await expect(imageCell(4, 5)).toBeInViewport({ ratio: 1 });
    await expect(page.getByRole('button', { name: 'Svar', exact: true })).toBeInViewport({ ratio: 1 });
    await page.setViewportSize({ width, height });
    for (const [row, column] of [[1, 1], [1, 2], [1, 3], [1, 4], [1, 5], [2, 1], [3, 1], [4, 1]]) {
        await imageCell(row, column).click();
    }
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi m2.');
    await expect(page.getByRole('img', { name: '2 af 5 rigtige' })).toBeVisible();
});

test('the kaleidoscope opens from the page with all subjects and stops when the child leaves it @touch', async ({ page }) => {
    const errors = [];
    page.on('pageerror', e => errors.push(e.message));
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Alle fag' }).click();
    await page.getByRole('link', { name: 'Kalejdoskop' }).click();
    await expect(page.getByRole('heading', { name: 'Kalejdoskop' })).toBeVisible();
    await page.getByRole('button', { name: 'Stop' }).click();
    await expect(page.getByRole('button', { name: 'Drej' })).toBeInViewport({ ratio: 1 });
    const hidden = page.getByRole('button', { name: 'Se det ægte stykke' });
    await hidden.click();
    await expect(hidden).toHaveAttribute('aria-pressed', 'true');
    await page.getByRole('link', { name: 'Hjem' }).click();
    await expect(page.getByRole('link', { name: 'Alle fag' })).toBeVisible();
    expect(errors).toEqual([]);
});

test('the child turns up the size of the numbers, and it is remembered @touch', async ({ page, context }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/sizes.ttl', sizes));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'sizes', files } }));
    await context.route('**/content/modules/sizes.ttl', route => route.fulfill({ body: sizes }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: sizes')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    const open = async () => {
        await chooseProfile(page);
        await page.getByRole('link', { name: 'Hvor mange i alt? Plus' }).click();
    };
    const numbers = async () => (await page.getByText(/^(Hvad er|Læg) /).innerText()).match(/\d+/g).map(Number);
    const write = async number => {
        await page.getByLabel('Dit svar').pressSequentially(`${number}`);
        await answer(page);
    };
    const size = page.getByRole('group', { name: 'Talstørrelse' });

    await open();
    await page.getByRole('button', { name: 'Til opgaven' }).click();
    await expect(size).toContainText('Tal op til 10');
    await expect(size.getByRole('button', { name: 'Mindre tal' })).toBeDisabled();
    const [a, b] = await numbers();
    expect(a + b).toBeLessThanOrEqual(10);

    // The same calculation stays after a wrong answer.
    await write(99);
    await expect(page.getByRole('status').last()).toContainText(`Ikke endnu. Start med ${a}.`);
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    expect(await numbers()).toEqual([a, b]);

    await size.getByRole('button', { name: 'Større tal' }).click();
    await size.getByRole('button', { name: 'Større tal' }).click();
    await expect(size).toContainText('Tal op til 2000');
    await expect(size.getByRole('button', { name: 'Større tal' })).toBeDisabled();
    for (let solved = 1; solved <= 5; solved++) {
        const [c, d] = await numbers();
        expect(c + d).toBeGreaterThan(50);
        expect(c + d).toBeLessThanOrEqual(2000);
        await write(c + d);
        await expect(page.getByRole('status').last()).toContainText(`Ja. ${c} + ${d} = ${c + d}.`);
        await expect(page.getByRole('img', { name: `${solved} af 5 rigtige` })).toBeVisible();
        if (solved < 5) {
            await next(page);
        }
    }

    // It never runs out, and the size is there the next time.
    await onward(page, 'Se, hvad du har bygget');
    await page.getByRole('button', { name: 'En opgave til' }).click();
    await expect(page.getByLabel('Dit svar')).toBeVisible();
    await page.goto('/');
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Alle fag' }).click();
    await page.getByRole('link', { name: 'Matematik', exact: true }).click();
    await page.getByRole('link', { name: 'Hvor mange i alt? Plus' }).click();
    await expect(size).toContainText('Tal op til 2000');
});

test('Enter goes on without the mouse, and home leads on from what the child mastered', async ({ page, context }) => {
    const minus = `@prefix f: <https://example.org/fundament#> .
f:modul-minus a f:Module ; f:teaches f:minus ; f:question "Hvor mange er tilbage?"@da ;
  f:steps ( [ f:text "Træk fra."@da ] ) ; f:sizes ( 10 ) ; f:templates ( f:m1 ) .
f:m1 a f:CalculationTemplate ; f:exercises f:minus ; f:calculation "{a} + {b}" ;
  f:prompt "Hvad er {stykke}?"@da ; f:hint "Start med {a}."@da ; f:because "{stykke} = {svar}."@da .
`;
    // The mirror lies lower than minus, so only where the child left off can put minus first.
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/'))
        .concat(hashed('modules/sizes.ttl', sizes), hashed('modules/mirror.ttl', mirror), hashed('modules/minus.ttl', minus));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'onward', files } }));
    await context.route('**/content/modules/sizes.ttl', route => route.fulfill({ body: sizes }));
    await context.route('**/content/modules/mirror.ttl', route => route.fulfill({ body: mirror }));
    await context.route('**/content/modules/minus.ttl', route => route.fulfill({ body: minus }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: onward')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.evaluate(() => Blazor.navigateTo('modul/plus'));
    await page.getByRole('button', { name: 'Til opgaven' }).click();

    for (let right = 1; right <= 5; right++) {
        const [a, b] = (await page.getByText(/^(Hvad er|Læg) /).innerText()).match(/\d+/g).map(Number);
        await expect(page.getByLabel('Dit svar')).toBeFocused();
        await page.keyboard.type(`${a + b}`);
        await page.keyboard.press('Enter');
        await expect(page.getByRole('img', { name: `${right} af 5 rigtige` })).toBeVisible();
        await expect(page.getByRole('button', { name: right < 5 ? 'Næste opgave' : 'Se, hvad du har bygget' })).toBeFocused();
        await page.waitForTimeout(300); // Faster than this, the reply would be gone before it was seen.
        await page.keyboard.press('Enter');
    }

    const onward = page.getByRole('link', { name: 'Videre til Minus' });
    await expect(onward).toBeFocused();
    await page.getByRole('link', { name: 'Hjem', exact: true }).click();
    await expect(page.locator('.app-question a')).toHaveAttribute('href', 'modul/minus?begynd=true');
});

test('the child chooses an animal and a shape for their own door @touch', async ({ page }) => {
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Vælg dit dyr' }).click();
    await page.getByRole('button', { name: 'Løve' }).click();
    await page.getByRole('button', { name: 'Rød bue' }).click();
    await page.getByRole('link', { name: 'Færdig' }).click();
    await page.reload();

    // It is kept on the device, and it is how the child finds alone without reading.
    const door = page.getByRole('button', { name: 'Profil 1' });
    await expect(door).toHaveClass(/f-who--language/);
    await expect(door.locator('use')).toHaveAttribute('href', '#tree-lion');
});

test('a press that rests on a button asks for its name and does not press it', async ({ page }) => {
    await openTasks(page);
    const explain = page.getByRole('button', { name: 'Se hvordan' });
    const box = await explain.boundingBox();
    await page.mouse.move(box.x + box.width / 2, box.y + box.height / 2);
    await page.mouse.down();
    await page.waitForTimeout(800);
    await page.mouse.up();
    await expect(explain).toBeVisible();
    await expect(page.getByRole('button', { name: 'Næste', exact: true })).toBeHidden();

    await explain.click();
    await expect(page.getByRole('button', { name: 'Næste', exact: true })).toBeVisible();
});

test('gears stand still until the prediction is right @touch', async ({ page, context }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/forms.ttl', forms));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'gears', files } }));
    await context.route('**/content/modules/forms.ttl', route => route.fulfill({ body: forms }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: gears')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Find et mål' }).click();
    await page.getByRole('button', { name: 'Hvem drejer hvem?' }).click();
    await page.getByRole('link', { name: /^Tandhjul/ }).click();
    await page.getByRole('link', { name: 'Gå i gang' }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();

    const gear = n => page.getByRole('button', { name: new RegExp(`^Hjul ${n},`) });
    for (const n of [2, 3, 4, 5]) {
        await gear(n).click();
    }
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink h1.');
    await expect(page.locator('.turn[style*=rotate]')).toHaveCount(0);
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await gear(2).click();
    await gear(4).press('Enter');
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi h1.');
    await expect(page.locator('.turn[style*=rotate]')).toHaveCount(5);
});

test('words are read and put at their pictures, from the ground under all subjects @touch', async ({ page, context, isMobile }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/'))
        .concat(hashed('modules/match.ttl', match), hashed('figures/test.svg', figure));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'match', files } }));
    await context.route('**/content/modules/match.ttl', route => route.fulfill({ body: match }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: match')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Alle fag' }).click();
    await page.getByRole('link', { name: 'Testgrund' }).click();
    await page.getByRole('link', { name: /Testlæsning$/ }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();
    await expect(page.getByRole('img', { name: 'Testfigur' })).toHaveCount(4);
    if (isMobile) {
        await expectAllOnScreen(page);
    }

    await place(page, 'mus', 1);
    await place(page, 'sol', 2);
    await place(page, 'is', 3);
    await expect(page.getByRole('button', { name: 'Svar' })).toHaveAttribute('aria-disabled', 'true');
    await place(page, 'ko', 4);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink m1.');
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await expect(page.getByRole('button', { name: 'Felt 1: mus' })).toBeVisible();
    await empty(page, 4);

    if (isMobile) {
        await place(page, 'sol', 1);
    } else {
        const from = await page.getByRole('button', { name: 'sol', exact: true }).boundingBox();
        const to = await page.getByRole('button', { name: 'Felt 1: tomt' }).boundingBox();
        await page.mouse.move(from.x + 20, from.y + 20);
        await page.mouse.down();
        await page.mouse.move(to.x + 20, to.y + 20, { steps: 5 });
        await page.mouse.up();
        await expect(page.getByRole('button', { name: 'Felt 1: sol' })).toBeVisible();
    }
    await place(page, 'mus', 2);
    await place(page, 'is', 3);
    await place(page, 'ko', 4);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi m1.');
    if (isMobile) {
        await expectAllOnScreen(page);
    }
});

test('a word goes into the gap of each sentence @touch', async ({ page, context, isMobile }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/'))
        .concat(hashed('modules/fill.ttl', fill), hashed('figures/test.svg', figure));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'fill', files } }));
    await context.route('**/content/modules/fill.ttl', route => route.fulfill({ body: fill }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: fill')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await openConcept(page, 'Sprog', /^Testsætning/);
    await page.getByRole('link', { name: 'Gå i gang' }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();
    await expect(page.locator('.app-slot').first()).toHaveText(/Det\s+en ko\./);
    if (isMobile) {
        await expectAllOnScreen(page);
    }

    await place(page, 'og', 1);
    await place(page, 'er', 2);
    await expect(page.getByRole('button', { name: 'Svar' })).toHaveAttribute('aria-disabled', 'true');
    await place(page, 'jeg', 3);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink s1.');
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await expect(page.getByRole('button', { name: 'Felt 2: er' })).toBeVisible();
    await empty(page, 3);

    await place(page, 'er', 1);
    await place(page, 'og', 2);
    await place(page, 'jeg', 3);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi s1.');
});

test('the child points at the lines that show the answer @touch', async ({ page, context, isMobile }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/evidence.ttl', evidence), hashed('figures/test.svg', figure));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'evidence', files } }));
    await context.route('**/content/modules/evidence.ttl', route => route.fulfill({ body: evidence }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: evidence')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await openConcept(page, 'Sprog', /^Testbelæg/);
    await page.getByRole('link', { name: 'Gå i gang' }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();
    const line = name => page.getByRole('button', { name });
    const send = page.getByRole('button', { name: 'Svar' });
    if (isMobile) {
        await expectAllOnScreen(page);
    }

    // One line to find: pointing at another moves the mark, and pointing again takes it away.
    await line(/^Hunden/).click();
    await line(/^Klokken/).click();
    await expect(line(/^Hunden/)).toHaveAttribute('aria-pressed', 'false');
    await line(/^Klokken/).click();
    await expect(send).toHaveAttribute('aria-disabled', 'true');
    await line(/^Klokken/).click();
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink e1.');
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await expect(line(/^Klokken/)).toHaveAttribute('aria-pressed', 'true');
    await line(/^Han tog to boller/).click();
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi e1.');
    await next(page);

    // Two lines to find, in any order.
    await line(/^Den slikkede/).click();
    await expect(send).toHaveAttribute('aria-disabled', 'true');
    await expect(page.getByText('1 af 2 linjer')).toBeVisible();
    await line(/^Klokken/).click();
    await line(/^Han rystede/).click();
    await expect(line(/^Klokken/)).toHaveAttribute('aria-pressed', 'false');
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi e2.');
});

test('words are marked and full stops are put in a text by tapping @touch', async ({ page, context, isMobile }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/sentence.ttl', sentence));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'sentence', files } }));
    await context.route('**/content/modules/sentence.ttl', route => route.fulfill({ body: sentence }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: sentence')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await openConcept(page, 'Sprog', /^Testtegn/);
    await page.getByRole('link', { name: 'Gå i gang' }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();
    const word = name => page.getByRole('button', { name, exact: true });
    await expect(word('hund')).toBeVisible();
    if (isMobile) {
        await expectAllOnScreen(page);
    }

    await expect(page.getByRole('button', { name: 'Svar' })).toHaveAttribute('aria-disabled', 'true');
    await word('hund').click();
    await word('løber').click();
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink w1.');
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await expect(word('hund')).toHaveAttribute('aria-pressed', 'true');
    await word('løber').click();
    await word('kat,').click();
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi w1.');
    await next(page);

    await expect(word('Punktum efter bilen')).toHaveText('bilen');
    await word('Punktum efter regner').click();
    await expect(word('Punktum efter bilen')).toHaveText('Bilen');
    await word('Punktum efter våd').click();
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi w2.');
});

test('cards are sorted into boxes by tapping and dragging @touch', async ({ page, isMobile }) => {
    await page.goto('/');
    await chooseProfile(page);
    await openConcept(page, 'Matematik', /^Tælle,/);
    await page.getByRole('link', { name: 'Gå i gang' }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();
    const card = name => page.getByRole('button', { name, exact: true });
    const box = name => page.getByRole('group', { name });

    for (const [name, group] of [['and', 'Fugle'], ['ugle', 'Fugle'], ['ko', 'Fugle']]) {
        await card(name).click();
        await page.getByRole('button', { name: `Læg i ${group}` }).click();
        await expect(box(group).getByRole('button', { name, exact: true })).toBeVisible();
    }

    // Not ready until every card lies somewhere, and a card can be moved from one box to another.
    await expect(page.getByRole('button', { name: 'Svar' })).toHaveAttribute('aria-disabled', 'true');
    await card('hund').click();
    await page.getByRole('button', { name: 'Læg i Pattedyr' }).click();
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink s1.');
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await expect(box('Fugle').getByRole('button', { name: 'ko', exact: true })).toBeVisible();

    for (const [name, group] of [['and', 'Pattedyr'], ['ugle', 'Fugle'], ['ko', 'Pattedyr'], ['hund', 'Pattedyr'], ['and', 'Fugle']]) {
        if (isMobile) {
            await card(name).click();
            await box(group).click({ position: { x: 12, y: 12 } });
        } else {
            const target = await box(group).boundingBox();
            await card(name).hover();
            await page.mouse.down();
            await page.mouse.move(target.x + 30, target.y + 30, { steps: 5 });
            await page.mouse.up();
        }

        await expect(box(group).getByRole('button', { name, exact: true })).toBeVisible();
    }

    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi s1.');
});

test('answers survive a reload, export and import', async ({ page, browser }) => {
    await openTasks(page);
    await page.getByRole('button', { name: 'Til opgaven' }).click();
    await place(page, 'hus', 1);
    await place(page, 'båd', 2);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja.');

    await page.goto('/foraeldre');
    await expect(page.getByRole('img', { name: '1 af 5 rigtige' })).toBeVisible();
    await page.getByLabel('Navn på denne enhed').fill('Testnavn');
    await page.getByLabel('Navn på denne enhed').blur();
    await expect(page.getByRole('button', { name: 'Testnavn' })).toBeVisible();
    await page.getByRole('link', { name: 'Backup' }).click();
    const download = page.waitForEvent('download');
    await page.getByRole('button', { name: 'Gem fil' }).click();
    const file = await (await download).path();
    const exported = await readFile(file, 'utf8');
    expect(exported).toContain('hus+båd');
    expect(exported).toContain('Testnavn');

    // Another device: its own storage, empty until the file is imported. Twice does no harm.
    const other = await (await browser.newContext()).newPage();
    await other.goto('http://localhost:5080/foraeldre/backup');
    for (const message of ['Testnavn er kommet med, og 1 nye hændelser er lagt til.', 'Alt i filen var her allerede.']) {
        await other.getByLabel('Vælg fil').setInputFiles({ name: 'f.ttl', mimeType: 'text/turtle', buffer: Buffer.from(exported) });
        await expect(other.getByRole('status')).toHaveText(message);
    }
    await other.getByLabel('Vælg fil').setInputFiles({ name: 'x.ttl', mimeType: 'text/turtle', buffer: Buffer.from('not turtle') });
    await expect(other.getByRole('status')).toContainText('Intet er ændret.');
    await other.getByRole('link', { name: 'Overblik' }).click();
    await expect(other.getByRole('img', { name: '1 af 5 rigtige' })).toBeVisible();
});

test('a child alone on the device is on the home screen at once, and one tap from the explanation @touch', async ({ page }) => {
    await page.goto('/foraeldre/startniveau');
    const rung = page.getByRole('region', { name: 'Matematik' }).getByRole('button', { name: /^Regnearter/ });
    await rung.click();
    await expect(rung).toHaveAttribute('aria-pressed', 'true'); // Only then is it in the log, and the page can be left.

    await page.goto('/');
    await page.getByRole('link', { name: /Næste sten|Et spørgsmål/ }).click();
    await expect(page.getByRole('button', { name: 'Næste' }).or(page.getByRole('button', { name: 'Prøv selv' }))).toBeVisible();
    await page.getByRole('button', { name: 'Tilbage' }).click();
    await expect(page.getByRole('button', { name: 'Se hvordan' })).toBeVisible(); // The question is still there.

    // The front page is not skipped for the one who asks for it.
    await page.getByRole('link', { name: 'Hjem' }).click();
    await page.getByRole('link', { name: 'Skift' }).click();
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Hvem er du?');
    await expect(page.getByRole('link', { name: 'Forældre' })).toBeVisible();
});

test('someone new learns why, and begins at their own level without parents @touch', async ({ page }) => {
    await page.getByRole('link', { name: 'Ny her? Begynd det rigtige sted' }).click();
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Hvorfor Fundament?');
    expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
    await page.getByRole('link', { name: 'Startniveau' }).click();
    await page.getByRole('region', { name: 'Matematik' }).getByRole('button', { name: /^Regnearter/ }).click();
    await page.getByRole('link', { name: 'Luk' }).click();
    await expect(page.getByRole('link', { name: 'Hvorfor Fundament?' })).toBeVisible();
    await expect(page.getByRole('link', { name: 'Ny her?' })).toHaveCount(0);
});

test('start level and goal shape the map @touch', async ({ page }) => {
    await page.getByRole('link', { name: 'Forældre' }).click();
    await page.getByRole('button', { name: 'Tilføj profil' }).click();
    await page.getByRole('link', { name: 'Startniveau' }).click();
    await expect(page.getByRole('button', { name: 'Profil 2' })).toHaveAttribute('aria-pressed', 'true');
    await page.getByText('Fag uden opgaver endnu').click();
    const ladder = page.getByRole('region', { name: 'Matematik' });
    await expect(ladder.getByRole('button', { name: /^Tal og former/ })).toHaveAttribute('aria-pressed', 'true');
    await ladder.getByRole('button', { name: /^Talområder og forhold/ }).click();
    await expect(ladder.getByRole('button', { pressed: true })).toHaveText(/^Talområder og forhold/);

    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page, 'Profil 2');
    await page.getByRole('link', { name: 'Find et mål' }).click();
    await page.getByRole('link', { name: 'Find selv et mål på kortet' }).click();
    await page.getByRole('link', { name: 'Fysik', exact: true }).click();
    await page.getByRole('button', { name: /^Sammenhænge, Kræfter og maskiner/ }).click();
    await page.getByRole('link', { name: /^Udveksling/ }).click();
    await page.getByRole('button', { name: 'Vælg som mål' }).click();
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Vejen til Udveksling');
    await expect(page.getByRole('link', { name: 'Dele, kendt' })).toBeVisible();
    await expect(page.getByRole('link', { name: 'Udveksling, på tegnebrættet, dit mål' })).toBeVisible();
    await page.getByRole('link', { name: 'Hjem' }).click();
    await expect(page.getByRole('link', { name: 'Næste sten på vejen: Sammensatte ord' })).toBeVisible();
});

const profiles = page => page.locator('.f-who');

test('there is one profile until the parents add another @touch', async ({ page }) => {
    await expect(profiles(page)).toHaveText(['Profil 1']);
    await page.getByRole('link', { name: 'Forældre' }).click();
    await page.getByRole('button', { name: 'Tilføj profil' }).click();
    await expect(page.getByRole('status')).toContainText('Profil 2 er tilføjet.');
    await page.getByLabel('Navn på denne enhed').fill('Testnavn');
    await page.getByLabel('Navn på denne enhed').blur();
    await page.getByRole('button', { name: 'Tilføj profil' }).click();
    await page.getByRole('link', { name: 'Luk' }).click();
    await expect(profiles(page)).toHaveText(['Profil 1', 'Testnavn', 'Profil 3']);
    await page.reload();
    await expect(profiles(page)).toHaveText(['Profil 1', 'Testnavn', 'Profil 3']);
});

// The app until 2026-12-23: a profile was only a number, and so was everything kept about it.
const numbered = (number, id, device) => `@prefix f: <https://example.org/fundament#> .
    <urn:uuid:00000000-0000-0000-0000-00000000000${id}> a f:GoalChosen ; f:profile f:profil-${number} ; f:device "${device}" ;
        f:at "2026-12-22T12:00:00Z"^^<http://www.w3.org/2001/XMLSchema#dateTime> ; f:concept f:gange .`;

const importFile = async (page, body) => {
    await page.goto('/foraeldre/backup');
    await page.getByLabel('Vælg fil').setInputFiles({ name: 'f.ttl', mimeType: 'text/turtle', buffer: Buffer.from(body) });
    await expect(page.getByRole('status')).toBeVisible();
};

for (const list of [null, 'profil-1;profil-3']) {
    test(`a device with numbered profiles keeps those in use, ${list ? 'listed' : 'unlisted'}`, async ({ page }) => {
        await expect(profiles(page)).toHaveText(['Profil 1']);
        await page.evaluate(list => {
            localStorage.removeItem('fundament.profiles');
            if (list) {
                localStorage.setItem('fundament.profiles', list);
            }
            localStorage.setItem('fundament.name.profil-1', 'Testnavn');
            localStorage.setItem('fundament.name.profil-3', 'Prøvenavn');
            localStorage.setItem('fundament.mark.profil-3', 'owl;math');
            localStorage.setItem('fundament.age.profil-3', '8');
        }, list);
        for (let i = 0; i < 2; i++) {
            await page.reload();
            await expect(profiles(page)).toHaveText(['Testnavn', 'Prøvenavn']);
            await expect(profiles(page).nth(1).locator('use')).toHaveAttribute('href', '#tree-owl');
        }
        await page.getByRole('link', { name: 'Forældre' }).click();
        await page.getByRole('button', { name: 'Prøvenavn' }).click();
        await expect(page.getByLabel('Alder på denne enhed')).toHaveValue('8');
        expect(await page.evaluate(() => localStorage.getItem('fundament.profiles'))).not.toMatch(/profil-\d(;|$)/);
    });
}

test('a backup brings its profile in beside the others', async ({ page }) => {
    // The child here has a name, so the profile is in use. Both children were number 1 on their own device.
    await page.getByRole('link', { name: 'Forældre' }).click();
    await page.getByLabel('Navn på denne enhed').fill('Testnavn');
    await page.getByLabel('Navn på denne enhed').blur();
    await expect(page.getByRole('button', { name: 'Testnavn' })).toBeVisible();
    await importFile(page, numbered(1, 1, 'ipad-b'));
    await expect(page.getByRole('status')).toHaveText('Profil 2 er kommet med, og 1 nye hændelser er lagt til.');
    await importFile(page, numbered(1, 1, 'ipad-b'));
    await expect(page.getByRole('status')).toHaveText('Alt i filen var her allerede.');
    await page.getByRole('link', { name: 'Luk' }).click();
    await expect(profiles(page)).toHaveText(['Testnavn', 'Profil 2']);
});

test('a new device takes over the profile of a backup, with its animal', async ({ page, browser }) => {
    await importFile(page, numbered(1, 1, 'ipad-b'));
    await page.getByRole('link', { name: 'Luk' }).click();
    await expect(profiles(page)).toHaveText(['Profil 1']);
    await page.evaluate(() => localStorage.setItem(`fundament.mark.${localStorage.getItem('fundament.profiles')}`, 'owl;physics'));
    await page.reload(); // The app of 2026-12-23 kept the child's animal as a setting. It becomes an event at the start.
    await expect(profiles(page)).toHaveClass(/f-who--physics/);
    await page.goto('/foraeldre');
    await page.getByLabel('Navn på denne enhed').fill('Testnavn');
    await page.getByLabel('Alder på denne enhed').fill('8');
    await page.getByLabel('Alder på denne enhed').blur();
    await expect(page.getByText('Emner med en højere aldersgrænse er skjult.')).toBeVisible();
    await page.getByRole('link', { name: 'Backup' }).click();
    const [download] = await Promise.all([page.waitForEvent('download'), page.getByRole('button', { name: 'Gem fil' }).click()]);
    const exported = await readFile(await download.path(), 'utf8');

    const other = await (await browser.newContext()).newPage();
    await other.goto('http://localhost:5080/foraeldre/backup');
    await other.getByLabel('Vælg fil').setInputFiles({ name: 'f.ttl', mimeType: 'text/turtle', buffer: Buffer.from(exported) });
    await expect(other.getByRole('status')).toHaveText('Testnavn er kommet med, og 2 nye hændelser er lagt til.');
    await other.getByRole('link', { name: 'Overblik' }).click();
    await expect(other.getByLabel('Alder på denne enhed')).toHaveValue('8');
    await other.getByRole('link', { name: 'Luk' }).click();
    await expect(profiles(other)).toHaveText(['Testnavn']);
    await expect(profiles(other)).toHaveClass(/f-who--physics/);
});

test('concepts chosen one by one before the ladders are kept', async ({ page }) => {
    const old = `@prefix f: <https://example.org/fundament#> .
        <urn:uuid:00000000-0000-0000-0000-000000000001> a f:StartLevelSet ; f:profile f:profil-1 ; f:device "pi" ;
            f:at "2026-12-22T12:00:00Z"^^<http://www.w3.org/2001/XMLSchema#dateTime> ; f:concept f:gange .`;
    await page.goto('/foraeldre/backup');
    await page.getByLabel('Vælg fil').setInputFiles({ name: 'f.ttl', mimeType: 'text/turtle', buffer: Buffer.from(old) });
    await expect(page.getByRole('status')).toBeVisible();

    await page.getByRole('link', { name: 'Startniveau' }).click();
    const ladder = page.getByRole('region', { name: 'Matematik' });
    await expect(ladder).toContainText('Valgt tidligere og stadig kendt: Gange.');
    await expect(ladder.getByRole('button', { pressed: true })).toHaveCount(0);
    await ladder.getByRole('button', { name: /^Regnearter/ }).click();
    await expect(ladder.getByRole('button', { pressed: true })).toHaveText(/^Regnearter/);
    await expect(ladder).toContainText('Valgt tidligere og stadig kendt: Gange.');
});

test('a question can be the goal, and the parents see where the child is stuck', async ({ page }) => {
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Find et mål' }).click();
    await page.getByRole('button', { name: 'Et spørgsmål?' }).click();
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Vejen til Sammensatte ord');
    await page.getByRole('link', { name: 'Hjem' }).click();
    await page.getByRole('link', { name: /^Et spørgsmål\?/ }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();
    for (let i = 0; i < 5; i++) {
        await place(page, 'båd', 1);
        await place(page, 'hus', 2);
        await answer(page);
        await page.getByRole('button', { name: 'Prøv igen' }).click();
        await empty(page, 2);
    }

    await page.goto('/foraeldre');
    await expect(page.locator('section').filter({ hasText: 'Sidder måske fast' }))
        .toContainText('5 forkerte i træk på Sammensatte ord. De sidste to: »Byg t1.« blev til »båd+hus«');
});

test('what the child wants to be frames the modules on the way @touch', async ({ page, context }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/'))
        .concat(hashed('curriculum/age.ttl', heavy), hashed('modules/test.ttl', module), hashed('figures/test.svg', figure), hashed('dreams/dream.ttl', dream));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'dream', files } }));
    await context.route('**/content/dreams/dream.ttl', route => route.fulfill({ body: dream }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: dream')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Find et mål' }).click();
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Hvad vil du være?');
    await page.getByRole('link', { name: /^Racerkører/ }).click();
    await expect(page.getByRole('heading', { name: 'Bilen' })).toBeVisible();
    // Without an age, what has a limit is not there, not even as something hidden.
    await expect(page.getByText('Kun for store.')).toHaveCount(0);
    await page.getByRole('button', { name: 'Det vil jeg være' }).click();

    // The home screen leads towards the dream, and the module says what it is for: here through what stands on it.
    await expect(page.getByRole('link', { name: 'Vejen til Racerkører' })).toBeVisible();
    await page.getByRole('link', { name: 'Hvem hører sammen? Næste sten på vejen: Tælle' }).click();
    const frame = page.getByRole('complementary', { name: 'Racerkører' });
    await expect(frame).toContainText('Racerkører: Udveksling står på Tælle');
    await expect(frame).toContainText('Han vælger gear.');
    await expectAllOnScreen(page);
    await frame.getByRole('link', { name: 'Dit mål: Racerkører' }).click();
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Racerkører');

    // It is in the log, so it is still there after a reload, and the parents see it.
    await page.goto('/foraeldre');
    await expect(page.getByRole('heading', { name: 'På vej mod Racerkører' })).toBeVisible();
});

test('a second window is told that the app is already open', async ({ page, context }) => {
    await expect(page.getByRole('heading', { name: 'Hvem er du?' })).toBeVisible();
    const second = await context.newPage();
    await second.goto('/');
    await expect(second.getByRole('alert')).toContainText('Fundament er allerede åbent');
    await page.close();
    await second.getByRole('button', { name: 'Prøv igen' }).click();
    await expect(second.getByRole('heading', { name: 'Hvem er du?' })).toBeVisible();
});

test('a heavy concept is gone until the parents set an age', async ({ page }) => {
    const heavy = page.getByRole('link', { name: /tungt|tunge/i });
    const openReading = async () => {
        await chooseProfile(page);
        await openConcept(page, 'Sprog', /^Sammensatte ord/);
        await page.getByRole('link', { name: /^Læse ord/ }).click();
        await expect(page.getByRole('heading', { level: 1 })).toHaveText('Læse ord');
        await page.getByRole('button', { name: /på tegnebrættet$/ }).click();
    };

    await openReading();
    await expect(page.getByRole('link', { name: /^Sammensatte ord/ })).toBeVisible();
    await expect(heavy).toHaveCount(0);

    await page.goto('/foraeldre');
    const field = page.getByLabel('Alder på denne enhed');
    await field.fill('13');
    await field.blur();
    await page.getByRole('link', { name: 'Luk' }).click();
    await openReading();
    await expect(heavy).toHaveCount(1);
});

test('the animals: from a picture, down to the branch, and out to a species @touch', async ({ page }) => {
    const here = page.getByRole('region', { name: 'Her er du' });
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Alle fag' }).click();
    await page.getByRole('link', { name: 'Dyrenes stamtræ' }).click();
    await page.getByRole('link', { name: 'Løve' }).click();
    await expect(here).toContainText('Panthera leo');
    await expect(page.getByRole('link', { name: 'Tiger' })).toBeVisible();

    await page.getByRole('contentinfo').getByRole('link', { name: 'Pattedyr' }).click();
    await expect(here).toContainText('3 arter');
    await page.getByRole('link', { name: 'Muridae' }).click();
    await page.getByRole('link', { name: 'Mus' }).click();
    await page.getByRole('link', { name: 'Mus musculus' }).click();
    await expect(here).toContainText('Mus musculus');

    await page.getByRole('link', { name: 'Alle dyr' }).click();
    await page.getByLabel('Find et dyr').fill('tig');
    await page.getByRole('link', { name: 'Tiger' }).click();
    await expect(here).toContainText('Panthera tigris');
    await page.goBack();
    await page.getByRole('link', { name: 'Hele træet' }).click();
    await expect(here).toContainText('Forskerne er uenige.');
});

test('the periodic table: turn up the heat and see what melts and boils @touch', async ({ page, context }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('elements/elements.table', elements));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'elements', files } }));
    await context.route('**/content/elements/elements.table', route => route.fulfill({ body: elements }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: elements')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Alle fag' }).click();
    await page.getByRole('link', { name: 'Det periodiske system' }).click();
    const chosen = page.getByRole('region', { name: 'Det valgte stof' });
    await expect(chosen).toContainText('Vand');
    await expect(chosen.getByRole('status')).toHaveText('Flydende');

    // Both arrows stop where something changes, and show what it was.
    await page.getByRole('button', { name: 'Koldere, til det næste stof skifter' }).click();
    await expect(chosen.getByRole('status')).toHaveText('Fast');
    await page.getByRole('button', { name: 'Koldere, til det næste stof skifter' }).click();
    await expect(chosen).toContainText('Kviksølv');
    await expect(page.getByRole('button', { name: 'Kviksølv: fast' })).toBeVisible();
    await page.getByRole('button', { name: '100° Vand koger' }).click();
    await expect(page.getByRole('button', { name: 'Vand: gas' })).toBeVisible();

    await page.getByRole('button', { name: 'Jern: fast' }).click();
    await page.getByRole('button', { name: 'Smelter 1538°' }).click();
    await expect(chosen.getByRole('status')).toHaveText('Flydende');
    await page.getByLabel('Temperatur').press('End');
    await expect(page.getByRole('button', { name: 'Jern: gas' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'Koger 2861°' })).toBeInViewport({ ratio: 1 });
});

test('a concept about animals leads into the tree', async ({ page }) => {
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Alle fag' }).click();
    await page.getByRole('link', { name: 'Biologi', exact: true }).click();
    await page.getByRole('button', { name: /^Se og sortere, Natur og økosystemer/ }).click();
    await page.getByRole('link', { name: /^Dyregrupper/ }).click();
    await page.getByRole('link', { name: 'Dyrenes stamtræ' }).click();
    await expect(page.getByRole('heading', { name: 'Pattedyr' })).toBeVisible();
});

test('what is ready comes first, and home is always one step away @touch', async ({ page }) => {
    await chooseProfile(page);
    const home = page.getByRole('link', { name: 'Hjem', exact: true });

    // One question to go on with and three doors, all on the screen at once.
    const doors = page.getByRole('navigation', { name: 'Find selv' }).getByRole('link');
    await expect(doors).toHaveText(['Alle fag', 'Mit træ', 'Find et mål']);
    for (const each of [page.locator('.app-question'), ...await doors.all()]) {
        await expect(each).toBeInViewport({ ratio: 1 });
    }

    await doors.getByText('Alle fag').click();
    await page.getByRole('link', { name: 'Dansk' }).click();
    await expect(page.getByRole('heading', { name: 'Næste skridt' })).toBeVisible();
    await page.getByRole('link', { name: 'Sammensatte ord' }).click();
    await expect(page.getByRole('button', { name: 'Se hvordan' })).toBeVisible();
    await page.getByRole('link', { name: 'Se på kortet' }).click();
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Sammensatte ord');
    await home.click();

    // The die never lands on a concept without a module.
    await page.getByRole('link', { name: 'Alle fag' }).click();
    await page.getByRole('button', { name: 'Vis mig noget nyt' }).click();
    await expect(page.getByRole('button', { name: 'Til opgaven' })).toBeVisible();
    await home.click();

    for (const path of ['maal', 'fag', 'fag/Sprog', 'fag/Sprog/kort', 'koncept/plus', 'modul/taelle', 'dyr', 'stamtrae', 'mit-trae']) {
        await page.evaluate(to => Blazor.navigateTo(to), path);
        await expect(page).toHaveURL(new RegExp(`/${path}$`));
        await expect(home).toBeInViewport({ ratio: 1 });
    }
});

test('a language stands in one line, stage by stage', async ({ page, context }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/') || f.path.startsWith('modules/ty-'));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'language', files } }));
    await chooseProfile(page);

    await page.evaluate(() => Blazor.navigateTo('fag/Tysk?alle=true'));
    const shelves = page.locator('.app-shelves h2');
    await expect(shelves.nth(1)).toBeVisible();
    await expect(shelves.filter({ hasText: 'Bagefter' })).toHaveCount(0);
});

test('a subject shows a few next steps on one screen, and every question behind them @touch', async ({ page, context }) => {
    // A few modules are enough. All of them take a minute to read in a debug build on a busy machine.
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')
        || /^modules\/(alfabet|lyd-og-bogstav|lyde-i-ord|laese-ord|stave-lydret|smaa-ord)\.ttl$/.test(f.path));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'steps', files } }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: steps')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);

    await page.evaluate(() => Blazor.navigateTo('fag/Sprog'));
    const steps = page.locator('.app-step');
    await expect(steps.locator('b')).toHaveText(['Alfabetet', 'Lyd og bogstav', 'Lydene i et ord', 'Læse ord', 'Stave efter lyden']);
    const all = page.getByRole('link', { name: 'Vis alle' });
    for (const each of [...await steps.all(), all]) {
        await expect(each).toBeInViewport({ ratio: 1 });
    }

    await all.click();
    await expect(page.locator('.app-module').first()).toBeVisible();
    await page.getByRole('link', { name: 'Tilbage' }).click();
    await steps.nth(1).click();
    await expect(page).toHaveURL(/\/modul\/lyd-og-bogstav$/);
});

test('puts a number on a line and tiles in order @touch', async ({ page, context }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/line.ttl', line), hashed('figures/test.svg', figure));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'line', files } }));
    await context.route('**/content/modules/line.ttl', route => route.fulfill({ body: line }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: line')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Hvor bor tallene? Tallinjen' }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();

    // A wrong place stays, so it can be put right with the arrows. The ends say their number, the rest do not.
    await expect(page.getByRole('button', { name: 'Stregen ved 100' })).toBeVisible();
    const tick = number => page.getByRole('button', { name: `Streg ${number}`, exact: true });
    await tick(14).click();
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink l1.');
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await expect(tick(14)).toHaveAttribute('aria-pressed', 'true');
    await page.getByRole('button', { name: 'En streg til højre' }).click();
    await expect(tick(15)).toHaveAttribute('aria-pressed', 'true');
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi l1.');
    await next(page);

    for (const [slot, tile] of ['8', '19', '80', '91'].entries()) {
        await place(page, tile, slot + 1);
    }
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi o1.');
    await next(page);

    // A long text is never cut off in its slot.
    for (const [slot, tile] of ['ti', 'ti gange ti', 'ti gange ti gange ti', 'ti gange ti gange ti gange ti'].entries()) {
        await place(page, tile, slot + 1);
    }
    for (const slot of await page.locator('.f-slot').all()) {
        expect(await slot.evaluate(e => e.scrollHeight <= e.clientHeight + 1 && e.scrollWidth <= e.clientWidth)).toBe(true);
    }
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi o2.');
    await next(page);

    // Where the step is a fraction, so are the ticks.
    await expect(page.getByRole('button', { name: 'Stregen ved 1/2' })).toBeVisible();
    await tick(7).click();
    await expect(tick(7)).toHaveText('3/4');
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi l2.');
    await next(page);

    // With a figure and long tiles, the question, the answer and the button still stand on the screen together.
    await expect(page.locator('.app-figure svg')).toBeVisible();
    expect(await page.evaluate(() => document.documentElement.scrollHeight <= innerHeight)).toBe(true);
    for (const [slot, tile] of ['det korte', 'det, der sker som det næste', 'så kommer det her bagefter', 'til sidst kommer det her'].entries()) {
        await place(page, tile, slot + 1);
    }
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi o3.');
});

test('puts points in a coordinate system @touch', async ({ page, context }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/plane.ttl', plane));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'plane', files } }));
    await context.route('**/content/modules/plane.ttl', route => route.fulfill({ body: plane }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: plane')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Hvor er punktet? Tallinjen' }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();

    // Two points. All of the board and the answer button are on the screen, and a wrong point can be put right.
    const crossing = (column, row) => page.getByRole('button', { name: `Kryds: linje ${column} fra venstre, linje ${row} nedefra`, exact: true });
    await expect(crossing(6, 5)).toBeDisabled();
    await crossing(9, 3).click();
    await expect(page.getByRole('button', { name: 'Svar', exact: true })).toHaveAttribute('aria-disabled', 'true');
    await crossing(4, 9).click();
    await expect(page.getByRole('button', { name: 'Svar', exact: true })).toBeInViewport({ ratio: 1 });
    expect(await page.evaluate(() => document.scrollingElement.scrollHeight - innerHeight)).toBeLessThanOrEqual(1);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink p1.');
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await expect(page.locator('.app-board [aria-pressed=true]')).toHaveCount(2);
    await crossing(4, 9).click();
    await crossing(5, 9).click();
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi p1.');
});

test('writes a number with a comma, and a fraction @touch', async ({ page, context }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/written.ttl', written));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'written', files } }));
    await context.route('**/content/modules/written.ttl', route => route.fulfill({ body: written }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: written')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Hvad er der mellem tallene? Tælle' }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();

    const field = page.getByLabel('Dit svar');
    const press = async names => {
        for (const name of names) {
            await page.getByRole('button', { name, exact: true }).click();
        }
    };

    // The beginning of a number is not an answer yet.
    await press(['0', 'Komma']);
    await expect(field).toHaveValue('0,');
    await expect(page.getByRole('button', { name: 'Svar', exact: true })).toHaveAttribute('aria-disabled', 'true');
    await press(['7']);
    await expect(page.getByRole('button', { name: 'Komma' })).toBeDisabled();
    const boxes = await Promise.all(['Slet', 'Brøkstreg'].map(name => page.getByRole('button', { name }).boundingBox()));
    expect(boxes[0].y).toBe(boxes[1].y);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi n1.');
    await next(page);

    // The value is right, but the task asks for the shortest way to write it.
    await press(['6', 'Brøkstreg', '8']);
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ikke endnu. Vink n2.');
    await page.getByRole('button', { name: 'Prøv igen' }).click();
    await press(['Slet', 'Slet', 'Slet', '3']);
    await field.press('/');
    await press(['4']);
    await expect(field).toHaveValue('3/4');
    await answer(page);
    await expect(page.getByRole('status')).toContainText('Ja. Fordi n2.');
});

test('the tree begins at the top, and what the child masters lights the way down @touch', async ({ page, context }) => {
    const tasks = { taelle: 5, plus: 1, minus: 1, gange: 1 };
    const body = Object.entries(tasks).map(([id, count]) => {
        const ids = Array.from({ length: count }, (_, i) => `f:${id}-${i + 1}`);
        return `f:modul-${id} a f:Module ; f:teaches f:${id} ; f:question "Hvad er ${id}?"@da ;
  f:steps ( [ f:text "Se her."@da ] ) ; f:tasks ( ${ids.join(' ')} ) .
${ids.map(task => `${task} a f:NumberTask ; f:exercises f:${id} ; f:prompt "Skriv 3."@da ; f:answer 3 ; f:hint "3"@da ; f:because "3"@da .`).join('\n')}`;
    }).join('\n');
    const modules = `@prefix f: <https://example.org/fundament#> .\n${body}`;
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/steps.ttl', modules));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'tree', files } }));
    await context.route('**/content/modules/steps.ttl', route => route.fulfill({ body: modules }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: tree')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Mit træ' }).click();

    const tile = (name, state) => page.locator('.app-canvas').getByRole('button', { name: `${name}, ${state}` });
    const chosen = page.getByRole('complementary');
    await expect(tile('Tælle', 'åben')).toHaveAttribute('aria-pressed', 'true');
    const [start, next, last] = await Promise.all([tile('Tælle', 'åben'), tile('Plus', 'står på noget nyt'), tile('Minus', 'står på noget nyt')].map(t => t.boundingBox()));
    expect(start.y + start.height).toBeLessThan(next.y);
    expect(next.y + next.height).toBeLessThan(last.y);

    // A module further down tells what comes first, and that leads back up.
    await tile('Minus', 'står på noget nyt').click();
    await expect(chosen.getByText('Hvad er minus?')).toBeVisible();
    await chosen.getByRole('button', { name: /^Plus,/ }).click();
    await chosen.getByRole('button', { name: /^Tælle,/ }).click();
    await expect(tile('Tælle', 'åben')).toBeInViewport({ ratio: 0.9 });

    await page.getByRole('button', { name: 'Hele træet' }).click();
    for (const each of await page.locator('.app-skill').all()) {
        await expect(each).toBeInViewport({ ratio: 1 });
    }

    await chosen.getByRole('link', { name: 'Gå i gang' }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();
    for (let right = 1; right <= 5; right++) {
        await page.getByLabel('Dit svar').pressSequentially('3');
        await answer(page);
        await onward(page, right < 5 ? 'Næste opgave' : 'Se, hvad du har bygget');
    }
    await page.getByRole('link', { name: 'Hjem', exact: true }).click();
    await page.getByRole('link', { name: 'Mit træ' }).click();
    await expect(tile('Tælle', 'mestret')).toBeVisible();
    await expect(tile('Plus', 'åben')).toHaveAttribute('aria-pressed', 'true');
});

test('a mouse drags the tree without choosing what it lets go over', async ({ page }) => {
    await page.setViewportSize({ width: 700, height: 500 });
    const files = manifest.files.filter(f => /^(curriculum\/|modules\/|index\.json)/.test(f.path)); // No figures: they are not what this is about.
    await page.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'all', files } }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: all')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Mit træ' }).click();
    const canvas = page.locator('.app-canvas');
    await page.locator('#trae-taelle').click();
    await expect(page.locator('#trae-taelle')).toBeInViewport({ ratio: 0.9 });
    await page.waitForTimeout(600); // The tree glides into place.
    const [before, box] = [await canvas.evaluate(c => c.scrollLeft), await page.locator('#trae-taelle').boundingBox()];
    await page.mouse.move(box.x + 60, box.y + 40);
    await page.mouse.down();
    await page.mouse.move(box.x - 40, box.y + 40, { steps: 4 });
    await page.mouse.up();
    expect(await canvas.evaluate(c => c.scrollLeft)).toBe(before + 100);
    await expect(page.locator('#trae-taelle')).toHaveAttribute('aria-pressed', 'true');
});

test('the wheel turns to another subject, by tap, by hand, by key and by the die @touch', async ({ page }) => {
    await chooseProfile(page);

    const wheel = page.getByRole('slider', { name: 'Hjulet med fagene' });
    const isAt = async subject => {
        await expect(wheel).toHaveAttribute('aria-valuetext', subject === 'Sprog' ? 'Dansk' : 'Matematik');
        await expect(page.locator('.app-front')).toHaveClass(new RegExp(`theme-${subject}`));
        await expect(page.locator('.app-question a')).toHaveAttribute('href', subject === 'Sprog' ? /sammensatte/ : /taelle/);
    };
    const first = await wheel.getAttribute('aria-valuetext') === 'Dansk' ? 'Sprog' : 'Matematik';
    const second = first === 'Sprog' ? 'Matematik' : 'Sprog';
    await isAt(first);

    // Two subjects have six teeth each. The next tooth is always the other one.
    const box = await wheel.boundingBox();
    const at = degrees => [box.x + box.width * (.5 - .4 * Math.cos(degrees * Math.PI / 180)), box.y + box.height * (.5 + .4 * Math.sin(degrees * Math.PI / 180))];
    await page.mouse.click(...at(30));
    await isAt(second);
    await page.mouse.move(...at(0));
    await page.mouse.down();
    await page.mouse.move(...at(-14));
    await page.mouse.move(...at(-28));
    await page.mouse.up();
    await isAt(first);
    await wheel.press('ArrowDown');
    await isAt(second);

    // The die may stop at the same subject, and always at a question that can be opened.
    await page.getByRole('button', { name: 'Vis mig noget nyt' }).click();
    await page.waitForTimeout(2000);
    await page.locator('.app-question a').click();
    await expect(page.getByRole('button', { name: 'Tilbage' })).toBeVisible();
});

test('every screen of a subject has the colours of the subject', async ({ page }) => {
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Alle fag' }).click();
    const expectColours = screen => expect(page.locator(`${screen}.app-in-subject`)).toHaveClass(/\btheme-Sprog\b/);
    await page.locator('a[href="fag/Sprog"]').click();
    await expectColours('.f-app');
    await expect(page.getByRole('heading', { level: 1 }).locator('svg')).toBeVisible(); // The colour never stands alone.
    await page.getByRole('link', { name: 'Hele kortet' }).click();
    await expect(page.getByRole('heading', { level: 1 })).toHaveText('Hele kortet');
    await expectColours('.f-app');
    await page.getByRole('link', { name: /^Sammensatte ord/ }).click();
    await expectColours('.f-app');
    await page.getByRole('link', { name: 'Gå i gang' }).click();
    await expectColours('.f-screen');

    await page.getByRole('link', { name: 'Hjem' }).click();
    await page.locator('a[href="fag"]').click();
    await expect(page.locator('.f-world .f-node').first()).toBeVisible();
    const colours = await page.locator('.f-world .f-node').evaluateAll(all => all.map(e => getComputedStyle(e).getPropertyValue('--c').trim()));
    expect(colours.length).toBeGreaterThan(15);
    expect(new Set(colours).size).toBe(colours.length);
});

test('five finished attempts at something without a right answer open the way @touch', async ({ page, context }) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/try.ttl', attempts));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'try', files } }));
    await context.route('**/content/modules/try.ttl', route => route.fulfill({ body: attempts }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: try')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: 'Hvad kan en streg? Testtegning' }).click();
    await page.getByRole('button', { name: 'Til opgaven' }).click();

    // The hint is there before anything is finished, for the one who cannot begin.
    await page.getByRole('button', { name: 'Et vink' }).click();
    await expect(page.getByText('Vink p1.')).toBeVisible();
    await expect(page.getByRole('button', { name: 'Svar' })).toHaveCount(0);

    // Nobody judges it, so no yes and no not yet. After the last task the first comes again.
    for (let attempt = 1; attempt <= 5; attempt++) {
        await expect(page.getByText(attempt % 2 ? 'Tegn en glad streg.' : 'Tegn en sur streg.')).toBeVisible();
        await page.getByRole('button', { name: 'Færdig' }).click();
        await expect(page.getByRole('status')).toHaveText(new RegExp(`^\\s*Se efter p${attempt % 2 ? 1 : 2}\\.\\s*$`));
        await expect(page.getByRole('img', { name: `${attempt} af 5 forsøg` })).toBeVisible();
        if (attempt < 5) {
            await next(page);
        }
    }
    await onward(page, 'Se, hvad du har bygget');
    await expect(page.getByRole('link', { name: 'Testudstilling, på tegnebrættet' })).toBeVisible();
    await expect(page.getByRole('link', { name: 'Testtegning, prøvet' })).toBeVisible();
    await page.getByRole('button', { name: 'En opgave til' }).click();
    await expect(page.getByRole('button', { name: 'Færdig' })).toBeVisible();

    // It is in the log, so it is still there after a reload, and the parents see that nobody has judged it.
    await page.goto('/foraeldre');
    await expect(page.getByRole('heading', { name: 'Prøvet' })).toBeVisible();
    await expect(page.getByRole('img', { name: 'Testtegning, prøvet' })).toBeVisible();
});

test('the design system shows every form of answer, and they can be used', async ({ page }) => {
    await page.goto('/design');
    await expect(page.locator('[data-form]')).toHaveCount(15);
    const order = page.locator('[data-form=OrderTask]');
    for (const [i, tile] of ['1', '3', '8', '20'].entries()) {
        await order.locator('.f-tile').getByText(tile, { exact: true }).dragTo(order.locator('[data-slot]').nth(i));
    }
    await expect(order).toContainText('Svar: 1, 3, 8, 20');
});

test('explanation and tasks take turns, and a figure can be moved @touch', async ({ page, context }) => {
    const living = '<svg viewBox="0 0 200 100" role="img" aria-label="En prik" data-live="0,100" data-start="20" data-time="0.3">'
        + '<g id="dot" data-move="0:0,0 100:100,0" data-grip="50,50" transform="translate(20 0)"><circle cx="50" cy="50" r="10"/></g>'
        + '<text x="10" y="90"><tspan id="count" data-count="0:0 100:10">2</tspan></text></svg>';
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/turns.ttl', turns), hashed('figures/living.svg', living));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'turns', files } }));
    await context.route('**/content/modules/turns.ttl', route => route.fulfill({ body: turns }));
    await context.route('**/content/figures/living.svg', route => route.fulfill({ body: living }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: turns')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
    await page.getByRole('link', { name: /^Hvor mange\?/ }).click();

    // The knob, the slider and the button all move the same number.
    const press = name => onward(page, name);
    const count = page.locator('#count');
    const slider = page.getByRole('slider', { name: 'Flyt figuren' });
    await expect(count).toHaveText('2');
    await expect(slider).toHaveValue('20');
    const knob = await page.locator('.f-knob-face').boundingBox();
    const figureBox = await page.locator('svg[data-live]').boundingBox();
    const unit = Math.min(figureBox.width / 200, figureBox.height / 100);
    await page.mouse.move(knob.x + knob.width / 2, knob.y + knob.height / 2);
    await page.mouse.down();
    await page.mouse.move(knob.x + knob.width / 2 + 40 * unit, knob.y, { steps: 4 });
    await page.mouse.up();
    await expect(count).toHaveText('6');
    await slider.fill('100');
    await expect(page.locator('#dot')).toHaveAttribute('transform', 'translate(100 0)');
    await press('Sæt i gang'); // From the end it begins again, and it stops by itself.
    await expect(page.getByRole('button', { name: 'Stop', exact: true })).toBeHidden();
    await expect(count).toHaveText('10');

    // A task after the second step. The way back is to that step.
    await press('Næste');
    await press('Prøv selv');
    await expect(page.getByText('Skriv 1.')).toBeVisible();
    await press('Tilbage');
    await expect(page.getByText('Trin to.')).toBeVisible();
    await press('Prøv selv');
    await press('1');
    await press('Svar');
    await expect(page.getByRole('status')).toContainText('Ja. Fordi n1.');
    await press('Næste');
    await expect(page.getByText('Trin tre.')).toBeVisible();

    // The child who leaves comes back to the same place, and can go straight to the next task.
    await page.getByRole('link', { name: 'Hjem' }).click();
    await page.getByRole('link', { name: /^Hvor mange\?/ }).click();
    await expect(page.getByText('Trin tre.')).toBeVisible();
    await press('Til opgaven');
    await expect(page.getByText('Skriv 2.')).toBeVisible();
    await press('Se hvordan');
    await expect(page.getByText('Trin tre.')).toBeVisible();
    await press('Prøv selv');
    await press('Næste'); // Past a task without an answer.
    await expect(page.getByText('Trin fire.')).toBeVisible();

    // The tasks that are left come last: first the one after what was solved, and n1 not again.
    await press('Prøv selv');
    await expect(page.getByText('Skriv 2.')).toBeVisible();
    await press('En anden opgave');
    await expect(page.getByText('Skriv 3.')).toBeVisible();

    // Grey, the button says what is missing. A number that is begun waits while the child looks at the explanation.
    const answer = page.getByLabel('Dit svar');
    await page.getByRole('button', { name: 'Svar', exact: true }).click({ force: true });
    await expect(page.locator('.is-missing')).toBeVisible();
    await press('3');
    await press('Se hvordan');
    await expect(answer).toBeHidden();
    await press('Til opgaven');
    await expect(answer).toHaveValue('3');
    await press('Svar');
    for (const next of ['4', '5', '2']) {
        await press('Næste opgave');
        await expect(page.getByText(`Skriv ${next}.`)).toBeVisible();
        await press(next);
        await press('Svar');
    }

    // When everything is solved, the way leads on for the one who opens it again.
    await page.getByRole('link', { name: 'Hjem' }).click();
    await expect(page.locator('.app-home')).toBeVisible();
    await page.goBack();
    await press('Til opgaven');
    await expect(page.getByText('Du har løst alle opgaverne her.')).toBeVisible();
    await page.getByRole('link', { name: 'Videre til Plus' }).click();
    await expect(page.getByText('Hvor mange i alt?')).toBeVisible();

    // As long as the longest text there is, and the way onward is still on the screen.
    await onward(page, 'Se hvordan');
    await expect(page.locator('main .f-btn--main')).toBeInViewport({ ratio: 1 });
});

const openTurns = async (page, context) => {
    const files = manifest.files.filter(f => f.path.startsWith('curriculum/')).concat(hashed('modules/turns.ttl', turns));
    await context.route('**/content/manifest.json', route => route.fulfill({ json: { ...manifest, version: 'turns', files } }));
    await context.route('**/content/modules/turns.ttl', route => route.fulfill({ body: turns }));
    await page.goto('/');
    await page.getByRole('link', { name: 'Forældre' }).click();
    await expect(page.getByText('Indhold: turns')).toBeVisible();
    await page.getByRole('link', { name: 'Luk' }).click();
    await chooseProfile(page);
};

test('the place in an explanation is remembered, and two quick presses are one', async ({ page, context }) => {
    await openTurns(page, context);
    await page.getByRole('link', { name: /^Hvor mange\?/ }).click();
    await expect(page.getByText('Trin et.')).toBeVisible();
    await expect(page.getByRole('button', { name: 'Næste', exact: true })).toBeFocused();
    await page.keyboard.press('Enter');
    await expect(page.getByText('Trin to.')).toBeVisible();

    // No task is answered yet, and still the home screen and the step remember, also after a reload.
    await page.reload();
    await chooseProfile(page);
    await page.getByRole('link', { name: /^Hvor mange\?/ }).click();
    await expect(page.getByText('Trin to.')).toBeVisible();

    await page.getByRole('button', { name: 'Tilbage', exact: true }).click();
    await expect(page.getByText('Trin et.')).toBeVisible();
    await page.waitForTimeout(300);
    await page.getByRole('button', { name: 'Næste', exact: true }).click({ clickCount: 3 });
    await expect(page.getByText('Trin to.')).toBeVisible();
    await expect(page.getByText('Skriv 1.')).toBeHidden();
});

test('the way back to a task holds two steps down, over home and a reload @touch', async ({ page, context }) => {
    await openTurns(page, context);
    const press = name => onward(page, name);
    const down = async (from, to) => {
        await press('Svar');
        await page.getByRole('link', { name: `Gå et skridt ned: ${to}` }).click();
        await page.getByRole('link', { name: 'Gå i gang' }).click();
        await expect(page.getByRole('link', { name: `Tilbage til ${from}` })).toBeInViewport({ ratio: 1 });
        await press('Til opgaven');
    };
    await page.evaluate(() => Blazor.navigateTo('/modul/gange'));
    await press('Til opgaven'); // Straight from the question, without a look at the explanation.
    await press('9');
    await down('Gange', 'Plus');
    await press('8');
    await down('Plus', 'Tælle');
    await page.getByRole('link', { name: 'Tilbage til Plus' }).click();
    await expect(page.getByLabel('Dit svar')).toHaveValue('8');
    await expect(page.getByRole('link', { name: 'Tilbage til Gange' })).toBeVisible();

    // The home screen shows the task and not the help, and what was begun is still there.
    await page.getByRole('link', { name: 'Hjem' }).click();
    await page.reload();
    await chooseProfile(page);
    await page.getByRole('link', { name: /^Hvor mange gange\?/ }).click();
    await expect(page.getByLabel('Dit svar')).toHaveValue('9');
});
