# Specifikation: emner, moduler og opgaver

Kontrakten for alt, børn og unge lærer af på platformen. Hvorfor den er, som den er, står i `00-hvorfor.md`. Den, der skriver indhold (redaktøren, Claude eller en lokal model), følger den. Testene håndhæver det, en maskine kan se. Resten læses igennem før merge.

## Helheden

```mermaid
flowchart LR
  subgraph G["Grafen: curriculum/ og matematik.ttl"]
    F[Fag] --- T[Trin og spor]
    T --- E[Emne]
    E -->|requires| E
    E -.->|related| E
  end
  subgraph I["Indholdet: content/"]
    M[Modul] -->|mindst 3| S[Trin i forklaringen]
    M -->|mindst 8| O[Opgave]
    M -->|eller| K[Skabelon]
    S --> B[Figur]
    O -.-> B
  end
  M ==>|teaches, 1 til 1| E
  O -->|exercises| E
  K -->|exercises| E
```

| Lag | Hvad det er | Du kender det som | Fil |
|---|---|---|---|
| Fag | En familie af emner med egne trin | Bounded context | `curriculum/<fag>.ttl`, `matematik.ttl` |
| Emne | Én ting, man kan. Hedder *koncept* i koden (`f:Concept`) | Knude i grafen | Samme fil |
| Modul | Det, der lærer ét emne fra sig (`f:Module`) | Implementering af emnets kontrakt, `f:goal` | `content/modules/<navn>.ttl` |
| Opgave | Ét svar, der kan være rigtigt | Test af kontrakten | I modulets fil |
| Figur | Én tegning | - | `content/figures/<navn>.svg` |

Et emne må gerne stå på kortet uden et modul. Et modul må ikke findes uden sit emne.

## Dybde: hold ikke igen

Et modul forklarer hele emnet så detaljeret, vi kan. Den eneste grund til at stoppe er, at resten kræver matematik på et højt niveau (beslutning 62). At noget er svært, langt eller uden for klassetrinnet, er ikke en grund. At læseren er et barn, er det heller ikke.

```mermaid
flowchart TD
  D[En detalje i emnet] --> Q{Kræver den matematik på et højt niveau?}
  Q -->|Nej| N{Mangler der et fundament?}
  N -->|Nej| A[Forklar den]
  N -->|Et ord eller en kort tanke| B[Forklar det her, og så detaljen]
  N -->|En hel evne for sig| C[Foreslå et nyt emne eller krav, og byg det først]
  Q -->|Ja| S[Fortæl resultatet i ord, og sig, at beregningen kommer senere]
```

| Et helt emne svarer på | Eksempel: *Tandhjul* |
|---|---|
| Hvad sker der? | Hjulene drejer hver sin vej |
| Hvorfor, helt ned til årsagen? | Tænderne skal samme vej der, hvor de mødes |
| Hvad følger af det? | På en række skifter retningen for hvert hjul |
| Hvornår holder det ikke? | Tre hjul i en ring sidder fast |
| Hvordan ved vi det? | Prøv med rigtige hjul, eller følg tænderne |
| Hvad ved ingen endnu, eller hvad er folk uenige om? | Bruges, når der er noget. Ikke her |

| # | Regel | Kontrol |
|---|---|---|
| D1 | Alle spørgsmål i tabellen, der giver mening for emnet, er besvaret | Læs |
| D2 | Intet er udeladt i stilhed. Det, der kræver høj matematik, er fortalt i ord, og teksten siger, hvad der mangler | Læs |
| D3 | En forenkling er sand. Er den kun næsten sand, siger teksten det | Læs |
| D4 | Dybden ligger i flere trin og flere opgaver, ikke i lange sætninger eller tætte skærme | Læs |
| D5 | Opgaverne prøver også dybden, ikke kun den første idé | Læs |
| D6 | Hvert *hvorfor*, et nysgerrigt barn vil stille til forklaringen, har et svar i modulet eller i fundamentet under det. Har det ikke, mangler der et trin, et krav eller et emne. Er svaret en aftale, ukendt eller høj matematik, siger teksten det | Læs, med læreren |

Matematik på et højt niveau er matematik, der selv kræver en lang vej i grafen, fx ligninger med flere ubekendte eller differentialregning i et emne om fart. Plus, gange og et forhold er det ikke. Mindstealderen på tunge emner (E8) gælder stadig.

## Kobling: sæt det sammen

Alt nyt bliver lært for at kunne bruges sammen med det, barnet allerede kan. Det sker to steder: i slutningen af hvert modul (M9), og i egne moduler, der kun sætter kendte ting sammen. De hedder koblinger (beslutning 63).

En kobling er et almindeligt emne med ét felt mere, `combines`. Tænk på den som en proces oven på flere aggregater: den ejer ingen ny viden, kun det, der bliver muligt, når de mødes.

```mermaid
flowchart BT
  P[Potenser af ti] -->|requires| K[Store tal i hovedet]
  D[Dele] -->|requires| K
  G[Gange] --> P
  K -.->|combines| P
  K -.->|combines| D
  K -.->|combines| G
```

`requires` siger, hvad der skal være lært. `combines` siger, hvad der bliver sat sammen. Her står *Gange* kun i `combines`, for det følger allerede af *Potenser af ti* (E5).

```turtle
f:store-tal-i-hovedet a f:Concept ; f:label "Store tal i hovedet"@da ; f:subject f:Matematik ;
  f:strand f:strand-numbers ; f:stage f:stage-2 ;
  f:requires f:potenser-af-ti, f:dele, f:minus ;
  f:combines f:potenser-af-ti, f:gange, f:dele ;
  f:goal "Jeg kan regne med meget store tal i hovedet ved at holde nullerne for sig selv"@da .
```

