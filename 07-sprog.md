# Dansk: hvad det består af, og hvordan det hænger sammen

121 koncepter og 190 afhængigheder i dansk. Faget hedder *Dansk* på kortet og ligger i familien *Sprog*. Dets id er stadig `f:Sprog`. Kilden er `curriculum/sprog.ttl`. Denne fil forklarer den. Engelsk, tysk og fransk har egne filer.

**Kort svar:** Sprog er ikke ét ubestemt fag. Omkring halvdelen har et facit ligesom matematik, og en regel giver det meste af det. Resten har ikke ét facit, men heller ikke frit slag: et svar skal kunne vises i teksten eller virke på en læser.

## Helheden: to tårne, der mødes

Matematik er tæt på ét tårn med *Tælle* i bunden. Sprog har to. Det ene handler om tegn, det andet om mening. De mødes i *Læse med forståelse*.

```mermaid
flowchart BT
  subgraph Tegn["Tårn 1: tegn, mest regler"]
    AL[Alfabetet] --> A[Lyd og bogstav]
    A --> L[Lydene i et ord]
    L --> B[Læse ord]
    B --> C[Ordets og sætningens dele]
  end
  subgraph Mening["Tårn 2: mening, mest belæg"]
    D[Lytte og genfortælle] --> E[Hvad vil personen?]
    D --> R[Regne ud, hvad der ikke bliver sagt]
  end
  B --> F((Læse med forståelse))
  D --> F
  F --> G[Læse mellem linjerne]
  R --> G
  G --> H[Tema]
  E --> H
  H --> I[Tolkning med belæg]
```

**Hvad det betyder for børnene:** Man kan gå højt op i tårn 2 uden at kunne læse, hvis teksten bliver læst højt. 28 af de 121 koncepter kræver ikke bogstaver, heriblandt *Argumentets dele* og *Modargument*. Et barn på 6 år kan altså tænke svære tanker om en historie, mens det lærer at læse.

## Vejen til at læse og skrive

Sporet *Læse og skrive* er én lige vej: **alfabet → lyde → ord → sætninger**. Engelsk, tysk og fransk følger den samme vej, og de fire skridt er de første trin i hvert fag. I dansk gælder den kun dette spor. Historier, rim og samtale kan man begynde på uden bogstaver.

```mermaid
flowchart BT
  AL[Alfabetet] --> LB[Lyd og bogstav]
  LB --> LI[Lydene i et ord]
  LI --> LO[Læse ord]
  LI --> SL[Stave efter lyden]
  LO --> SO[Små ord, du møder hele tiden]
  SO --> LS[Læse en sætning]
  LS --> LF((Læse med forståelse))
  X1[Hvad er en sætning?]:::ext --> LF
  X2[Genfortælle]:::ext --> LF
  X3[Hvad ord betyder]:::ext --> LF
  SL --> SS((Skrive en sætning))
  X4[Punktum og stort bogstav]:::ext --> SS
  classDef ext fill:#fff,stroke:#888,color:#111,stroke-dasharray:5 5
```

**Fundamentet spærrer ikke.** Sporet ligger som et bånd under alle fag på kortet (`f:isGround`). Det er som et delt bibliotek, alle har glæde af, og ikke en kontrakt, som hvert fag skal opfylde. Modulerne læses højt, så et barn kan lære om tal og dyr, før det læser flydende. Kun `f:requires` spærrer, og den bruges kun, hvor en opgave faktisk kræver læsning eller skrivning.

| Ændring i grafen | Hvorfor |
|---|---|
| Nyt: *Alfabetet*, og *Lyd og bogstav* bygger på det | Bogstavernes navne og rækkefølge kommer først, så resten har noget at stå på. Se beslutning 84 |
| *Lydene i et ord* bygger på *Lyd og bogstav* | Lydøvelser virker bedst sammen med bogstaver. Så er vejen også én linje og ikke to |
| *Lydene i et ord* er et krav for *Læse ord* | Man kan ikke trække lydene sammen til et ord uden at vide, at ordet består af lyde. Danske børn, der øvede det før skolen, læste og stavede bedre til og med 2. klasse |
| *Rim* er ikke længere et krav for *Lydene i et ord* | De hænger sammen, men man kan høre lydene uden at kunne rime. Det er min faglige vurdering |
| Nyt: *Små ord, du møder hele tiden* | *Jeg*, *det* og *er* står næsten overalt og lyder ikke, som de skrives |
| Nyt: *Læse en sætning* | Der var et stort hop fra ét ord til en hel tekst |

## Fire slags svar

Det er nøglen til faget. Hvert koncept har én slags i `f:answerKind`.

| Slags | Hvor kommer svaret fra? | Du kender det som | Eksempel | Antal |
|---|---|---|---|---|
| **Regel** | Det kan udledes | Invariant, ren funktion | *En hushund* er en hund, fordi sidste led bestemmer | 49 |
| **Aftale** | Det skal slås op | Referencedata, vokabular | Det hedder *et hus*, og *hjul* har h. Ingen regel giver svaret | 16 |
| **Belæg** | Det skal vises i teksten | Projektion over en event-log | *Bo savner nogen*, fordi der står to kopper | 42 |
| **Skabelse** | Det skal virke på en læser | Kontrakt med en forbruger | En vejledning, som en anden kan følge | 13 |

Regel og aftale har facit, i alt 65 koncepter. Matematik har også aftaler, for eksempel at gange kommer før plus. Der er bare færre af dem.

