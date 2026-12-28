# Kortet over alle fag

1213 koncepter i 20 fag, 2122 krav og 281 løse forbindelser. Kilderne er `matematik.ttl` og filerne i `curriculum/`. Dansk er forklaret i `07-sprog.md` og de første 114 koncepter i matematik i `04-matematik.md`.

**Målet er fri læring.** Skolens mål er med, men de er ikke grænsen: 219 koncepter ligger uden for dem. Et koncept på kortet er et sted, man kan gå hen, ikke et færdigt modul. Første version har indhold til de 13 koncepter i `03-foerste-version.md` og til læsesporet i dansk.

## Helheden

| Familie | Fag | Koncepter | Uden for skolens mål | Låner mest fra |
|---|---|---|---|---|
| Sprog | Dansk | 121 | 0 | – |
| Sprog | Engelsk | 48 | 2 | Dansk, Matematik, Geografi |
| Sprog | Tysk | 34 | 3 | Dansk, Matematik, Geografi |
| Sprog | Fransk | 31 | 2 | Dansk, Matematik, Geografi |
| Matematik | Matematik | 185 | 63 | Fysik |
| Naturen | Fysik | 130 | 22 | Matematik, Kemi, Dansk |
| Naturen | Kemi | 58 | 8 | Fysik, Matematik, Biologi |
| Naturen | Biologi | 92 | 13 | Matematik, Fysik, Kemi |
| Naturen | Geografi | 74 | 7 | Fysik, Matematik, Biologi |
| Naturen | Teknologi | 61 | 13 | Matematik, Fysik, Dansk |
| Mennesker | Historie | 74 | 12 | Geografi, Filosofi, Samfund |
| Mennesker | Samfund | 52 | 5 | Matematik, Geografi, Filosofi |
| Mennesker | Filosofi | 36 | 17 | Dansk, Matematik, Biologi |
| Mennesker | Hjernen og sindet | 27 | 23 | Biologi, Matematik, Fysik |
| Mennesker | Religion | 33 | 5 | Filosofi, Historie, Samfund |
| Hænder og krop | Musik | 35 | 9 | Matematik, Fysik, Dansk |
| Hænder og krop | Billedkunst | 32 | 3 | Matematik, Dansk, Fysik |
| Hænder og krop | Håndværk og design | 30 | 5 | Matematik, Fysik, Teknologi |
| Hænder og krop | Madkundskab | 29 | 6 | Biologi, Matematik, Kemi |
| Hænder og krop | Idræt | 35 | 1 | Fysik, Biologi, Hjernen og sindet |

## Sådan står fagene på hinanden

460 krav går på tværs af fag. De 16 stærkeste forbindelser er vist. Tallet er antal krav.

```mermaid
flowchart BT
  Matematik["Matematik"]
  Fysik["Fysik"]
  Teknologi["Teknologi"]
  Sprog["Dansk"]
  Engelsk["Engelsk"]
  Geografi["Geografi"]
  Kemi["Kemi"]
  Samfund["Samfund"]
  Tysk["Tysk"]
  Fransk["Fransk"]
  Biologi["Biologi"]
  Musik["Musik"]
  Psykologi["Hjernen og sindet"]
  Matematik -->|53| Fysik
  Matematik -->|21| Teknologi
  Sprog -->|19| Engelsk
  Fysik -->|14| Geografi
  Fysik -->|15| Kemi
  Matematik -->|14| Samfund
  Matematik -->|14| Geografi
  Sprog -->|12| Tysk
  Matematik -->|10| Kemi
  Sprog -->|11| Fransk
  Matematik -->|9| Biologi
  Fysik -->|8| Biologi
  Fysik -->|8| Teknologi
  Matematik -->|7| Musik
  Biologi -->|6| Psykologi
  Fysik -->|6| Musik
```

Matematik og fysik bærer flest krav. Sporet *Læse og skrive* i dansk ligger under alle fag på kortet, men spærrer ikke, så det tæller ikke med her. Vejen til banker i samfundsfag går fx gennem procent og rente.

