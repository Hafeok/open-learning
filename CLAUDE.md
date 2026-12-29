# Working in this repository

Fundament is a learning platform in the browser. Start with `README.md`, then `02-beslutninger.md`. All content follows `11-indholdsspecifikation.md`.

- Content is in Danish. Code, comments and commits are in English.
- The design system is `src/Fundament.Design`. Read its `README.md` before you make a screen, a component or a figure, and use what is there. Draw figures with `tools/figures`, never with a new drawing library.
- Always run the `laerer` agent (`.claude/agents/laerer.md`) on every new or changed module before you show its pull request. Check its findings, fix the real errors, and list the rest in the pull request. It never approves or edits.
- Run the `brugervenlighed` agent (`.claude/agents/brugervenlighed.md`) when a screen, a button, an icon, a form of answer or the way through the app is new or changed, before you merge. Check its findings yourself. When someone stumbles on something it did not catch, add a line to its list of known faults, or a test if it can be measured.
- Content (`content/`, `curriculum/`, `matematik.ttl`) goes in a pull request of its own, and a human merges it. Code and documentation need green tests.

## This repository is public

Everything pushed here is visible at once, and copies cannot be called back.

- Write about children and parents in general. Never about a particular child, family or home: no names, ages, interests, quotes or addresses. This goes for files, comments, commits, branches and pull requests.
- Pull requests and commits say what changed and why, not who asked. Leave out a "Requested by" line and links to private projects, threads and sessions.
- Commit as `Claude <noreply@anthropic.com>` or with a GitHub noreply address.
- A merge made on GitHub is signed with the name on the account. So Claude merges code locally, with the identity above, and pushes `main`.
- Progress exported from the app never enters the repository.