| # | Regel | Kontrol |
|---|---|---|
| K1 | En kobling sætter mindst to emner sammen, og de ligger alle under den | Test |
| K2 | Den lærer ingen ny grundviden fra sig. Mangler der en ny evne, er det et emne for sig, og det kommer først | Læs |
| K3 | Forklaringen løser det samme stykke to gange: først kun med det, barnet kunne før, og så med det nye. Barnet kan se, hvad der blev nemmere | Læs |
| K4 | Den siger, hvorfor delene passer sammen, og hvornår de ikke gør | Læs |
| K5 | De første opgaver viser vejen. I de sidste vælger barnet selv, hvilke dele barnet vil bruge, og mindst én går baglæns eller lader barnet bygge noget nyt | Læs |
| K6 | Al matematik med modul indgår i en kobling, direkte eller som fundament. Det, der venter, står i `KnownUncombined` i `ContentGraphTests` | Test |

Når barnet mestrer et emne, og det åbner en kobling med modul, er koblingen det første, app'en foreslår.

I andre fag end matematik er koblinger velkomne, men ikke krævet. M9 gælder alle fag.

## Mål: rammen om det hele

Et mål er noget, et barn gerne vil være: racerkører, brandmand, jægersoldat (beslutning 65). Det svarer på *hvad skal jeg bruge det til?* for hvert emne på vejen. App'en viser svaret, når barnet åbner et modul, og når det er mestret.

Tænk på målet som en læsemodel oven på grafen. Det ejer ingen viden og ændrer ingen krav. Det peger på emner og siger, hvad de bliver brugt til netop dér. Hedder *drøm* i koden (`f:Dream`), fordi et emnes mål (`goal`) er noget andet.

```mermaid
flowchart BT
  O[Omdrejning] --> T[Tandhjul] --> U[Udveksling]
  U -.->|uses: motoren skal op i omdrejninger| R((Racerkører))
  F[Fart] -.->|uses: omgangstid| R
  F -.->|uses: hvornår er vi fremme?| B((Brandmand))
```

*Omdrejning* har ingen egen linje hos racerkøreren. Så viser app'en linjen fra det nærmeste emne, der står på det: her *Udveksling*.