## Modellen: krav og sammenhæng

| Relation | Betydning | Virkning |
|---|---|---|
| `f:requires` | Kan ikke forstås uden | Tæller i dybde og vejen til et mål |
| `f:related` | Hænger sammen, men er ikke et krav | Et sidespor at gå på opdagelse i. Ændrer aldrig, hvad der er åbent |

Forskellen svarer til en hård kontrakt over for et link. I matematik er næsten alt krav. I historie hænger meget sammen uden at være det. Uden den løse forbindelse krævede *Den kolde krig* kernefysik.

```turtle
f:kold-krig a f:Concept ; f:label "Den kolde krig"@da ; f:subject f:Historie ;
  f:strand f:historie-strand-verden ; f:stage f:historie-stage-5 ; f:gradeBand 9 ;
  f:requires f:anden-verdenskrig ;
  f:related f:russisk-revolution, f:fission ;
  f:goal "Jeg kan forklare en krig, hvor de to store aldrig skød på hinanden"@da .
```

- `f:gradeBand` mangler, når konceptet ligger uden for skolens mål. Den er kun metadata til far.
- `f:family` på faget samler fagene på verdenskortet.
- App'en viser endnu ikke `f:related`, `f:family` eller manglen på klassetrin.

## Aldersgrænse på tunge emner

`f:minAge` skjuler et koncept helt for yngre børn. Den gælder kun tunge emner, aldrig svært stof, og har intet med klassetrin at gøre. Alt, der kræver et skjult koncept, bliver også skjult. 17 af 1213 koncepter er berørt.

| Koncept | Fag | Fra alder | Hvorfor | Skjuler også |
|---|---|---|---|---|
| Prævention og sygdomme | Biologi | 13 | Skolens læseplan lægger prævention og sexsygdomme på 7.-9. klassetrin | – |
| Holocaust og redningen i 1943 | Historie | 12 | Det amerikanske Holocaustmuseum anbefaler fra 6. klassetrin | – |
| Kræft | Biologi | 10 | Skøn: En alvorlig sygdom, som kan ramme nogen, de kender | – |
| Nikotin, alkohol og hjernen | Biologi | 10 | Skolens læseplan lægger rygning og alkohol på 4.-6. klassetrin | – |
| Pubertet | Biologi | 10 | Skolens læseplan lægger pubertet på 4.-6. klassetrin | – |
| Første Verdenskrig | Historie | 10 | Skøn: Krig og død i stor skala | Hvordan demokratier dør, Danmark besat, FN's menneskerettigheder, Den kolde krig, Murens fald |
| Anden Verdenskrig | Historie | 10 | Skøn: Krig og død i stor skala | – |
| 11. september 2001 | Historie | 10 | Skøn: Terror, og der findes voldsomme billeder | – |
| Hekseprocesserne | Historie | 10 | Skøn: Uskyldige mennesker bliver dømt og brændt | – |
| Slavehandlen og dens ophør | Historie | 10 | Skøn: Vold og umenneskelig behandling | Kampen for lige rettigheder |
| Hvorfor adlyder mennesker? | Hjernen og sindet | 10 | Skøn: Forsøget handler om at gøre andre ondt på ordre | – |

