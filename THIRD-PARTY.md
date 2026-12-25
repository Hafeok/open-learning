# Licenser og kilder

| Del | Licens |
|---|---|
| Kode: `src/`, `tests/`, `tools/`, `server/`, `.github/` | [MPL-2.0](LICENSE) |
| Eget indhold: `content/`, `curriculum/`, `matematik.ttl` og dokumenterne | [CC BY 4.0](LICENSE-CONTENT) |
| Det, der står nedenfor | Kildens egne vilkår |

| Fra andre | Hvor | Kilde og vilkår |
|---|---|---|
| Skrifttypen Andika | `src/Fundament.App/wwwroot/design/fonts` | SIL International, [OFL 1.1](src/Fundament.App/wwwroot/design/fonts/OFL.txt) |
| Dyresilhuetter med `data-from` | `content/figures/tree.svg` | [game-icons.net](https://game-icons.net), Lorc, Delapouite m.fl., [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/). Sat ind i ét samlet ark |
| Dyrenes slægtskab og navne | `content/tree` | NCBI Taxonomy, Lex, Allearter, DOF og Fødevarestyrelsen. Se [09-stamtrae.md](09-stamtrae.md) |
| Grundstoffernes tal og navne | `content/elements` | CRC via `mendeleev` (MIT), `chemicals` (MIT) og Kalzium. Se [10-grundstoffer.md](10-grundstoffer.md) |

## Oplæsning

Lydfilerne i `content/speech` er syntetisk tale og ikke en optagelse af et menneske. De er lavet med stemmen Nic fra [Røst v3](https://huggingface.co/CoRal-project/roest-v3-chatterbox-500m) fra Alexandra Instituttet. Modellen ligger ikke i repoet. Dens [OpenRAIL-licens](https://huggingface.co/CoRal-project/roest-v3-chatterbox-500m/blob/main/LICENSE) gør ikke krav på lyden, men dens regler for brug i Attachment A gælder også for lydfilerne.

Engelske og franske ord er sagt af stemmerne `bf_emma` og `ff_siwis` fra [Kokoro](https://huggingface.co/hexgrad/Kokoro-82M) (Apache 2.0). Den franske stemme er trænet på [SIWIS](https://datashare.ed.ac.uk/handle/10283/2353) (CC BY 4.0). Tyske ord er sagt af `thorsten-high` fra [Piper](https://huggingface.co/rhasspy/piper-voices), trænet på [Thorsten-Voice](https://github.com/thorstenMueller/Thorsten-Voice) (CC0).
