import { defineConfig } from '@playwright/test';

export default defineConfig({
    testDir: '.',
    timeout: 60_000,
    // Starting the app takes seconds in a debug build: it parses the whole graph in the browser.
    expect: { timeout: 20_000 },
    fullyParallel: true,
    reporter: 'list',
    use: { baseURL: 'http://localhost:5080', locale: 'da-DK' },
    projects: [
        { name: 'desktop', testIgnore: /published/, use: { viewport: { width: 1280, height: 800 } } },
        { name: 'touch', testIgnore: /published/, grep: /@touch/, use: { viewport: { width: 820, height: 1180 }, hasTouch: true, isMobile: true } },
        // An iPad on its side in Safari: the bars of the browser take about 120 of the 820.
        { name: 'sideways', testIgnore: /published/, grep: /@touch/, use: { viewport: { width: 1180, height: 700 }, hasTouch: true, isMobile: true } },
        // Needs: dotnet publish src/Fundament.App -o artifacts/site
        { name: 'published', testMatch: /published/ },
    ],
    webServer: {
        command: 'dotnet run --project ../../src/Fundament.App',
        url: 'http://localhost:5080',
        reuseExistingServer: true,
        timeout: 180_000,
    },
});