Kilder: [Læseplan for sundheds- og seksualundervisning](https://emu.dk/sites/default/files/2021-06/gsk_læseplan_ssf.pdf) og [Holocaustmuseet om alder](https://www.ushmm.org/teach/fundamentals-teaching-holocaust/age-appropriateness). 4. klassetrin er regnet som 10 år, 6. som 12 og 7. som 13. Hvor der står *skøn*, bygger alderen ikke på en kilde. Red Barnet skriver dog, at voldsomme beretninger [kan gøre børn på 6-7 år utrygge](https://www.kk.dk/sites/default/files/2023-06/Gode%20r%C3%A5d%20fra%20Red%20Barnet.pdf).

**Bevidst uden grænse:**

- *Grænser og samtykke* og *Børns rettigheder*, fordi de beskytter børn.
- *Hvordan nyt liv opstår* og *Fra æg til barn*, fordi de handler om, hvordan dyr og mennesker får unger.
- *Liv og død*, *Den sorte død* og *Når sygdom breder sig*, fordi børn selv spørger, og målet er roligt.

**Krav lavet om til løse forbindelser**, så lette emner ikke bliver skjult: *Kapløbet til Månen* kræver ikke *Den kolde krig*, *Genforeningen* kræver ikke *Første Verdenskrig*, og *Hormoner* kræver ikke *Pubertet*.

## Trin og spor

Et koncept kræver aldrig noget fra et højere trin i samme fag.

| Fag | Trin, nedefra | Spor |
|---|---|---|
| Engelsk | Alfabet → Lyde → Ord → Faste sætninger → Bygge sætninger → Fortælle → Nuancer → Sprog i brug | Ord og lyde, Sådan er sproget bygget, Tale og lytte, Læse og skrive, Engelsk i verden |
| Tysk | Alfabet → Lyde → Ord → Faste sætninger → Bygge sætninger → Fortælle → Nuancer → Sprog i brug | Ord og lyde, Sådan er sproget bygget, Tale og lytte, Læse og skrive, Lande, der taler tysk |
| Fransk | Alfabet → Lyde → Ord → Faste sætninger → Bygge sætninger → Fortælle → Nuancer → Sprog i brug | Ord og lyde, Sådan er sproget bygget, Tale og lytte, Læse og skrive, Lande, der taler fransk |
| Fysik | Opdage → Måle og forudsige → Sammenhænge → Love → Det usynlige → Store systemer | Kræfter og maskiner, Stof og varme, Energi og elektricitet, Lyd, lys og stråling, Rummet, Undersøge |
| Kemi | Materialer → Blande og skille → Partikler → Atomer og grundstoffer → Reaktioner → Kemi i verden | Stoffer og materialer, Atomer og bindinger, Reaktioner, Kemi i verden |
| Biologi | Se og sortere → Organismer → Samspil → Celler og stofskifte → Arv og udvikling → Liv i forandring | Natur og økosystemer, Kroppen, Celler og små organismer, Arv og evolution, Sundhed |
| Geografi | Stedet, hvor jeg er → Kort og vejr → Jordens mønstre → Kræfter og processer → Mennesker og ressourcer → Verden hænger sammen | Kort og steder, Jorden og landskaber, Vejr og klima, Mennesker og byer, Verden hænger sammen |
| Teknologi | Trin og regler → De første programmer → Styring → Data og maskiner → Netværk og design → Teknologi og samfund | Algoritmer og kode, Data, Computere og robotter, Opfinde og designe, Teknologi og mennesker |
| Historie | Før og nu → Spor og tidslinje → De første riger → Middelalder og nye verdener → Enevælde og oplysning → Den moderne verden | Tid og spor, Sådan levede man, Magt og frihed, Ud i verden, Ideer og opfindelser |
| Samfund | Sammen → Samfundets dele → Systemer → Sammenhænge → Verden og fremtiden | Politik, Regler og rettigheder, Penge og økonomi, Fællesskab, Undersøge samfundet |
| Filosofi | Undre sig → Tænke sammen → Tænke skarpt → Store tanker → De svære spørgsmål | Tænke klart, Hvad kan vi vide?, Hvad er virkeligt?, Hvad er rigtigt?, At være menneske |
| Hjernen og sindet | Mærke efter → Tricks og vaner → Sådan virker sindet → Undersøge sindet | Følelser, Huske og lære, Opfatte verden, Sammen med andre, Undersøge mennesker |
| Religion | Fortællinger og fester → Mennesker, der fortæller → Religioner → Sammenligne → Religion i dag | Fortællinger, Kristendom, Verdens religioner, Ritualer og symboler, Tro, tvivl og livssyn |
| Musik | Mærke musikken → Lege med lyd → Spille sammen → Sådan virker det → Komponere → Lyd som materiale | Puls og rytme, Toner og klang, Synge og spille, Lave musik, Lytte og forstå |
| Billedkunst | Se og prøve → Grundgreb → Virkemidler → Rum og idé → Kunst i verden | Tegne, Farve og maleri, Form og rum, Forstå billeder, Foto, film og digitalt |
| Håndværk og design | Prøve materialer → Grundteknikker → Samle → Designe → Mester | Træ, Tekstil, Metal og andre materialer, Tegne og konstruere, Ting og mennesker |
| Madkundskab | I køkkenet → Grundteknikker → Teknik og forståelse → Undersøge → Skabe | Lave mad, Smag og sanser, Hvorfor virker det?, Krop og klode, Mad og mennesker |
| Idræt | Grundbevægelser → Sammensatte bevægelser → Spille og skabe → Forstå → Undersøge og skabe | Kroppen i bevægelse, Bold og spil, Dans og udtryk, Ude, inde og i vand, Regler og fællesskab |

## Eksempler uden for skolens mål

| Fag | Koncepter |
|---|---|
| Engelsk | Ordenes rejse, Shakespeare |
| Tysk | Verdens længste ord, Brødrene Grimm, Dansk, tysk og engelsk er fætre |
| Fransk | Den lille prins, Latins børn |
| Matematik | Dominobeviset, Hilberts hotel, En halv plus en kvart plus, Større end uendelig, Symmetriens regning, Et tal, der ganget med sig selv giver minus 1 |
| Fysik | Tiden går ikke lige hurtigt, Sorte huller, Tyngdekraft som krumt rum, Bølge og partikel på én gang, Mindre end atomet, Superledere |
| Kemi | Jagten på grundstofferne, Diamant og grafit, Reaktioner begge veje, Fyrværkeri, Materialer, der husker, Vi er lavet af stjerner |
| Biologi | Hjernens dele, Tekniske idéer fra naturen, Når sygdom breder sig, De store udryddelser, Hvordan begyndte livet?, Læse et helt genom |
| Geografi | Huler, grotter og havgrave, Verdens yderste steder, Orkaner og tornadoer, Alle verdenskort lyver, Vulkaner på andre planeter, Hvorfor ligger magten der? |
| Teknologi | Gøre filer mindre, Koder, der retter sig selv, Knække en kode, Hvad kan en computer ikke?, Neurale netværk, Kvantecomputere |
| Historie | Silkevejen og andre ruter, Borge og belejring, Mongolerne, Den sorte død, Kapløbet til Månen, Hvad nu, hvis? |
| Samfund | Når penge taber værdi, Aktier og bobler, Græsmarken, der blev spist op, Findes et perfekt valg?, Byg dit eget land |
| Filosofi | Krop og bevidsthed, Har vi fri vilje?, Kan maskiner tænke?, Hvad skylder vi dyrene?, Hvorfor er der noget og ikke ingenting?, Kan man tænke uden ord? |
| Hjernen og sindet | Hvorfor gider jeg?, Hjernen ændrer sig, Hvorfor adlyder mennesker?, Reklamens tricks, Født sådan eller blevet sådan?, Hvad er bevidsthed? |
| Religion | Odin, Thor og Loke, Zeus og de andre, Ånder i naturen, Kan man bevise Gud?, Nye religioner |
| Musik | Kvintcirklen, Kanon og fuga, Lyd fra bunden, Programmere musik, Hvorfor er klaveret lidt falsk?, Andre skalaer |
| Billedkunst | Mønstre uden ende, Billeder uden ting, Umulige billeder |
| Håndværk og design | Knob, Ting, der bevæger sig, Lodde, Automaten, Laserskærer og 3D-printer |
| Madkundskab | Få olie og vand til at blive venner, Hvorfor smager skorpen bedst?, Når ægget stivner, Mad, der lever, Krydderier, der ændrede verden, Fremtidens mad |
| Idræt | Kroppen som maskine |

## Valg og begrundelser

| Valg | Hvorfor |
|---|---|
| Stof og gasser kommer før partikler, og partikler før atomer | Følger [en gennemgang af forskning i stofbegrebet](https://pubs.rsc.org/en/content/articlehtml/2023/rp/d3rp00047h). Forskerne er dog ikke enige om én rækkefølge |
| Atomer kræver partikler, men ikke rene stoffer | Man kan forstå, at en partikel er bygget af atomer, uden først at kunne skille blandinger ad. *Rene stoffer* og *Modeller af virkeligheden* er stadig beslægtede |
| Atomer viser kerne, protoner, neutroner og elektroner fra starten og kræver derfor statisk elektricitet. Molekyler kræver elektronskaller | Så skal ingen lære en kugle uden indhold først og rette den bagefter, og et atoms arme er dets tomme pladser. Molekyler får klassetrin 9, fordi skallerne har det |
| Naturlig udvælgelse kræver ikke gener | Børn på 5-8 år har [lært idéen gennem en billedbog](https://www.bu.edu/cdl/files/2013/11/Kelemen_et_al_NatSelectionStory.pdf) |
| Historie begynder med *før og nu*, ikke med årstal | Årstal giver [først sent mening for børn](https://discovery.ucl.ac.uk/10073615/1/s13.pdf) |
| Bankens rolle ligger højere end køb og salg | Børn forstår [fortjeneste før bankens rolle](https://link.springer.com/10.1007/s10212-022-00619-8) |
| Kode begynder uden skærm med trin i rækkefølge | Følger [læringsforløb for datalogisk tænkning](https://par.nsf.gov/servlets/purl/10178448) |
| Puls og sang kommer før noder | [Pædagogisk anbefaling](https://pressbooks.pub/vasil/chapter/chapter-4-how-do-children-learn-music/), ikke et forsøgsresultat |
| Filosofi og psykologi er egne fag | Til glæde for tanken. Et [stort forsøg med filosofi i skolen](https://www.nfer.ac.uk/publications/evaluation-of-philosophy-for-children-an-effectiveness-trial/) fandt ingen effekt på læsning og matematik |
| Både tysk og fransk er med | Børnene kan vælge selv |
| Logik, spil og uendelighed er med i matematik | Går igen hos [Johns Hopkins CTY](https://cty.jhu.edu/cty-experience/courses?page=2) og [Davidson Institute](https://www.davidsongifted.org/gifted-blog/developing-math-talent-in-very-young-kids/) |

Skolens del bygger på [Fælles Mål](https://uvm.dk/grundskole/folkeskolen/fag-og-indhold/fag-emner-og-tvaergaaende-temaer/faelles-maal/faelles-maal-for-folkeskolens-fag/obligatoriske-fag/) og [udkastene til nye fagplaner fra juni 2026](https://uvm.dk/grundskole/folkeskolen/lovgivning-og-politiske-aftaler/politiske-aftaler/folkeskolens-kvalitetsprogram/fagfornyelsen/udkast-til-folkeskolens-fagplaner/). Fagplanerne [er ikke endelige og afløser Fælles Mål fra 2027/28](https://lex.dk/folkeskolens_fagfornyelse).

## Forbehold

- Kravene er fagligt begrundede, men ikke afprøvet på børn. Ret dem, når et barn sidder fast et uventet sted.
- Fagplaner og Fælles Mål er læst i uddrag. Dækningen er ikke kontrolleret punkt for punkt, bortset fra de 30 punkter i historiekanonen.
- Klassetrin er et skøn for hvert koncept. Det er *uden for skolens mål* også.
- For idræt, håndværk og billedkunst er der ikke fundet god forskning i rækkefølgen. Den bygger på almindelig praksis. For motorik er forskningen [ikke entydig](https://pmc.ncbi.nlm.nih.gov/articles/PMC7697076).
- Aldersgrænserne er et forslag. Ret tallet i filen, hvis det ikke passer.