Folkeskolens afgangsprøve deler på samme måde. Læsning og retskrivning rettes med ét point pr. rigtigt svar. Skriftlig fremstilling får en helhedsvurdering af funktion, indhold og form ([prøvevejledning, 2025](https://uvm.dk/media/lrbnes2s/251120-vejledning-til-folkeskolens-proever-i-dansk-i-9-klasse.pdf)).

## Den regelbundne del: sprog som en compiler

Hvert lag bygger af dele fra laget under. Jo længere op, jo mere afgør sammenhængen.

| Lag | Del | Compiler | Sætningen *Kan du række mig saltet?* |
|---|---|---|---|
| Lyd og skrift | Bogstav | Tegn | *k-a-n* |
| Ord | Stamme og endelse | Token | *salt* + *et* |
| Sætning | Led | Syntakstræ | *du* er grundled, *kan række* er udsagnsled |
| Tekst | Afsnit | Modul | Replikken hører til et måltid |
| Brug | Hensigt | Kald med effekt | Formen er et spørgsmål. Hensigten er en ordre |

I det sidste lag er *ja* et korrekt svar på formen og et forkert svar på hensigten. En query er brugt som en command.

**Ord har bounded contexts.** *Bakke* er ét ord med to betydninger: en på et bord og en i et landskab. Man kan ikke sige, hvad det betyder, før man kender sammenhængen.

**Tre prøver, der virker som en test i kode:**

| Koncept | Prøve | Resultat |
|---|---|---|
| Nutids-r | Byt med *spise* og *spiser* | *Han kører*, for det hedder *han spiser* |
| Udsagnsleddets faste plads | Flyt et andet led forrest | *I dag spiser jeg kage*. Udsagnsleddet bliver nummer to |
| Hovedsætning og ledsætning | Sæt *ikke* ind | *Han kommer **ikke***, men *at han **ikke** kommer* |

Reglerne i sprog har flere undtagelser end i matematik. En opgave skal derfor vælge ord, hvor reglen holder, og modulet skal sige, at der findes undtagelser.

## Den tolkende del: teksten er loggen, tolkningen er en projektion

Teksten kan ikke ændres. Man læser den og bygger en model, der forklarer den.

> Da Bo kom hjem, stillede han sin våde paraply i hjørnet. Han sagde ikke noget. Der stod to kopper på bordet, men kun én stol.

| Påstand | Belæg i teksten | Status |
|---|---|---|
| Det har regnet | Våd paraply | Holder |
| Bo savner nogen | To kopper, én stol, han er tavs | Mulig tolkning |
| Bo venter en gæst | To kopper | Mulig, men *kun én stol* taler imod |
| Bo har glemt sin paraply | Han har den med | Modsagt af teksten |

Der er altså to mulige tolkninger, men ikke alt er muligt:

1. **Modsagt** af teksten er forkert, og det kan kontrolleres.
2. **Uden belæg** er et gæt.
3. **Mest belæg** er den stærkeste tolkning. To kloge læsere kan stadig være uenige.

Det svarer til en videnskabelig hypotese, der skal passe med alle data. Det er derfor ikke smag, og det er heller ikke matematik.

```mermaid
flowchart LR
  T[Tekst: fast] --> S[Spor: ord og steder]
  S --> P1[Tolkning 1]
  S --> P2[Tolkning 2]
  S -.->|modsiger| X[Afvist]
  P1 --> V{Hvem forklarer flest spor?}
  P2 --> V
```

## Det skabende: en tekst har en kontrakt

En tekst er god, når den gør det, den skal, for den læser, den er til. Kontrakten er læser, formål og form. Man kan ikke måle, om den er smuk. Man kan prøve, om den virker: *Kan min bror bygge klodstårnet efter min vejledning?*

## Tre forskelle fra matematikgrafen

| | Matematik | Sprog |
|---|---|---|
| Hvad `requires` betyder | Mest logisk: *Gange* er defineret ud fra *Plus* | Oftere praktisk: det er sværere uden. Kanterne er mere usikre |
| Kredsløb | Næsten ingen | Læsning giver flere ord, og flere ord giver bedre læsning. Grafen skal være uden cykler, så kanten viser det første møde |
| Dybde | Nyt stof hver gang | Samme koncept på sværere tekster. *Tema* findes i en billedbog og i en roman |

Fordi sprog vokser på sværere tekster, bør et koncept kunne komme igen med en ny tekst. Det passer med beslutning 24.

## Opgaver og mestring

Rammen kræver 5 rigtige og et kontrolleret facit. Det kan bruges til mere, end man skulle tro:

| Slags | Opgave med facit | Hvordan facit kontrolleres |
|---|---|---|
| Regel | *Hvad er en hushund?* | Reglen i skabelonen, plus en liste med afprøvede ord |
| Aftale | *Hvilket bogstav mangler: _jul?* | Slås op i Retskrivningsordbogen |
| Belæg | *Peg på den sætning, der viser, at det har regnet* | Redaktøren godkender hvert facit. Viser flere linjer det, beder opgaven om dem alle (`EvidenceTask`) |
| Skabelse | Ingen. Kun rammer kan tjekkes: *Er der punktum?* | - |

- Spørg om **sporet**, ikke om meningen. *Hvad betyder digtet?* har ikke et facit. *Hvilken linje taler imod, at Bo venter en gæst?* har.
- Facit skal kunne være en **mængde af godkendte svar**. Startkomma er for eksempel valgfrit, så begge måder er rigtige ([Dansk Sprognævn, 2025](https://dsn.dk/wp-content/uploads/2024/12/Komma-basisreglerne_september-2025.pdf)).
- De 13 skabende koncepter kan ikke få 5 rigtige. De bliver i stedet *prøvet* efter 5 færdige forsøg uden rigtigt eller forkert (beslutning 29). Prøvet åbner vejen videre på samme måde som mestret. App'en gemmer, at forsøget er færdigt, og ikke selve teksten.

## Ét koncept som data

```turtle
f:tema a f:Concept ; f:label "Hvad handler det egentlig om?"@da ; f:subject f:Sprog ;
  f:strand f:sprog-strand-fortaelling ; f:stage f:sprog-stage-4 ; f:gradeBand 6 ;
  f:answerKind f:answer-evidence ;
  f:requires f:fortaelling-opbygning, f:laese-mellem-linjerne ;
  f:goal "Jeg kan finde et tema og pege på tre steder, der viser det"@da .
```

`f:answerKind` er ny i forhold til `matematik.ttl`. De fire koncepter fra første version har samme id og navn som før. *Læse ord* har fået ét krav mere.

## Hele træet

Tallet er antal koncepter. Trin er rygraden, spor er emnet.

| Trin | Læse og skrive | Lyd og skrift | Ord | Sætning | Fortælling og tolkning | Tekster | Sprog i brug |
|---|---|---|---|---|---|---|---|
| 5 · Sprog om sprog |  |  | 1 | 1 | 3 |  | 6 |
| 4 · Tolkning og argument |  |  | 1 | 1 | 7 | 2 | 5 |
| 3 · Tekst |  |  | 1 |  | 4 | 11 | 2 |
| 2 · Ordets og sætningens dele |  |  | 11 | 20 | 2 | 1 | 2 |
| 1 · Læse og stave | 6 | 5 |  | 3 | 2 |  | 5 |
| 0 · Lyd, ord og fortælling | 2 | 2 | 4 |  | 7 |  | 3 |

**Slags pr. spor.** Usikkerheden er samlet ét sted:

| Spor | Regel | Aftale | Belæg | Skabelse |
|---|---|---|---|---|
| Læse og skrive | 3 | 2 | 2 | 1 |
| Lyd og skrift | 5 | 2 |  |  |
| Ord | 9 | 7 | 2 |  |
| Sætning | 22 | 3 |  |  |
| Fortælling og tolkning | 3 |  | 21 | 1 |
| Tekster | 1 |  | 6 | 7 |
| Sprog i brug | 6 | 2 | 11 | 4 |
| **I alt** | **49** | **16** | **42** | **13** |

**Den længste vej:** Først, så, til sidst → Genfortælle → Hvad føler personen? → Hvad vil personen? → Historiens problem → Historiens form → Hvad handler det egentlig om? → En tolkning med belæg → To tolkninger af samme tekst → En fortæller, man ikke kan stole på

**Farver i kortene:** blå er regel, gul er aftale, grøn er belæg, lyserød er skabelse. Stiplede bokse hører til et andet spor.

### Spor: Læse og skrive

```mermaid
flowchart BT
  subgraph s0["0 · Lyd, ord og fortælling"]
    n_alfabet["Alfabetet"]:::convention
    n_lyd_og_bogstav["Lyd og bogstav"]:::convention
    n_lyde_i_ord["Lydene i et ord"]:::rule
  end
  subgraph s1["1 · Læse og stave"]
    n_laese_ord["Læse ord"]:::rule
    n_stave_lydret["Stave efter lyden"]:::rule
    n_smaa_ord["Små ord, du møder hele tiden"]:::convention
    n_laese_en_saetning["Læse en sætning"]:::evidence
    n_laese_med_forstaaelse["Læse med forståelse"]:::evidence
    n_skrive_en_saetning["Skrive en sætning"]:::creation
  end
  n_genfortaelle["Genfortælle"]:::ext
  n_ordbetydning["Hvad ord betyder"]:::ext
  n_punktum["Punktum og stort bogstav"]:::ext
  n_saetning["Hvad er en sætning?"]:::ext
  n_alfabet --> n_lyd_og_bogstav
  n_lyd_og_bogstav --> n_lyde_i_ord
  n_lyde_i_ord --> n_laese_ord
  n_lyde_i_ord --> n_stave_lydret
  n_laese_ord --> n_smaa_ord
  n_smaa_ord --> n_laese_en_saetning
  n_laese_en_saetning --> n_laese_med_forstaaelse
  n_saetning --> n_laese_med_forstaaelse
  n_genfortaelle --> n_laese_med_forstaaelse
  n_ordbetydning --> n_laese_med_forstaaelse
  n_stave_lydret --> n_skrive_en_saetning
  n_punktum --> n_skrive_en_saetning
  classDef rule fill:#dbeafe,stroke:#1d4ed8,color:#111
  classDef convention fill:#fef3c7,stroke:#b45309,color:#111
  classDef evidence fill:#dcfce7,stroke:#15803d,color:#111
  classDef creation fill:#fce7f3,stroke:#be185d,color:#111
  classDef ext fill:#fff,stroke:#888,color:#111,stroke-dasharray:5 5
```

### Spor: Lyd og skrift

```mermaid
flowchart BT
  subgraph s0["0 · Lyd, ord og fortælling"]
    n_rim["Rim"]:::rule
    n_stavelser["Stavelser"]:::rule
  end
  subgraph s1["1 · Læse og stave"]
    n_vokaler_og_konsonanter["Vokaler og konsonanter"]:::convention
    n_alfabetisk_orden["Alfabetisk orden"]:::rule
    n_bogstaver_der_skifter_lyd["Bogstaver, der skifter lyd"]:::rule
    n_stumme_bogstaver["Stumme bogstaver"]:::convention
    n_dobbelt_konsonant["Dobbelt konsonant"]:::rule
  end
  n_laese_ord["Læse ord"]:::ext
  n_lyd_og_bogstav["Lyd og bogstav"]:::ext
  n_stave_lydret["Stave efter lyden"]:::ext
  n_lyd_og_bogstav --> n_vokaler_og_konsonanter
  n_lyd_og_bogstav --> n_alfabetisk_orden
  n_laese_ord --> n_bogstaver_der_skifter_lyd
  n_vokaler_og_konsonanter --> n_bogstaver_der_skifter_lyd
  n_laese_ord --> n_stumme_bogstaver
  n_vokaler_og_konsonanter --> n_dobbelt_konsonant
  n_stave_lydret --> n_dobbelt_konsonant
  classDef rule fill:#dbeafe,stroke:#1d4ed8,color:#111
  classDef convention fill:#fef3c7,stroke:#b45309,color:#111
  classDef evidence fill:#dcfce7,stroke:#15803d,color:#111
  classDef creation fill:#fce7f3,stroke:#be185d,color:#111
  classDef ext fill:#fff,stroke:#888,color:#111,stroke-dasharray:5 5
```

### Spor: Ord

```mermaid
flowchart BT
  subgraph s0["0 · Lyd, ord og fortælling"]
    n_ordbetydning["Hvad ord betyder"]:::convention
    n_synonymer_og_modsaetninger["Synonymer og modsætninger"]:::convention
    n_overbegreber["Overbegreber"]:::rule
    n_flertydige_ord["Ord med to betydninger"]:::convention
  end
  subgraph s2["2 · Ordets og sætningens dele"]
    n_sammensatte_ord["Sammensatte ord"]:::rule
    n_maskinord["Maskinord"]:::rule
    n_sidste_led_bestemmer["Sidste led bestemmer"]:::rule
    n_ordets_dele["Stamme og endelse"]:::rule
    n_forstavelser["Forstavelser"]:::rule
    n_nye_ord_med_endelser["Nye ord med endelser"]:::rule
    n_ordfamilier["Ordfamilier"]:::rule
    n_ordbog["Slå op i ordbogen"]:::convention
    n_laaneord["Låneord"]:::convention
    n_fagord["Fagord fra græsk og latin"]:::rule
    n_faste_udtryk["Faste udtryk"]:::convention
  end
  subgraph s3["3 · Tekst"]
    n_ord_ud_fra_sammenhaengen["Ord ud fra sammenhængen"]:::evidence
  end
  subgraph s4["4 · Tolkning og argument"]
    n_ords_farve["Ords farve"]:::evidence
  end
  subgraph s5["5 · Sprog om sprog"]
    n_ords_historie["Ords historie"]:::convention
  end
  n_alfabetisk_orden["Alfabetisk orden"]:::ext
  n_bogstaver_der_skifter_lyd["Bogstaver, der skifter lyd"]:::ext
  n_laese_med_forstaaelse["Læse med forståelse"]:::ext
  n_laese_ord["Læse ord"]:::ext
  n_ordklasser["Ordklasser"]:::ext
  n_stumme_bogstaver["Stumme bogstaver"]:::ext
  n_flertydige_ord --> n_synonymer_og_modsaetninger
  n_ordbetydning --> n_overbegreber
  n_ordbetydning --> n_flertydige_ord
  n_laese_ord --> n_sammensatte_ord
  n_sammensatte_ord --> n_maskinord
  n_sammensatte_ord --> n_sidste_led_bestemmer
  n_overbegreber --> n_sidste_led_bestemmer
  n_laese_ord --> n_ordets_dele
  n_ordets_dele --> n_forstavelser
  n_ordets_dele --> n_nye_ord_med_endelser
  n_ordklasser --> n_nye_ord_med_endelser
  n_ordets_dele --> n_ordfamilier
  n_stumme_bogstaver --> n_ordfamilier
  n_alfabetisk_orden --> n_ordbog
  n_laese_ord --> n_ordbog
  n_flertydige_ord --> n_ordbog
  n_bogstaver_der_skifter_lyd --> n_laaneord
  n_ordbog --> n_laaneord
  n_forstavelser --> n_fagord
  n_laaneord --> n_fagord
  n_sammensatte_ord --> n_fagord
  n_flertydige_ord --> n_faste_udtryk
  n_flertydige_ord --> n_ord_ud_fra_sammenhaengen
  n_laese_med_forstaaelse --> n_ord_ud_fra_sammenhaengen
  n_synonymer_og_modsaetninger --> n_ords_farve
  n_ord_ud_fra_sammenhaengen --> n_ords_farve
  n_laaneord --> n_ords_historie
  n_ordfamilier --> n_ords_historie
  classDef rule fill:#dbeafe,stroke:#1d4ed8,color:#111
  classDef convention fill:#fef3c7,stroke:#b45309,color:#111
  classDef evidence fill:#dcfce7,stroke:#15803d,color:#111
  classDef creation fill:#fce7f3,stroke:#be185d,color:#111
  classDef ext fill:#fff,stroke:#888,color:#111,stroke-dasharray:5 5
```

### Spor: Sætning

```mermaid
flowchart BT
  subgraph s1["1 · Læse og stave"]
    n_saetning["Hvad er en sætning?"]:::rule
    n_punktum["Punktum og stort bogstav"]:::rule
    n_spoergsmaal_og_udraab["Spørgsmål og udråb"]:::rule
  end
  subgraph s2["2 · Ordets og sætningens dele"]
    n_navneord["Navneord"]:::rule
    n_udsagnsord["Udsagnsord"]:::rule
    n_tillaegsord["Tillægsord"]:::rule
    n_ordklasser["Ordklasser"]:::rule
    n_stedord["Stedord"]:::rule
    n_forholdsord["Forholdsord"]:::convention
    n_bindeord["Bindeord"]:::rule
    n_en_eller_et["En eller et"]:::convention
    n_navneords_boejning["Navneords bøjning"]:::rule
    n_tillaegsords_boejning["Tillægsords bøjning"]:::rule
    n_verbets_tider["Nutid og datid"]:::rule
    n_nutids_r["Nutids-r"]:::rule
    n_uregelmaessige_udsagnsord["Udsagnsord, der skifter vokal"]:::convention
    n_bydeform["Bydeform"]:::rule
    n_udsagnsled["Grundled og udsagnsled"]:::rule
    n_genstandsled["Genstandsled"]:::rule
    n_udsagnsleddets_plads["Udsagnsleddets faste plads"]:::rule
    n_ledsaetning["Hovedsætning og ledsætning"]:::rule
    n_komma["Komma"]:::rule
    n_direkte_tale["Direkte tale"]:::rule
  end
  subgraph s4["4 · Tolkning og argument"]
    n_aktiv_og_passiv["Aktiv og passiv"]:::rule
  end
  subgraph s5["5 · Sprog om sprog"]
    n_saetningens_trae["Sætningens træ"]:::rule
  end
  n_laese_ord["Læse ord"]:::ext
  n_ordets_dele["Stamme og endelse"]:::ext
  n_laese_ord --> n_saetning
  n_saetning --> n_punktum
  n_punktum --> n_spoergsmaal_og_udraab
  n_saetning --> n_navneord
  n_saetning --> n_udsagnsord
  n_navneord --> n_tillaegsord
  n_udsagnsord --> n_ordklasser
  n_tillaegsord --> n_ordklasser
  n_navneord --> n_stedord
  n_navneord --> n_forholdsord
  n_saetning --> n_bindeord
  n_navneord --> n_en_eller_et
  n_en_eller_et --> n_navneords_boejning
  n_ordets_dele --> n_navneords_boejning
  n_tillaegsord --> n_tillaegsords_boejning
  n_en_eller_et --> n_tillaegsords_boejning
  n_ordets_dele --> n_tillaegsords_boejning
  n_udsagnsord --> n_verbets_tider
  n_ordets_dele --> n_verbets_tider
  n_verbets_tider --> n_nutids_r
  n_verbets_tider --> n_uregelmaessige_udsagnsord
  n_udsagnsord --> n_bydeform
  n_ordets_dele --> n_bydeform
  n_navneord --> n_udsagnsled
  n_udsagnsord --> n_udsagnsled
  n_udsagnsled --> n_genstandsled
  n_udsagnsled --> n_udsagnsleddets_plads
  n_udsagnsleddets_plads --> n_ledsaetning
  n_bindeord --> n_ledsaetning
  n_ledsaetning --> n_komma
  n_punktum --> n_komma
  n_spoergsmaal_og_udraab --> n_direkte_tale
  n_genstandsled --> n_aktiv_og_passiv
  n_verbets_tider --> n_aktiv_og_passiv
  n_genstandsled --> n_saetningens_trae
  n_ledsaetning --> n_saetningens_trae
  n_forholdsord --> n_saetningens_trae
  classDef rule fill:#dbeafe,stroke:#1d4ed8,color:#111
  classDef convention fill:#fef3c7,stroke:#b45309,color:#111
  classDef evidence fill:#dcfce7,stroke:#15803d,color:#111
  classDef creation fill:#fce7f3,stroke:#be185d,color:#111
  classDef ext fill:#fff,stroke:#888,color:#111,stroke-dasharray:5 5
```

### Spor: Fortælling og tolkning

```mermaid
flowchart BT
  subgraph s0["0 · Lyd, ord og fortælling"]
    n_foerst_saa_til_sidst["Først, så, til sidst"]:::rule
    n_genfortaelle["Genfortælle"]:::evidence
    n_hvad_foeler_personen["Hvad føler personen?"]:::evidence
    n_hvad_vil_personen["Hvad vil personen?"]:::evidence
    n_regne_det_ud["Regne ud, hvad der ikke bliver sagt"]:::evidence
    n_virkelig_eller_opdigtet["Virkelig eller opdigtet"]:::evidence
    n_fortaelle["Fortælle"]:::creation
  end
  subgraph s1["1 · Læse og stave"]
    n_historiens_problem["Historiens problem"]:::evidence
    n_eventyr["Eventyr"]:::evidence
  end
  subgraph s2["2 · Ordets og sætningens dele"]
    n_sammenligninger["Stærk som en bjørn"]:::evidence
    n_rytme_i_digte["Rytme i digte"]:::rule
  end
  subgraph s3["3 · Tekst"]
    n_fortaelling_opbygning["Historiens form"]:::evidence
    n_tid_og_sted["Tid og sted"]:::evidence
    n_fortaeller["Hvem fortæller?"]:::rule
    n_sprogbilleder["Metafor"]:::evidence
  end
  subgraph s4["4 · Tolkning og argument"]
    n_synsvinkel["Synsvinkel"]:::evidence
    n_stemning["Stemning"]:::evidence
    n_tema["Hvad handler det egentlig om?"]:::evidence
    n_symboler["Symbol"]:::evidence
    n_laese_et_digt["Læse et digt"]:::evidence
    n_tolkning_med_belaeg["En tolkning med belæg"]:::evidence
    n_flere_tolkninger["To tolkninger af samme tekst"]:::evidence
  end
  subgraph s5["5 · Sprog om sprog"]
    n_fortaeller_der_snyder["En fortæller, man ikke kan stole på"]:::evidence
    n_litteraturhistorie["Teksten i sin tid"]:::evidence
    n_tekster_der_taler_sammen["Tekster, der taler sammen"]:::evidence
  end
  n_argument["Påstand og belæg"]:::ext
  n_begrunde["Sige hvorfor"]:::ext
  n_flertydige_ord["Ord med to betydninger"]:::ext
  n_laese_med_forstaaelse["Læse med forståelse"]:::ext
  n_laese_mellem_linjerne["Læse mellem linjerne"]:::ext
  n_lytte["Lytte efter"]:::ext
  n_modargument["Modargument"]:::ext
  n_ordbetydning["Hvad ord betyder"]:::ext
  n_ords_farve["Ords farve"]:::ext
  n_rim["Rim"]:::ext
  n_stavelser["Stavelser"]:::ext
  n_stedord["Stedord"]:::ext
  n_teksttyper["Teksttyper"]:::ext
  n_tillaegsord["Tillægsord"]:::ext
  n_foerst_saa_til_sidst --> n_genfortaelle
  n_lytte --> n_genfortaelle
  n_genfortaelle --> n_hvad_foeler_personen
  n_hvad_foeler_personen --> n_hvad_vil_personen
  n_genfortaelle --> n_regne_det_ud
  n_begrunde --> n_regne_det_ud
  n_genfortaelle --> n_virkelig_eller_opdigtet
  n_foerst_saa_til_sidst --> n_fortaelle
  n_hvad_vil_personen --> n_historiens_problem
  n_historiens_problem --> n_eventyr
  n_virkelig_eller_opdigtet --> n_eventyr
  n_ordbetydning --> n_sammenligninger
  n_tillaegsord --> n_sammenligninger
  n_rim --> n_rytme_i_digte
  n_stavelser --> n_rytme_i_digte
  n_historiens_problem --> n_fortaelling_opbygning
  n_laese_med_forstaaelse --> n_fortaelling_opbygning
  n_laese_mellem_linjerne --> n_tid_og_sted
  n_laese_med_forstaaelse --> n_fortaeller
  n_stedord --> n_fortaeller
  n_sammenligninger --> n_sprogbilleder
  n_flertydige_ord --> n_sprogbilleder
  n_laese_med_forstaaelse --> n_sprogbilleder
  n_fortaeller --> n_synsvinkel
  n_laese_mellem_linjerne --> n_synsvinkel
  n_ords_farve --> n_stemning
  n_tid_og_sted --> n_stemning
  n_fortaelling_opbygning --> n_tema
  n_laese_mellem_linjerne --> n_tema
  n_sprogbilleder --> n_symboler
  n_tema --> n_symboler
  n_rytme_i_digte --> n_laese_et_digt
  n_sprogbilleder --> n_laese_et_digt
  n_stemning --> n_laese_et_digt
  n_tema --> n_tolkning_med_belaeg
  n_argument --> n_tolkning_med_belaeg
  n_tolkning_med_belaeg --> n_flere_tolkninger
  n_modargument --> n_flere_tolkninger
  n_synsvinkel --> n_fortaeller_der_snyder
  n_flere_tolkninger --> n_fortaeller_der_snyder
  n_tolkning_med_belaeg --> n_litteraturhistorie
  n_tolkning_med_belaeg --> n_tekster_der_taler_sammen
  n_teksttyper --> n_tekster_der_taler_sammen
  classDef rule fill:#dbeafe,stroke:#1d4ed8,color:#111
  classDef convention fill:#fef3c7,stroke:#b45309,color:#111
  classDef evidence fill:#dcfce7,stroke:#15803d,color:#111
  classDef creation fill:#fce7f3,stroke:#be185d,color:#111
  classDef ext fill:#fff,stroke:#888,color:#111,stroke-dasharray:5 5
```

### Spor: Tekster

```mermaid
flowchart BT
  subgraph s2["2 · Ordets og sætningens dele"]
    n_beskrive["Beskrive en ting"]:::creation
  end
  subgraph s3["3 · Tekst"]
    n_finde_oplysninger["Finde oplysninger i en tekst"]:::evidence
    n_laese_mellem_linjerne["Læse mellem linjerne"]:::evidence
    n_afsnit["Afsnit"]:::evidence
    n_ord_der_binder_tekst["Ord, der binder teksten sammen"]:::rule
    n_kort_fortalt["Kort fortalt"]:::evidence
    n_teksttyper["Teksttyper"]:::evidence
    n_skrive_en_vejledning["Skrive en vejledning"]:::creation
    n_skrive_en_historie["Skrive en historie"]:::creation
    n_skrive_til_en_laeser["Skrive til en bestemt læser"]:::creation
    n_fagtekst["Skrive en fagtekst"]:::creation
    n_rette_sin_egen_tekst["Rette sin egen tekst"]:::creation
  end
  subgraph s4["4 · Tolkning og argument"]
    n_kildekritik["Kan man stole på det?"]:::evidence
    n_skrive_overbevisende["Skrive overbevisende"]:::creation
  end
  n_afsender_og_modtager["Afsender og modtager"]:::ext
  n_argument["Påstand og belæg"]:::ext
  n_bindeord["Bindeord"]:::ext
  n_bydeform["Bydeform"]:::ext
  n_foerst_saa_til_sidst["Først, så, til sidst"]:::ext
  n_fortaelling_opbygning["Historiens form"]:::ext
  n_komma["Komma"]:::ext
  n_laese_med_forstaaelse["Læse med forståelse"]:::ext
  n_modargument["Modargument"]:::ext
  n_ordbog["Slå op i ordbogen"]:::ext
  n_regne_det_ud["Regne ud, hvad der ikke bliver sagt"]:::ext
  n_skrive_en_saetning["Skrive en sætning"]:::ext
  n_soege_information["Søge information"]:::ext
  n_stedord["Stedord"]:::ext
  n_tillaegsord["Tillægsord"]:::ext
  n_virkelig_eller_opdigtet["Virkelig eller opdigtet"]:::ext
  n_skrive_en_saetning --> n_beskrive
  n_tillaegsord --> n_beskrive
  n_laese_med_forstaaelse --> n_finde_oplysninger
  n_laese_med_forstaaelse --> n_laese_mellem_linjerne
  n_regne_det_ud --> n_laese_mellem_linjerne
  n_laese_med_forstaaelse --> n_afsnit
  n_bindeord --> n_ord_der_binder_tekst
  n_stedord --> n_ord_der_binder_tekst
  n_afsnit --> n_ord_der_binder_tekst
  n_afsnit --> n_kort_fortalt
  n_finde_oplysninger --> n_kort_fortalt
  n_virkelig_eller_opdigtet --> n_teksttyper
  n_afsnit --> n_teksttyper
  n_beskrive --> n_skrive_en_vejledning
  n_bydeform --> n_skrive_en_vejledning
  n_foerst_saa_til_sidst --> n_skrive_en_vejledning
  n_skrive_en_saetning --> n_skrive_en_historie
  n_fortaelling_opbygning --> n_skrive_en_historie
  n_beskrive --> n_skrive_til_en_laeser
  n_afsender_og_modtager --> n_skrive_til_en_laeser
  n_ord_der_binder_tekst --> n_fagtekst
  n_skrive_til_en_laeser --> n_fagtekst
  n_fagtekst --> n_rette_sin_egen_tekst
  n_komma --> n_rette_sin_egen_tekst
  n_ordbog --> n_rette_sin_egen_tekst
  n_finde_oplysninger --> n_kildekritik
  n_afsender_og_modtager --> n_kildekritik
  n_argument --> n_kildekritik
  n_soege_information --> n_kildekritik
  n_fagtekst --> n_skrive_overbevisende
  n_modargument --> n_skrive_overbevisende
  classDef rule fill:#dbeafe,stroke:#1d4ed8,color:#111
  classDef convention fill:#fef3c7,stroke:#b45309,color:#111
  classDef evidence fill:#dcfce7,stroke:#15803d,color:#111
  classDef creation fill:#fce7f3,stroke:#be185d,color:#111
  classDef ext fill:#fff,stroke:#888,color:#111,stroke-dasharray:5 5
```

### Spor: Sprog i brug

```mermaid
flowchart BT
  subgraph s0["0 · Lyd, ord og fortælling"]
    n_begrunde["Sige hvorfor"]:::evidence
    n_lytte["Lytte efter"]:::evidence
    n_samtale["Samtale"]:::creation
  end
  subgraph s1["1 · Læse og stave"]
    n_hemmelig_kode["Hemmelig kode"]:::rule
    n_argument["Påstand og belæg"]:::evidence
    n_respons["Give respons"]:::creation
    n_soege_information["Søge information"]:::creation
    n_digitale_spor["Digitale spor"]:::convention
  end
  subgraph s2["2 · Ordets og sætningens dele"]
    n_ukendt_sprog["Knæk et ukendt sprog"]:::rule
    n_fremlaeggelse["Fremlægge"]:::creation
  end
  subgraph s3["3 · Tekst"]
    n_afsender_og_modtager["Afsender og modtager"]:::evidence
    n_norsk_og_svensk["Norsk og svensk"]:::rule
  end
  subgraph s4["4 · Tolkning og argument"]
    n_sige_et_mene_et_andet["Sige ét og mene noget andet"]:::evidence
    n_ironi["Ironi"]:::evidence
    n_argumentets_dele["Argumentets dele"]:::evidence
    n_modargument["Modargument"]:::evidence
    n_retorik["Overtalelse"]:::evidence
  end
  subgraph s5["5 · Sprog om sprog"]
    n_fejlslutninger["Fejlslutninger"]:::rule
    n_tekst_fra_en_maskine["Tekst fra en maskine"]:::evidence
    n_skriftsystemer["Andre måder at skrive på"]:::convention
    n_sprogfamilier["Sprogfamilier"]:::rule
    n_sproghistorie["Sprog ændrer sig"]:::evidence
    n_sprog_til_maskiner["Sprog til maskiner"]:::rule
  end
  n_fortaelle["Fortælle"]:::ext
  n_kildekritik["Kan man stole på det?"]:::ext
  n_laese_med_forstaaelse["Læse med forståelse"]:::ext
  n_laese_mellem_linjerne["Læse mellem linjerne"]:::ext
  n_laese_ord["Læse ord"]:::ext
  n_litteraturhistorie["Teksten i sin tid"]:::ext
  n_lyd_og_bogstav["Lyd og bogstav"]:::ext
  n_ordets_dele["Stamme og endelse"]:::ext
  n_ordfamilier["Ordfamilier"]:::ext
  n_ords_farve["Ords farve"]:::ext
  n_ords_historie["Ords historie"]:::ext
  n_overbegreber["Overbegreber"]:::ext
  n_saetningens_trae["Sætningens træ"]:::ext
  n_spoergsmaal_og_udraab["Spørgsmål og udråb"]:::ext
  n_stavelser["Stavelser"]:::ext
  n_lytte --> n_samtale
  n_lyd_og_bogstav --> n_hemmelig_kode
  n_begrunde --> n_argument
  n_samtale --> n_respons
  n_begrunde --> n_respons
  n_laese_ord --> n_soege_information
  n_overbegreber --> n_soege_information
  n_samtale --> n_digitale_spor
  n_ordets_dele --> n_ukendt_sprog
  n_fortaelle --> n_fremlaeggelse
  n_respons --> n_fremlaeggelse
  n_laese_med_forstaaelse --> n_afsender_og_modtager
  n_ordfamilier --> n_norsk_og_svensk
  n_laese_med_forstaaelse --> n_norsk_og_svensk
  n_spoergsmaal_og_udraab --> n_sige_et_mene_et_andet
  n_laese_mellem_linjerne --> n_sige_et_mene_et_andet
  n_sige_et_mene_et_andet --> n_ironi
  n_argument --> n_argumentets_dele
  n_argumentets_dele --> n_modargument
  n_argumentets_dele --> n_retorik
  n_ords_farve --> n_retorik
  n_afsender_og_modtager --> n_retorik
  n_argumentets_dele --> n_fejlslutninger
  n_kildekritik --> n_tekst_fra_en_maskine
  n_hemmelig_kode --> n_skriftsystemer
  n_ukendt_sprog --> n_skriftsystemer
  n_stavelser --> n_skriftsystemer
  n_norsk_og_svensk --> n_sprogfamilier
  n_ords_historie --> n_sprogfamilier
  n_ords_historie --> n_sproghistorie
  n_litteraturhistorie --> n_sproghistorie
  n_saetningens_trae --> n_sprog_til_maskiner
  classDef rule fill:#dbeafe,stroke:#1d4ed8,color:#111
  classDef convention fill:#fef3c7,stroke:#b45309,color:#111
  classDef evidence fill:#dcfce7,stroke:#15803d,color:#111
  classDef creation fill:#fce7f3,stroke:#be185d,color:#111
  classDef ext fill:#fff,stroke:#888,color:#111,stroke-dasharray:5 5
```

## Hvad forskningen siger

| Fund | Kilde | Betydning her |
|---|---|---|
| 235 danske børn legede med sprogets lyde i 8 måneder før skolen. Det hjalp deres læsning og stavning til og med 2. klasse. Mest flyttede det at kunne dele ord i lyde, og kun lidt at kunne rime | [Lundberg m.fl. 1988, resumé](https://www.readingrockets.org/resources/resource-library/effects-extensive-program-stimulating-phonological-awareness-preschool) | *Lydene i et ord* er et krav for *Læse ord*, og *Rim* er det ikke |
| Lydøvelser virker bedst sammen med bogstaver og med få slags øvelser ad gangen | [Reading Rockets om National Reading Panel](https://www.readingrockets.org/topics/phonological-and-phonemic-awareness/articles/phonemic-awareness-instruction) | Modulerne viser bogstaver fra starten |
| Bogstavkendskab og bevidsthed om lyde betyder mest sammen. Bogstaver øvet alene hjælper ikke meget | [Elbro i Lex](https://lex.dk/l%C3%A6seudvikling) | *Alfabetet* er kun det første skridt og ét modul. *Lyd og bogstav* og *Lydene i et ord* kommer lige efter, så bogstaverne ikke øves alene |
| Undervisning i stavning løfter også læsning (0,44). 53 studier i alt | [Graham og Santangelo 2014](https://acuresearchbank.acu.edu.au/item/8v7y9/does-spelling-instruction-make-students-better-spellers-readers-and-writers-a-meta-analytic-review) | Læse og skrive er ét spor |
| Danske børn læste ca. 75 % af kendte ord rigtigt i slutningen af 1. klasse. De fleste andre sprog lå over 95 %, engelsk på 34 % | [Seymour m.fl. 2003](https://sites.pitt.edu/~perfetti/PDF/Seymour.pdf) | Dansk skrift er svær at udlede af lyden. Derfor er der egne koncepter om bogstaver, der skifter lyd |
| Dansk stavning følger fire principper: lyd, slægtskab, tradition og oprindelse. Ingen af dem gælder altid | [Lex, retskrivning](https://lex.dk/retskrivning) | *Stave efter lyden*, *Ordfamilier*, *Stumme bogstaver*, *Låneord* |
| Lær de uregelmæssige småord ved at finde det bogstav, der ikke passer. Resten læses med lyde, ikke som et billede af hele ordet | [Reading Rockets om hyppige ord](https://www.readingrockets.org/topics/phonics-and-decoding/articles/new-model-teaching-high-frequency-words) | *Små ord, du møder hele tiden* viser, hvilket bogstav man skal huske |
| Tidlig dansk skrift svarede nok ret nøje til udtalen. Siden ændrede udtalen sig, og skriften søgte tilbage til en ældre norm | [Lex, det danske sprogs historie](https://lex.dk/det_danske_sprogs_historie) | Svaret på modulets spørgsmål: *Hvorfor lyder nogle ord ikke, som de skrives?* |
| At kunne stave ud fra nabolydene er en selvstændig del af at kunne stave (104 børn, 4.-6. klasse) | [Juul 2005](https://www.cambridge.org/core/product/6B201A7D519F86DBB49FA45AEFF665B6) | *Bogstaver, der skifter lyd* og *Dobbelt konsonant* |
| Grammatisk stavning var først næsten på plads i den ældste af fire grupper mellem 10 og 17 år | [Juul og Elbro 2004](https://link.springer.com/article/10.1007/s11145-004-2109-7) | Nutids-r og lignende er svært. Det er ikke sjusk |
| Undervisning i ordets dele hjælper læsning (0,27) og stavning (0,38). 28 engelske studier, lav sikkerhed | [Metaanalyse 2024](https://link.springer.com/article/10.1007/s10648-024-09953-3) | Sporet *Ord* er stort og bygger på *Sammensatte ord* |
| Ti lektioner i grammatik gjorde ikke 6-7-åriges historier bedre (1.246 elever) | [Wyse m.fl. 2025](https://discovery.ucl.ac.uk/id/eprint/10219086/1/Wyse%20et%20al%20JoWR%202025.pdf) | Grammatik er med, fordi systemet er spændende i sig selv. Den er ikke et krav for at skrive historier |
| Samtale om tekster kan løfte forståelsen, men få metoder løftede kritisk tænkning | [Murphy m.fl. 2009](https://scispace.com/pdf/examining-the-effects-of-classroom-discussion-on-students-fscydd5a5d.pdf) | De øverste koncepter har bedst af en at tale med. Det kan app'en ikke erstatte |

Jeg fandt ikke forskning, der tester netop denne rækkefølge. Artiklerne er læst helt eller delvist gennem et værktøj, der sammenfatter siden, så tjek tallene i kilden, før de bruges til andet.

**Skolens mål:** [Fælles Mål](https://www.uvm.dk/-/media/filer/uvm/udd/folke/pdf24/maj/240513-faellesmaal-dansk.pdf) og [fagplanen fra juni 2026](https://uvm.dk/media/ucdft3ul/260624-fagplan-for-dansk-juni-2026.pdf) indgår, men sætter ikke grænsen. Trin 5 og koncepter som *Knæk et ukendt sprog*, *Sætningens træ* og *Fejlslutninger* går videre, end de gør.

## Forbehold

- Kanterne og slagsen af svar er min faglige vurdering. De er ikke prøvet på børn.
- Flydende læsning og et stort ordforråd er ikke koncepter her. De kommer af at læse meget, ikke af 5 rigtige.
- Fagplanens område *Fællesskab og identitet* er ikke med som koncept, fordi det handler om holdninger og eget liv.
- Rækkefølgen i *Læse og skrive* er for begyndere. Læser barnet lidt i forvejen, så sæt startniveauet på Forældresiden, så det ikke begynder for lavt.