| Felt | Antal | Betydning |
|---|---|---|
| `label` | 1 | Det, man vil være |
| `question` | 1 | Et ægte spørgsmål fra jobbet |
| `text` | 1 | Hvad man laver, og hvad der er svært |
| `figure` | 1 | Tegningen på døren |
| `order` | 1 | Pladsen på skærmen |
| `parts` | 1 liste | Jobbets sider, fx *Bilen* og *Banen*. Hver har `label` og `uses` |
| `sources` | 0 eller 1 liste | Hvor fakta om jobbet kommer fra. Se [Kilder](#kilder) |
| `uses` | 1 liste pr. del | Hvert emne, jobbet bruger: `concept` og `text` |

```turtle
f:droem-racerkoerer a f:Dream ; f:label "Racerkører"@da ; f:order 1 ; f:figure "dream-racing" ;
  f:question "Hvorfor bremser en racerkører for at komme hurtigere rundt?"@da ;
  f:text "…"@da ;
  f:parts (
    [ f:label "Bilen"@da ; f:uses ( [ f:concept f:udveksling ; f:text "…"@da ] ) ]
    # flere dele
  ) .
```

Et mål ligger i `content/dreams/<navn>.ttl`.

| # | Regel | Kontrol |
|---|---|---|
| R1 | Id'et er `droem-<navn>` og ændres aldrig, for barnets valg peger på det | Formen: Test. Resten: Læs |
| R2 | Et mål har mindst to dele og bruger mindst 8 emner. Hvert emne står der højst én gang | Test |
| R3 | `text` siger, hvad man helt konkret gør med emnet i jobbet, og hvorfor det betyder noget. Ikke *det er vigtigt at kunne regne* | Læs |
| R4 | Teksten kan forstås, før emnet er lært. Den viser, hvad det skal bruges til, og lærer det ikke fra sig | Læs |
| R5 | Et emne er kun med, når jobbet virkelig bruger det. Et søgt eksempel er værre end intet | Læs |
| R6 | De fakta, der ikke kan regnes ud, står i `sources`. Ældre mål har dem i en kommentar, der begynder med `# Kilder:` | Findes: Test. Passer: Læs |
| R7 | Et mål må gerne pege på emner uden modul. De viser, hvad der skal bygges næste gang | - |
| R8 | Jobbet fortælles sandt, også det farlige. Et tungt emne får sin alder af E8, og så er linjen skjult sammen med emnet | Læs |
| R9 | Et nyt modul får en linje i mindst ét mål, hvis det ikke allerede bærer et emne med en linje | Læs |

## Vejen fra idé til børnene

```mermaid
stateDiagram-v2
  [*] --> Emne: findes på kortet, eller tilføjes
  Emne --> Klar: alt under det har modul (E7)
  Klar --> Udkast: forklaring, opgaver, figurer, facit
  Udkast --> Grøn: dotnet test
  Grøn --> Læst: læreren og tjeklisten nederst
  Læst --> PR: kun indhold
  PR --> Main: redaktøren merger, og det er godkendelsen
  Grøn --> Udkast: noget skal rettes
  Læst --> Udkast: noget skal rettes
```

I tabellerne betyder **Test**, at `dotnet test` afviser en fejl. **Læs** betyder, at kun et menneske eller Claude kan se den.

## Emne

| Felt | Antal | Betydning |
|---|---|---|
| `label` | 1 | Navnet på kortet |
| `subject` | 1 | Faget |
| `strand` | 1 | Sporet på tværs af trinnene |
| `stage` | 1 | Trinnet i faget |
| `goal` | 1 | *Jeg kan …*, uden punktum |
| `requires` | 0 eller flere | Kan ikke forstås uden |
| `related` | 0 eller flere | Hænger sammen, men spærrer aldrig |
| `combines` | 0, eller 2 og flere | Emnet er en kobling, og det her sætter den sammen |
| `gradeBand` | 0 eller 1 | 3, 6 eller 9: cirka klassetrin. Kun til forældre. Mangler, når skolen ikke har emnet |
| `minAge` | 0 eller 1 | Mindstealder på et tungt emne. Aldrig på et svært |
| `answerKind` | 0 eller 1 | Hvor et svar kommer fra: `f:answer-rule`, `f:answer-convention`, `f:answer-evidence` eller `f:answer-creation`. I dansk står det på alle emner. I de andre fag bruges kun `f:answer-creation`, når emnet ikke har noget facit (E10) |

```turtle
f:tandhjul a f:Concept ; f:label "Tandhjul"@da ; f:subject f:Fysik ;
  f:strand f:fysik-strand-maskiner ; f:stage f:fysik-stage-1 ; f:gradeBand 3 ;
  f:requires f:omdrejning, f:maskinord ;
  f:goal "Jeg kan forudsige, hvilken vej det næste hjul drejer"@da .
```

| # | Regel | Kontrol |
|---|---|---|
| E1 | Et emne er én ting, man kan. Har målet et *og* mellem to evner, er det to emner | Læs |
| E2 | Målet kan ses på et svar: *forudsige*, *regne*, *finde*. Ikke *forstå* eller *vide noget om* | Læs. Testen ser kun formen |
| E3 | `requires` bruges kun, når emnet ikke kan forstås uden. Er du i tvivl, er det `related` | Læs |
| E4 | Ingen cyklus, og intet krav til et højere trin i samme fag | Test |
| E5 | Intet krav, der allerede følger af et andet. `related` går aldrig til noget, der allerede er et krav hele vejen ned | Test |
| E6 | Et emne er forbundet med mindst ét andet, og dets klassetrin ligger ikke før kravets | Test |
| E7 | Et modul laves først, når alt under emnet har modul, hele vejen ned (beslutning 51) | Test |
| E8 | Et tungt emne får `minAge`. Et let emne må ikke kræve et tungt, for så bliver det også skjult | Læs |
| E9 | Et id er små bogstaver, tal og bindestreg, med ae, oe og aa. Det slettes og omdøbes aldrig, for børnenes svar peger på det (beslutning 19) | Formen: Test. Resten: Læs |
| E10 | Et emne uden facit er noget, barnet selv laver, siger eller gør, og hvor ingen kan sige rigtigt eller forkert. Det mærkes med `f:answerKind f:answer-creation` i alle fag og bliver *prøvet* efter 5 færdige forsøg (beslutning 29). Kan bare en del af det regnes, måles eller slås op, er den del et emne for sig med facit | At opgaverne passer til mærket: Test. Resten: Læs |

Et emne uden facit ser sådan ud, her i billedkunst:

```turtle
f:streger a f:Concept ; f:label "Streger"@da ; f:subject f:Billedkunst ;
  f:answerKind f:answer-creation .  # og de andre felter
```

Et nyt fag er en ny fil i `curriculum/` med trin (`Stage`: `label`, `order`) og spor (`Strand`: `label`, evt. `order` og `isGround`). Selve faget står i `curriculum/fag.ttl` (`Subject`: `label`, `order`, `family`).

## Modul

| Felt | Antal | Betydning |
|---|---|---|
| `teaches` | 1 | Emnet |
| `question` | 1 | Det ægte spørgsmål, modulet åbner med |
| `steps` | 1 liste | Forklaringen, ét tryk ad gangen. Hvert trin har `text` og en `figure`, og evt. `sources`. `then` er en liste med de opgaver fra `tasks`, barnet får lige efter trinnet (M10). Et spejl har `cells` og `side` i stedet. Et kalejdoskop har `degrees`, vinklen mellem de to spejle: 180, 90, 60, 45, 36, 30, 20 eller 15. Et ord foran et spejl har `word`, højst 8 bogstaver, og `sheet`: `paper` eller `clear` |
| `tasks` | Mindst 8 | Opgaverne i den rækkefølge, barnet møder dem |
| `templates` + `sizes` | I stedet for `tasks` | Regnestykker med nye tal hver gang |
| `sources` | 0 eller 1 liste | Kilder, der ikke hører til ét trin eller én opgave. Se [Kilder](#kilder) |

```turtle
f:modul-tandhjul a f:Module ;
  f:teaches f:tandhjul ;
  f:question "Hvorfor sidder tre tandhjul fast, når de alle tre rører hinanden?"@da ;
  f:steps (
    [ f:figure "gears-two" ;
      f:text "Tænderne på {a:det ene hjul} sidder i hullerne på {b:det andet}. Når det ene drejer, må det andet følge med."@da ]
    # fem trin mere
  ) ;
  f:tasks ( f:tandhjul-raekke-5 f:tandhjul-sidste-hjul ) .  # ni mere
```

Sådan skiftes forklaring og opgave:

```mermaid
flowchart LR
  T1[Trin 1] --> T2[Trin 2] --> O1{{Opgave}} --> T3[Trin 3] --> O2{{Opgave}} --> T4[Trin 4] --> R{{Resten af opgaverne}}
```

```turtle
    [ f:figure "gears-ring-count" ; f:then ( f:tandhjul-syv-i-ring ) ;
      f:text "Så er reglen: er der lige mange hjul med uret og mod uret i ringen, kan den dreje."@da ]
```

Dybden er den samme (D1). Den er bare delt op, så barnet bruger hver tanke, før den næste kommer. Barnet kan altid gå direkte til den næste opgave. Opgaver i `then` vises i den form, de har, også når barnet ellers har valgt tal eller figur.

Hele modulet ligger i `content/modules/tandhjul.ttl`. Brug det som forlæg.

| # | Regel | Kontrol |
|---|---|---|
| M1 | Et emne har højst ét modul, og et modul har ét emne. Modulet hedder `modul-<emnets id>` | Antal: Test. Navn: Læs |
| M2 | Spørgsmålet er et, barnet selv kunne stille, og forklaringen svarer på det | Læs. Testen ser kun spørgsmålstegnet |
| M3 | Der er mindst 3 trin og ingen øvre grænse. Emnet bestemmer antallet (D1). Hvert trin har én tanke og højst 5 sætninger. Er der mere at sige, så lav et trin til | Læs |
| M4 | Mindst 8 opgaver, så barnet kan fejle og stadig nå 5. Ingen øvre grænse: der er opgaver til hver del af forklaringen. Har modulet både opgaver med tal (`NumberTask`) og med figur (`GearTask`, `GridTask`, `LineTask`, `MirrorTask`), ser barnet kun den form, det har valgt. Så skal det kunne nå 8 i hver | Mindst 8: Test |
| M5 | Alt, modulet bruger, står i emnets fundament eller bliver forklaret i modulet, før det bruges. Regning skal altid stå i fundamentet. Mangler der en hel evne, så foreslå et nyt krav i grafen. Skær aldrig detaljen væk af den grund | Regning mellem to tal: Test. Resten: Læs |
| M6 | De første opgaver ligger tæt på forklaringen. De sidste kræver, at tanken bruges på noget nyt | Læs |
| M7 | Mindst to former, når emnet tillader det, og helst én, hvor barnet bygger, drejer eller forudsiger | Læs |
| M8 | Filen begynder med `# Kontrol af facit:` og siger, hvordan facit er kontrolleret | Findes: Test. Holder: Læs |
| M10 | Forklaring og opgave skiftes. Den første opgave kommer senest efter trin 3, og der er højst 4 trin i træk uden en opgave. En opgave står efter det trin, der forklarer det, den spørger om, og aldrig før. De opgaver, der ikke står i `then`, kommer til sidst: dem, der samler det hele | Antal: Test, undtagen de moduler, der venter i `modules-without-turns.txt`. Resten: Læs |
| M9 | Mindst én af de sidste opgaver bruger det nye sammen med noget, barnet kunne i forvejen. Er emnet helt uden fundament, gælder reglen ikke | Læs |

## Opgave

Alle opgaver har de samme fire felter og evt. `sources` ([Kilder](#kilder)). Formen lægger sine egne til.

| Felt | Betydning | Regel |
|---|---|---|
| `exercises` | Emnet. Det samme som modulets | O1, Test |
| `prompt` | Opgaven. Den kan forstås uden at læse forklaringen igen | O2, Læs |
| `hint` | Vises efter et forkert svar. Peger på næste tanke og giver aldrig svaret | O3, Læs. Bygge- og læseopgaver: Test |
| `because` | Vises efter et rigtigt svar. Siger hvorfor, ikke at barnet er dygtigt | O4, Læs |

App'en skriver selv *Ja.* foran `because` og *Ikke endnu.* foran `hint`. Skriv det ikke selv.

```turtle
f:tandhjul-ni-hjul a f:NumberTask ; f:exercises f:tandhjul ;
  f:prompt "9 tandhjul står på en lang række. Det første drejer med uret. Hvor mange af de 9 hjul drejer med uret?"@da ;
  f:answer 5 ;
  f:hint "Tegn 9 streger, og skriv med og mod på skift. Husk at tælle det første hjul med."@da ;
  f:because "Hjul 1, 3, 5, 7 og 9 drejer med uret. Det er 5 hjul."@da .
```

### Vælg form

```mermaid
flowchart TD
  Q{Hvad skal barnet vise?} -->|Et antal eller resultat| N{Nye tal hver gang?}
  N -->|Ja, ren regning| CT[CalculationTemplate]
  N -->|Nej| NT[NumberTask]
  Q -->|En plads på en skala| LT[LineTask]
  Q -->|Et punkt med to tal, eller en graf| PT[PointTask]
  Q -->|Hvad der kommer først| OT[OrderTask]
  Q -->|Hvad der hører sammen| ST[SortTask]
  Q -->|At barnet kan læse| R{Kan ordet tegnes?}
  R -->|Ja| MW[MatchWordsTask]
  R -->|Nej| FS[FillSentencesTask]
  Q -->|Hvad ord laver i en sætning| SE{Ordene eller tegnene?}
  SE -->|Ordene| MA[MarkWordsTask]
  SE -->|Tegnene| PU[PunctuateTask]
  Q -->|At barnet kan stave eller dele ord| BW[BuildWordTask, SplitWordTask]
  Q -->|Hvor i en tekst det står| EV[EvidenceTask]
  Q -->|En form eller bevægelse| SP[GridTask, MirrorTask, GearTask]
  Q -->|Noget, barnet selv laver, uden facit| TT[TryTask]
```

### Former

| Form | Barnet | Egne felter | Grænser (Test) | Svar i loggen |
|---|---|---|---|---|
| `NumberTask` | Skriver et tal | `answer`, evt. `build`: byg det i klodser først, og `exact`: brøken skal skrives præcis sådan | Højst 9 cifre: et helt tal, `0.7` eller en brøk som tekst, `"3/4"`. Er ét svar i modulet under nul, med komma eller en brøk, får alle modulets talopgaver den tast | `12`, `0,7`, `3/4` |
| `LineTask` | Sætter et tal på en tallinje | `answer`, `from`, `to`, `step` mellem stregerne, `marks`: tallene under linjen | 9 til 21 streger. Svaret har en streg, men står der ikke. Tallene kan skrives som i `NumberTask`, og er `step` en brøk, er stregerne brøker | `70`, `3/8` |
| `PointTask` | Sætter 1 til 6 punkter i et koordinatsystem | `points`: punkterne som `"3 -2"`, først hen og så op. `across` og `up`: første tal, sidste tal og skridtet på hver akse. Evt. `acrossName` og `upName`: hvad akserne tæller, og `given`: punkter, der står der i forvejen | 6 til 13 linjer hver vej. Hvert punkt ligger i et kryds, og intet svar står der i forvejen. Flere end ét punkt: `prompt` siger hvor mange | `(-2; 30), (3; 0)` |
| `OrderTask` | Lægger brikker i rækkefølge | `order`: den rigtige rækkefølge. App'en blander | 4 til 6 forskellige brikker | `8, 19, 80, 91` |
| `SortTask` | Lægger billedkort i grupper | `groups` med `label` og `cards` | 2 eller 3 grupper, mindst 4 kort i alt | `Fugle: and, ugle; …` |
| `MatchWordsTask` | Læser og lægger teksten ved en tegning | `pictures` med `word` og `figure`, `distractors` | Mindst 4 par og 1 for meget | `sol: sol, mus: hus, …` |
| `FillSentencesTask` | Lægger et ord i hullet i hver sætning | `sentences` med `text` (hullet er `_`), `word` og `figure`, `distractors` | Mindst 3 sætninger og 2 for meget | `Det er en ko. …` |
| `MarkWordsTask` | Trykker på ord i en sætning | `text` med de rigtige ord i klammer: `[Katten] sover på en [stol].` Hvert ord har sin egen klamme | Mindst 5 ord, og ikke dem alle | `[Katten] sover på en [stol].` |
| `PunctuateTask` | Sætter punktum eller komma i en tekst, hvor de mangler | `text`: teksten, som den skal være. `mark`: `.` eller `,`. Et komma, man selv bestemmer over, skrives `(,)` | Mindst 5 ord | `Det regner. Bilen er våd.` |
| `BuildWordTask` | Bygger et ord af brikker | `word`, `parts`, `distractors` | Delene giver ordet, mindst 1 for meget | `hus+båd` |
| `SplitWordTask` | Deler et ord | `word`, `parts` | Præcis 2 dele | `brand+bil` |
| `EvidenceTask` | Peger på de linjer i en tekst, der viser svaret | `passage`: teksten. `evidence`: linjerne, ordret som i teksten | Teksten har 6 til 12 forskellige linjer. Belægget er 1 til 3 af dem | `Bo rystede paraplyen.` |
| `GridTask` | Fylder lige lange rækker | `cells` | 2 til 24, højst 4 rækker med 6 | `3 · 4` |
| `MirrorTask` | Fylder den anden side af et spejl | `cells`: række for række, `#` er fyldt. `side`: `right`, `left`, `down`, `up` | Højst 4 ud fra spejlet og 6 langs det. Figuren er ikke sit eget spejlbillede | `..#/###/#.#` |
| `GearTask` | Forudsiger, hvilken vej hjulene drejer | `teeth`: antal tænder på hvert hjul | Mindst 5 hjul med 6 til 24 tænder | `mod uret, …` |
| `TryTask` | Laver, siger eller gør noget væk fra skærmen og trykker *Færdig* | Ingen | Kun i emner uden facit, og de har kun den form | Intet. Kun at forsøget er færdigt |
| `CalculationTemplate` | Skriver et tal, nyt hver gang | `calculation`, evt. `numbers` | Se nedenfor | `12` |

Alle former undtagen `CalculationTemplate` kan også have en `figure` ved siden af. Et modul kan blande former, og alle tæller med i de 5 rigtige. Har det både tal- og figuropgaver, vælger barnet selv.

Et svar i `NumberTask` bliver bedømt på sin værdi: `6/8`, `3/4` og `0,75` er lige rigtige, og det er `0,7` og `0,70` også. Skal brøken være forkortet, eller skal nævneren være en bestemt, så siger `prompt` det, og opgaven får `exact true`. Et vink til sådan en opgave skal også hjælpe den, der har fundet den rigtige værdi, men skrevet den på en anden måde.

```turtle
f:ligevaerdige-broeker-forkort-18 a f:NumberTask ; f:exercises f:ligevaerdige-broeker ;
  f:prompt "Forkort 12 attendedele så meget, du kan."@da ; f:answer "2/3" ; f:exact true ;
  f:hint "Kan du dele både tæller og nævner med det samme tal? Se efter, om du kan gøre det en gang til."@da ;
  f:because "12 delt med 6 er 2, og 18 delt med 6 er 3."@da .
```

I `PunctuateTask` får ordet efter et punktum selv stort begyndelsesbogstav, når barnet sætter det. Lad derfor aldrig et navn eller ordet *I* stå først efter et punktum i teksten, for så viser app'en det med lille. Teksten må kun kunne deles på én måde. Oplæsningen læser teksten uden de tegn, der mangler, for ellers røber pauserne svaret.

En `TryTask` bliver ikke rettet, så to af felterne bruges anderledes. `hint` kan ses fra begyndelsen og hjælper den, der ikke kan komme i gang. `because` kommer efter *Færdig* og siger, hvad barnet kan se efter i sit eget. App'en skriver hverken *Ja.* eller *Ikke endnu.* foran.

```turtle
f:streger-glad-og-sur a f:TryTask ; f:exercises f:streger ;
  f:prompt "Tegn en glad streg og en sur streg. Der må ikke være noget ansigt."@da ;
  f:hint "Hvordan bevæger din hånd sig, når du er sur? Lad blyanten gøre det samme."@da ;
  f:because "Se på de to streger. Er den ene mere spids eller mere tyk? Vis dem til en anden, og spørg, hvilken der er sur."@da .
```

Opgaven kan gøres igen, og det tæller som et nyt forsøg. Derfor skal hver opgave være værd at gøre to gange.

Et kort i `SortTask` er en `Card` med `label`, `figure` og `source`. Kilden er en adresse, for hvad noget *er*, kan ikke regnes ud.

En tekst, man peger i, er en `Passage` med `lines` og evt. `readAlone`. Flere opgaver kan spørge til den samme tekst. Hver linje har en knap, der læser den op. Med `readAlone true` er knappen væk, og det bruges kun, når opgaven er at læse selv.

```turtle
f:tekst-bo-kommer-hjem a f:Passage ; f:lines (
    "Bo åbnede døren."@da
    "Han rystede sin paraply på måtten."@da
    # fire linjer mere
  ) .
f:regne-det-ud-vejret a f:EvidenceTask ; f:exercises f:regne-det-ud ;
  f:prompt "Hvordan er vejret udenfor? Peg på den linje, der viser det."@da ;
  f:passage f:tekst-bo-kommer-hjem ; f:evidence ( "Han rystede sin paraply på måtten."@da ) ;
  f:hint "Led efter en ting, man kun bruger i en slags vejr."@da ;
  f:because "Man ryster en paraply, når den er våd. Så det regner."@da .
```

| # | Regel | Kontrol |
|---|---|---|
| B1 | Prøv hver af de andre linjer som svar. Kan én af dem også vise det, så ret teksten eller spørgsmålet (O6) | Læs |
| B2 | Er der mere end én linje at finde, siger `prompt` hvor mange | Læs |
| B3 | Vinket gengiver ikke linjen | Test |
| B4 | En linje er en hel sætning eller et vers, og den kan forstås, når den bliver læst op alene | Læs |
| B5 | Teksten er skrevet til opgaven eller fri at bruge. Er den hentet, står kilden i en kommentar | Læs |
| B6 | Hver tekst bruges af mindst én opgave | Test |

| # | Regel | Kontrol |
|---|---|---|
| O5 | Svaret kan ikke gættes eller findes ved udelukkelse. Ingen multiple choice, heller ikke forklædt som *skriv 1 for ja* | Grænserne i tabellen: Test. Resten: Læs |
| O6 | Der er præcis ét rigtigt svar. Prøv de forkerte brikker i hvert hul, og læs opgaven, som et barn, der vil finde et hul i den | Læs |
| O7 | Hver opgave hører til præcis ét modul | Test |
| O8 | Id'et er `<emnets id>-<kort beskrivelse>`. En opgave, der ændrer mening eller facit, får et nyt id. En slåfejl gør ikke | Læs |
| O9 | Et felt, formen ikke kender, afvises. Det fanger slåfejl som `figur` for `figure` | Test |

### Skabeloner

Et modul med ren regning har skabeloner i stedet for opgaver. Barnet vælger selv, hvor store tallene er.

| Felt | Betydning | Eksempel |
|---|---|---|
| `calculation` | Stykket. Hver krøllet parentes er ét tal for barnet. Facit regnes ud af det | `{a · b} : {a}` |
| `prompt`, `hint`, `because` | Tekster med de samme bogstaver, og med `{stykke}` og `{svar}` | `{a} børn deler {a · b} kort` |
| `numbers` | Bogstaver med egne grænser: `letter`, `from`, `to`. De andre er frie fra 2 og op | `a` fra 2 til 10 |
| `sizes`, på modulet | Det største tal, barnet møder, også undervejs og i svaret | `10 20 50 … 2000` |

- Tallene i en størrelse er altid over den forrige: *op til 2000* giver et tal mellem 1001 og 2000 et sted i stykket.
- Alle tal undervejs er mindst 1, og division går altid op. `%` er resten.
- Hver størrelse skal give mindst 8 forskellige stykker. `dotnet test` laver 40 af hver skabelon i hver størrelse og regner facit efter med en anden regnemaskine.
- Stykkerne har ingen lydfiler, fordi teksten er ny hver gang. De læses af enhedens danske stemme, hvis den har en.

## Tekst

| # | Regel | Kontrol |
|---|---|---|
| T1 | Dansk, mærket `@da`, også når der står fremmede ord i teksten. Se T12 | Test, undtagen `build` |
| T2 | Teksten fungerer læst højt. Skriv *gange*, ikke `·`, i det, der læses op, og ingen parenteser. Skabeloner må bruge tegnene | Læs |
| T3 | Korte sætninger: normalt under 10 ord og sjældent over 14. Det gælder sætningen, aldrig hvor meget der bliver forklaret | Læs |
| T4 | Enkelt sprog, svær tanke. Ingen ros, ingen *Husk nu*, ingen *forkert*, når barnet svarer | Læs |
| T5 | Et nyt ord bliver forklaret, første gang det bruges. Fagtermer bruges rigtigt og ikke i en børneudgave | Læs |
| T6 | `{a:…}` og `{b:…}` i forklaringen farver ordene som de samme dele i figuren | Læs |
| T7 | Tal fra fem cifre skrives med punktum: 25.000. Under det uden: 2000 | Læs |
| T8 | En enkelt lyd skrives i skråstreger, `/s/`, og kræver en lydfil | Læs |
| T9 | Børnenes navne, alder og svar står aldrig i indholdet, heller ikke i en kommentar | Læs |
| T10 | Teksten siger *du*. Den regner ikke med en bestemt alder, et bestemt køn eller en bestemt familie, og den siger aldrig, at noget er for børn | Læs |
| T11 | Et råd om sikkerhed eller sundhed er kun med, hvor det øger forståelsen af emnet. Det siger hvorfor og har en myndighed som kilde (Q5) | Læs |
| T12 | Engelsk, tysk og fransk står i `{en:…}`, `{de:…}` og `{fr:…}`, så den rigtige stemme siger ordene. Danske låneord, fx *computer*, mærkes ikke | Læs |

Sådan ser T12 ud: `"På engelsk siger man {en:Thank you}. Det er høfligt."@da`.

- Mærket går om hele det fremmede stykke, også når det er flere sætninger. Tegnet efter det hører til den danske sætning.
- Et mærke kan ikke stå inde i et andet. `{a:…}` og `{en:…}` kan altså ikke farve og tale på samme ord.
- I `f:text` på `FillSentencesTask`, `MarkWordsTask` og `PunctuateTask` går mærket om hele teksten eller slet ikke: `"{en:He _ to school.}"`. Ordet i `f:word` mærkes ikke.
- Etiketter, kort, brikker og svar mærkes ikke. De bliver ikke læst op med de fremmede stemmer.
- En tekst med fremmede ord har ingen højttaler, før lydfilen er lavet. Den danske stemme på enheden ville lære barnet en forkert udtale.

## Figur

| # | Regel | Kontrol |
|---|---|---|
| F1 | Hver figur, der er nævnt, findes som `content/figures/<navn>.svg`. Navnet er engelsk | Findes: Test |
| F2 | Farverne kommer fra designsystemet: `var(--ink)`, `var(--part-a)`, `var(--part-b)`. Aldrig en fast farve. Handler figuren om selve farverne, hedder den `colour-…` og må bruge `var(--hue-red)` og de andre `hue`-farver. Farven står aldrig alene: et ord eller en form siger det samme | Navn og farve: Test. Aldrig alene: Læs |
| F3 | Ingen scripts, stilark, billeder eller links ud. Intet bevæger sig af sig selv: bevægelse står i `data-live` og de andre `data-`felter (F7) | Test |
| F4 | En figur i et trin eller ved en opgave har `aria-label`. Den siger, hvad man ser, og aldrig svaret | Findes: Test. Røber svaret: Læs |
| F5 | Tegningen passer: 24 tænder er 24 tænder, og en mængde, der skal tælles, kan tælles | Læs, og helst et script |
| F6 | Kan figuren undværes, uden at tanken bliver sværere, så er den for meget | Læs |
| F7 | Handler trinnet om noget, der drejer, flytter sig, vokser, bliver delt eller ændrer sig, så er figuren levende: barnet kan trække i den. Barnet skal opdage tanken ved at røre, ikke bare se en pil. En figur, der ikke bliver klarere af at bevæge sig, står stille | Formen: Test. Resten: Læs |
| F8 | En levende figur er rigtig hele vejen, ikke kun ved start og slut: hjul følges tand for tand, og tal passer til det, man ser. Kontrollér den ved mindst tre værdier | Læs, og helst et script |

Et kort og en tegning ved et ord har `aria-hidden`, fordi navnet står ved siden af, eller fordi tegningen er selve opgaven. Mål og udtryk står i [designsystemet](src/Fundament.Design/README.md). Tegn med `tools/figures`, som har farverne, reglerne og de ting, der går igen, så et modul ikke skal have sit eget tegneværktøj.

## Facit

Et forkert facit er værre end ingen opgave. Hvordan det kontrolleres, afhænger af, hvor svaret kommer fra. Skriv metoden i filens første kommentar.

| Svaret er | Kontrol | Eksempel |
|---|---|---|
| Regnet | Regnes efter af et særskilt script, ikke af den, der skrev opgaven | *Hvad er 36 gange 10?* |
| Talt på en figur | Et script tæller i svg-filen | *Hvor mange hjul drejer med uret?* |
| Et faktum | En kilde, man kan åbne. Læs den, og skriv den i `sources`, eller i `source` på et kort (Q1 til Q9) | *En flagermus er et pattedyr* |
| Der er intet facit | Skriv det i kommentaren, og hvorfor emnet ikke har noget. Kontrollér de fakta, der står i forklaringen, som alle andre | *Skriv en historie om en drage* |
| Belæg i en tekst | Hver linje i teksten prøves som svar (B1) | *Hvilken linje viser, at det regner?* |
| En sprogregel eller aftale | Slås op i en ordbog. Hvert ord prøves i hvert hul | *Lad os _ ud* |

Er kilderne uenige, så vælg et andet eksempel, eller sig i teksten, at forskerne er uenige.

## Kilder

Et barn, der spørger *hvor ved du det fra?*, skal kunne få svaret i app'en. Derfor er en kilde indhold og ikke en kommentar. Knappen med bogen på hvert modul viser dem.

```mermaid
flowchart LR
  P[Påstand i modulet] --> R{Kan den regnes, tælles<br/>eller ses på figuren?}
  R -->|Ja| F[Ingen kilde. Kontrollen står i kommentaren]
  R -->|Nej| K[Find en side, og åbn den]
  K --> S{Siger siden det?}
  S -->|Ja| J[Skriv den i sources med read]
  S -->|Nej| N[Find en anden side, eller ret modulet]
  K -->|Kan ikke åbnes| U[Skriv den uden read]
```

`sources` er en liste og står på det, den er belæg for: et trin, en opgave, et modul eller et mål. Hver kilde har de her felter:

| Felt | Antal | Betydning | Du kender det som |
|---|---|---|---|
| `claim` | 1 | Det, kilden er belæg for, i en hel sætning | Påstanden i en nanopublikation |
| `title` | 1 | Sidens eller bogens titel | `dcterms:title` |
| `url` | 1 | Adressen, med https | `prov:hadPrimarySource` |
| `read` | 0 eller 1 | Den dag, nogen åbnede siden og så, at den siger det | Tidspunktet for et tjek |

```turtle
    [ f:figure "tid-aar" ; f:text "Et år er lidt mere end 365 døgn. Derfor er der skudår."@da ;
      f:sources ( [ f:claim "Et år er 365,2422 døgn."@da ; f:title "Skudår" ; f:url <https://lex.dk/skudår> ; f:read "2026-12-25"^^xsd:date ] ) ]
```

| # | Regel | Kontrol |
|---|---|---|
| Q1 | Hver påstand, der ikke kan regnes, tælles eller ses på figuren, har en kilde. Det gælder også navne, årstal og historier | Læs |
| Q2 | `claim` siger det samme som modulet, og siden siger det samme som `claim`. En side om emnet er ikke nok | Læs |
| Q3 | `read` skrives kun af den, der selv har åbnet siden. Et søgeresultat, et uddrag eller hukommelsen tæller ikke. Uden `read` står der *Ikke læst igennem endnu* i app'en | Læs |
| Q4 | Vælg den bedste side: først et dansk opslagsværk eller en dansk myndighed, så en udenlandsk myndighed, et museum, et universitet eller en forskningsartikel. Wikipedia bruges, når der ikke er andet, og helst ikke alene | Læs |
| Q5 | Et råd om sundhed, mad eller sikkerhed har en myndighed som kilde | Læs |
| Q6 | Et modul uden fakta at slå op har ingen `sources`, men en linje, der begynder med `# Ingen kilder:` og siger hvorfor. Intet modul har adresser i kommentarer | Test |
| Q7 | `claim` røber ikke svaret på en opgave, hvis det kan undgås | Læs |
| Q8 | Kilden står ved det trin eller den opgave, den er belæg for. På modulet står kun det, der gælder flere steder | Læs |
| Q9 | Ændres en påstand, så læs kilden igen, og skriv en ny `read` | Læs |

## Ét stykke arbejde, én pull request

| Ændring | PR | Hvem merger |
|---|---|---|
| Emner, moduler, opgaver, skabeloner, figurer, lyd | Kun indhold, helst ét modul | Redaktøren. Det merge er godkendelsen |
| Ny svarform, ny regel i kontrollerne, app'en | Kun kode, før det modul, der bruger den | Claude, når testene er grønne |

```bash
dotnet test --filter "FullyQualifiedName~.Content"      # kun indholdet, mens du skriver
dotnet test                                             # alt, før pull request
git diff origin/main -- content curriculum matematik.ttl | grep '^-f:'   # fjernede id'er: skal være tom eller forklaret
dotnet run --project src/Fundament.App                  # løs hver opgave, også forkert
```

**Tjeklisten.** Alt, der er mærket *Læs*, samlet i den rækkefølge, det er lettest at se:

0. Hvad vil man bruge emnet til i et af målene? Mangler linjen, så skriv den. (R3-R5, R9)
1. Hvad ville et barn, der vil vide alt, spørge om bagefter? Kan det besvares uden høj matematik, mangler det i modulet. (D1-D3, D5, D6)
2. Læs forklaringen højt. Svarer den på spørgsmålet, og bruger den noget, der hverken er forklaret eller i fundamentet? (M2, M5, T2-T5)
3. Løs alle opgaver i app'en. Findes der et svar til, som også er rigtigt? (O6)
4. Svar forkert på dem alle. Hjælper vinket uden at give svaret? (O3)
5. Se på figurerne ved siden af teksten. Passer farver, antal og `aria-label`? (T6, F4, F5)
6. Åbn kilderne, se, at de siger det, og skriv `read`. Kør facit-scriptet igen. (Facit, Q1 til Q9)
7. Er målet det, opgaverne faktisk prøver? (E2, M6)
8. Hvad kan barnet nu, som barnet ikke kunne med delene hver for sig? Findes der en kobling, der viser det? (M9, K2-K6)

**Læreren.** Kør altid agenten `laerer` på hvert nyt eller ændret modul, før PR'en vises til redaktøren (beslutning 69).

| Læreren finder | Så gør du |
|---|---|
| En fejl | Efterprøv den, og ret den. Kan kilden ikke åbnes, så ret ikke, men skriv det i PR'en |
| Et *hvorfor* uden svar (D6) | Svar i modulet eller i fundamentet. Er svaret en hel evne for sig, så foreslå et nyt emne eller krav |
| En anden mangel efter D1 til D5 eller M9 | Udfyld den, eller skriv i PR'en, hvorfor den venter |
| Et nyt forslag | Skriv det i PR'en. Redaktøren vælger |

Læreren erstatter ikke tjeklisten: den, der skriver, løser stadig opgaverne i app'en. Den erstatter heller ikke redaktørens ja.

Skriv i PR'en, hvad læreren fandt, hvad modulet lærer fra sig, hvad det står på, hvordan facit er kontrolleret, og hvad der ikke er prøvet.

## Det kan specifikationen ikke endnu

| Hul | Følge |
|---|---|
| En `TryTask` gemmer ikke det, barnet laver | Barnet kan ikke se sine gamle tekster og tegninger i app'en. De ligger på papiret |
| Emner uden facit er kun mærket i dansk | Et emne i et andet fag mærkes i samme pull request som dets modul (E10) |
| Slettede id'er opdages ikke af testene | Kør linjen med `git diff` ovenfor |

De moduler, der fandtes 2026-12-23, er skrevet før reglerne om dybde og kobling. 63 af dem er gennemgået og uddybet efter reglerne 2026-12-24. De fem om atomer og bindinger bliver skrevet om for sig.

Grænserne for sætninger er målt på de samme moduler. De er ikke afprøvet på børnene. Ret dem her, når noget viser sig at være forkert.
