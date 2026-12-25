# Arbejdsliste frem mod 1.0

Skrevet af `tools/worklist.py` ud fra graferne. Ret ikke filen i hånden: et emne er færdigt, når det har et modul, og så kommer det selv af listen.

## Helheden

| | Emner |
|---|---|
| På kortet | 1199 |
| Har et modul | 78 |
| Mangler til 1.0 | 266 |
| Venter til efter 1.0 | 855 |

```mermaid
flowchart LR
  A["Bølge 1: alle krav er bygget<br/>123 emner"]
  B["Bølge 2: står på bølge 1<br/>107 emner"]
  C["Bølge 3: står på bølge 2<br/>36 emner"]
  P["Platform: P1, P2, P3"]
  V(("1.0"))
  A --> B --> C --> V
  P --> B
  P --> C
```

## Forslag: hvad 1.0 er

Grænsen er foreslået og afventer redaktøren. Et emne er med i 1.0, når det opfylder mindst én af de to regler. Alt under det i grafen følger med.

| Regel | Hvorfor | Mangler |
|---|---|---|
| Et mål bruger emnet | Vælger et barn racerkører eller dyrlæge, må vejen ikke ende i et tomt emne | 202 |
| Emnet ligger på fagets første trin | Alle 20 fag kan åbnes og har noget i | 109 |
| Mindst én af dem | | 266 |

Ny matematik skal også indgå i en kobling (K6). Koblingerne kommer oveni og er ikke talt med.

## Mål: hvor langt er vejen?

| Mål | Emner på vejen | Mangler |
|---|---|---|
| Opfinder | 44 | 5 |
| Spiludvikler | 50 | 23 |
| Brandmand | 63 | 24 |
| Racerkører | 59 | 28 |
| Pilot | 72 | 30 |
| Skiskytte | 46 | 30 |
| Dyrlæge | 61 | 34 |
| Astronaut | 76 | 38 |
| Forfatter | 54 | 41 |
| Jægersoldat | 67 | 42 |

## Platformen først

| # | Hvad | Uden det |
|---|---|---|
| P1 | **Prøvet.** App'en tæller *prøvet* efter 5 færdige forsøg (beslutning 29), og emner uden facit kan mærkes i alle fag | Venter B8, B9, B10, B11, C2, C3, C4 |
| P2 | **Belæg i en tekst.** En svarform, hvor barnet peger på den linje, der viser svaret | Venter B8, C2 |
| P3 | **Stemmer til fremmedsprog.** Oplæsning på engelsk, tysk og fransk. Den danske stemme kan kun dansk | Venter C3, C4 |

## Pakkerne

Pakker i samme bølge kan bygges samtidig. Emnerne i en pakke står i den rækkefølge, de skal bygges. ° er med på grund af fagets første trin og bruges ikke af et mål.

### Bølge 1: alle krav er bygget

| Pakke | Emner | Står på |
|---|---|---|
| **A1 Figurer og rum** (7) | Plane figurer, Rumlige figurer, Samle former °, Vinkler, Parallelle og vinkelrette linjer, Areal med tern, Rumfang af kasser | - |
| **A2 Brøker, decimaltal og store stykker** (8) | Plus og minus med store tal, Brøker, Gange og dele store tal, Decimaltal, Forlænge og forkorte, Gange og dele med brøker, Procent, Regne med decimaltal | - |
| **A3 Spil, chance og data** (9) | Chance, Riddere og løgnere °, Placering i gitter, Vind hver gang, Labyrinter °, Tabeller og søjlediagrammer, Tænke flere træk frem, Chanceforsøg, Tælle kombinationer | - |
| **A4 Mønstre, negative tal og bogstaver** (8) | Mønstre, Talfølger, Bytte om og samle, Negative tal, Regne med negative tal, Variable, Udtryk med variable, Formler | - |
| **A5 Kræfter og rummet** (9) | Gnidning, Ting falder ned, Dag og nat, Måle kræfter, Solsystemet, Kræfter i ligevægt, Masse og tyngdekraft, Hvorfor flyver et fly?, Hvorfor planeter bliver i deres bane | - |
| **A6 Energi, strøm og magneter** (8) | Hvad er energi?, Ledere og isolatorer, Magneter, Energiformer, Kompasset, Serie og parallel, Strøm og spænding, Varme flytter sig | - |
| **A7 Materialer, blandinger og ild** (9) | Hvad er det lavet af?, Opløse, Blandinger, Materialers egenskaber, Ild, Skille blandinger ad, Rene stoffer, Nyt stof eller samme stof?, Intet forsvinder | - |
| **A8 Kroppen** (10) | Kroppens dele, Hjertet og blodet, Skelettet, Vask hænder, Vejrtrækning, Bakterier, virus og svampe, Muskler og led, Rent køkken °, Kondition og motion, Udholdenhed | - |
| **A9 Dyr, planter og arv** (10) | Levesteder, Naturen året rundt °, Plantens dele °, Fødekæder, Ingen er helt ens, Livets gang, Hvordan nyt liv opstår, Tilpasning, Unger ligner deres forældre, Naturlig udvælgelse | - |
| **A10 Programmer og opfindelser** (10) | En opskrift i trin, Et spørgsmål, man kan undersøge, Hvad er teknologi?, Et problem, der er værd at løse, Ind og ud, Rækkefølgen betyder noget, Åbne, lukke, dreje °, Finde fejlen, Hvis, så, Prototyper | - |
| **A11 Ord og deres betydning** (9) | Først, så, til sidst, Hvad ord betyder, Rim °, Stavelser °, Alfabetisk orden, Ord med to betydninger °, Overbegreber, Synonymer og modsætninger °, Slå op i ordbogen | - |
| **A12 Sætninger og tegn** (11) | Hvad er en sætning?, Bindeord, Navneord, Punktum og stort bogstav, Udsagnsord, Grundled og udsagnsled, Stedord, Tillægsord, Udsagnsleddets faste plads, Hovedsætning og ledsætning, Komma | - |
| **A13 Kort og steder** (6) | By og land °, Hvor kommer det fra? °, Set oppefra, Kortets tegn, Sten og jord °, Højdekurver | - |
| **A14 Før i tiden og store fortællinger** (9) | Fortællinger om Jesus °, Før og nu °, Hellige steder °, Hvordan begyndte verden? °, Hvorfor fejrer vi det? °, Odin, Thor og Loke °, At være barn før °, Hvad fortæller en ting? °, Min families historie ° | - |

### Bølge 2: står på bølge 1

| Pakke | Emner | Står på |
|---|---|---|
| **B1 Grafer og acceleration** (7) | Koordinatsystemet, Grafer, Grafer over bevægelse, Funktioner, Ligefrem proportionalitet, Lineære funktioner, Acceleration | A3, A4 |
| **B2 Måle, målestok og sandsynlighed** (6) | Måle vinkler, Udfald og sandsynlighed, Omregne enheder, Sammensat sandsynlighed, Målestoksforhold, Afstande på kort | A1, A2, A3, A13 |
| **B3 Tryk, vejr og differentiale** (8) | Vejret i dag, Måle vejret, Tryk, Hvorfor det blæser, Snekke, kegle og tandstang, Differentialet, Hydraulik, Lufttryk og fronter | A1, A3, A5, A6 |
| **B4 Kemiens sprog og batterier** (10) | Grundstoffer, Det periodiske system, Ioner, Kemiens alfabet, Salte, Reaktionsskemaer, Forbrænding, Rust og redox, Batteri, Elektrolyse | A4, A6, A7 |
| **B5 Celler og gener** (8) | Se det meget små, Cellen, Celledeling, Immunforsvaret, DNA, Gener, Kønsceller, Mutationer | A8, A9 |
| **B6 Sanser, følelser og hukommelse** (12) | Følelsernes navne, Hvad ved de andre? °, Følelser i kroppen, Hvor meget kan jeg huske?, Sanserne, De fem smage °, Hvordan øver man bedst?, Når følelsen er for stor, Synsbedrag, Opmærksomhed, Sanser, vi ikke har, Hvorfor gør dyr sådan? | A8, A9 |
| **B7 Løkker, koder, køkken og værksted** (9) | Sikkert værksted °, Skære sikkert °, Stærkt papir °, Flette og knytte °, Følge en opskrift °, Hemmelige koder, Mærke materialer °, Gentagelser, Variable i kode | A4, A7, A10 |
| **B8 Forstå en historie** (14) | Lytte efter, Sige hvorfor, Genfortælle, Påstand og belæg, Hvad føler personen?, Regne ud, hvad der ikke bliver sagt, Virkelig eller opdigtet °, Hvad vil personen?, Historiens problem, Læse med forståelse, Historiens form, Hvem fortæller?, Læse mellem linjerne, Synsvinkel | P1, P2, A11, A12 |
| **B9 Bolde, balance og vand** (12) | Balancere, Flyde eller synke, Kaste og gribe, Løbe, hoppe og lande, Rulle, klatre og hænge °, Tryg i vand, Drible, Sparke og ramme, Svømme, Aflevere i fart, Finde det frie rum, Taktik | P1, A3 |
| **B10 Billeder og lyd** (10) | Farver °, Hvad ser du? °, Klippe og sætte sammen °, Lyd er noget, der ryster °, Modellere °, Puls °, Streger °, Hvem spiller? °, Høj og dyb °, Kraftig og svag ° | P1 |
| **B11 Fair, regler og store spørgsmål** (11) | Er det fair? °, Godt og ondt °, Hvem gør hvad i byen? °, Mine fællesskaber °, Spørgsmål uden facit °, Drømmer jeg? °, Liv og død °, Regler og love °, Aftale en leg °, Bytte og penge °, Børns rettigheder ° | P1 |

### Bølge 3: står på bølge 2

| Pakke | Emner | Står på |
|---|---|---|
| **C1 Arv og evolution** (3) | Krydsningsskemaer, Evolution med gener, Resistente bakterier | A9, B2, B5 |
| **C2 Skrive og undersøge kilder** (15) | Fortælle °, Samtale, Bestemme sammen °, Søge information, Skrive en sætning, Afsender og modtager, Afsnit, Beskrive en ting, Finde oplysninger i en tekst, Kan man stole på det?, Ord, der binder teksten sammen, Skrive en historie, Skrive til en bestemt læser, Skrive en fagtekst, Rette sin egen tekst | P1, P2, A11, A12, B8 |
| **C3 Engelsk** (11) | Engelsk omkring mig, Hello!, Sange og rim °, Tal, farver og dyr, Please and thank you, This is me, Hvem gør hvad, Where is it?, He runs, Do you like it?, Holde samtalen i gang | P1, P3, A12, B8 |
| **C4 Fransk, tysk og sang** (7) | Fransk, du allerede kan °, Ord, der ligner °, Bonjour! °, Hallo! °, Synge sammen °, Lyde i næsen °, Tyske lyde ° | P1, P3, B8 |

## Alt, der mangler, fag for fag

**Fed** er med i 1.0. Resten venter.

| Fag | På kortet | Har modul | Mangler til 1.0 | Venter |
|---|---|---|---|---|
| Billedkunst | 31 | 0 | 5 | 26 |
| Biologi | 92 | 2 | 32 | 58 |
| Dansk | 120 | 8 | 48 | 64 |
| Engelsk | 47 | 0 | 11 | 36 |
| Filosofi | 36 | 0 | 5 | 31 |
| Fransk | 30 | 0 | 3 | 27 |
| Fysik | 129 | 22 | 26 | 81 |
| Geografi | 72 | 0 | 11 | 61 |
| Historie | 73 | 0 | 4 | 69 |
| Hjernen og sindet | 27 | 0 | 8 | 19 |
| Håndværk og design | 30 | 0 | 4 | 26 |
| Idræt | 35 | 0 | 13 | 22 |
| Kemi | 58 | 6 | 19 | 33 |
| Madkundskab | 29 | 0 | 4 | 25 |
| Matematik | 177 | 40 | 42 | 95 |
| Musik | 35 | 0 | 5 | 30 |
| Religion | 33 | 0 | 5 | 28 |
| Samfund | 52 | 0 | 6 | 46 |
| Teknologi | 60 | 0 | 12 | 48 |
| Tysk | 33 | 0 | 3 | 30 |

### Billedkunst

- *Se og prøve:* **Farver**, **Hvad ser du?**, **Klippe og sætte sammen**, **Modellere**, **Streger**
- *Grundgreb:* Blande farver, Former i alting, Tage et billede, Tegne det, man ser, Tryk, Skulptur
- *Virkemidler:* Farver, der arbejder, Foran og bagved, Hvor skal øjet hen?, Lys og skygge på papir, Stopmotion, Huse og rum, Ansigter, Tegneserier
- *Rum og idé:* Tegn og symboler i billeder, Kamera og klip, Lave en udstilling, Når idéen er kunsten, Perspektiv, Plakat og logo, Mønstre uden ende
- *Kunst i verden:* Billeder uden ting, Kunst gennem tiden, Umulige billeder, Billeder og magt, Billeder, der lyver

### Biologi

- *Se og sortere:* **Kroppens dele**, **Levesteder**, **Naturen året rundt**, **Plantens dele**, **Sanserne**
- *Organismer:* **Hjertet og blodet**, Madens vej gennem kroppen, **Skelettet**, Søvn og hvile, **Vask hænder**, **Vejrtrækning**, **Fødekæder**, Hvad planter har brug for, **Muskler og led**, Hvilken art er det?, **Ingen er helt ens**, **Livets gang**, **Sanser, vi ikke har**, Svampe, orme og andre oprydere, Læse spor, **Unger ligner deres forældre**
- *Samspil:* **Se det meget små**, **Bakterier, virus og svampe**, Have det godt, Fossiler, Grænser og samtykke, Hvad kroppen bruger mad til, **Kondition og motion**, Livsbetingelser, Nerver og hjerne, Fødenet, **Hvordan nyt liv opstår**, **Tilpasning**, Undersøge et stykke natur, Arter, der hjælper hinanden, Dinosaurer, **Hvorfor gør dyr sådan?**, Livet i dybhavet, Livets familie, **Naturlig udvælgelse**, Pubertet, Økosystemer, Superorganismer
- *Celler og stofskifte:* **Cellen**, Øret, Fra celle til krop, **Immunforsvaret**, Plante-, dyre- og bakterieceller, Hjernens dele, Hormoner, Nikotin, alkohol og hjernen, Fra ulv til hund, Fra æg til barn, Tekniske idéer fra naturen, Biodiversitet, Fotosyntese, Hvorfor har påfuglen en hale?, Prævention og sygdomme, Respiration, Øjet, Gæring
- *Arv og udvikling:* **Celledeling**, Livets historie, Vacciner, De store udryddelser, **DNA**, Kroppen i balance, Bestande, der vokser og falder, **Gener**, Nye arter, Energi gennem naturen, **Kønsceller**, Landbrug og natur, **Mutationer**, Stoffer går i ring, **Krydsningsskemaer**, Livsstil og levevilkår, Når sygdom breder sig
- *Liv i forandring:* Hvordan begyndte livet?, Læse et helt genom, Menneskets udvikling, Fra gen til protein, Når arter forsvinder, Hvem bestemmer over naturen?, Kræft, Ændre gener, **Evolution med gener**, Levende fabrikker, Må vi?, **Resistente bakterier**

### Dansk

- *Lyd, ord og fortælling:* **Først, så, til sidst**, **Hvad ord betyder**, **Lytte efter**, **Rim**, **Sige hvorfor**, **Stavelser**, **Fortælle**, **Genfortælle**, **Ord med to betydninger**, **Overbegreber**, **Samtale**, **Synonymer og modsætninger**, **Hvad føler personen?**, **Regne ud, hvad der ikke bliver sagt**, **Virkelig eller opdigtet**, **Hvad vil personen?**
- *Læse og stave:* **Alfabetisk orden**, Hemmelig kode, **Påstand og belæg**, Vokaler og konsonanter, Bogstaver, der skifter lyd, Digitale spor, Dobbelt konsonant, Give respons, **Hvad er en sætning?**, Stumme bogstaver, **Søge information**, **Punktum og stort bogstav**, **Historiens problem**, **Læse med forståelse**, **Skrive en sætning**, Spørgsmål og udråb, Eventyr
- *Ordets og sætningens dele:* Rytme i digte, Faste udtryk, **Slå op i ordbogen**, Stamme og endelse, **Bindeord**, Forstavelser, Fremlægge, Knæk et ukendt sprog, Låneord, **Navneord**, Ordfamilier, Sidste led bestemmer, **Udsagnsord**, Bydeform, En eller et, Fagord fra græsk og latin, Forholdsord, **Grundled og udsagnsled**, Nutid og datid, **Stedord**, **Tillægsord**, **Beskrive en ting**, Direkte tale, Genstandsled, Navneords bøjning, Nutids-r, Ordklasser, Stærk som en bjørn, Tillægsords bøjning, **Udsagnsleddets faste plads**, Udsagnsord, der skifter vokal, **Hovedsætning og ledsætning**, Nye ord med endelser, **Komma**
- *Tekst:* **Afsender og modtager**, **Afsnit**, **Finde oplysninger i en tekst**, **Historiens form**, **Hvem fortæller?**, **Læse mellem linjerne**, Norsk og svensk, Ord ud fra sammenhængen, Kort fortalt, Metafor, **Ord, der binder teksten sammen**, **Skrive en historie**, Skrive en vejledning, **Skrive til en bestemt læser**, Teksttyper, Tid og sted, **Skrive en fagtekst**, **Rette sin egen tekst**
- *Tolkning og argument:* Argumentets dele, Modargument, Aktiv og passiv, Hvad handler det egentlig om?, **Kan man stole på det?**, Ords farve, Sige ét og mene noget andet, **Synsvinkel**, En tolkning med belæg, Ironi, Overtalelse, Stemning, Symbol, Læse et digt, Skrive overbevisende, To tolkninger af samme tekst
- *Sprog om sprog:* Fejlslutninger, Andre måder at skrive på, Ords historie, Sprogfamilier, Sætningens træ, Tekst fra en maskine, Sprog til maskiner, Teksten i sin tid, Tekster, der taler sammen, En fortæller, man ikke kan stole på, Sprog ændrer sig

### Engelsk

- *Lytte og lege:* **Engelsk omkring mig**, **Hello!**, **Sange og rim**, **Tal, farver og dyr**
- *Faste sætninger:* Ord, der ligner, Simon says, Lyde, vi ikke har, Læse engelske ord, **Please and thank you**, **This is me**, **Where is it?**
- *Bygge sætninger:* **Hvem gør hvad**, Hvorfor staves det sådan?, **He runs**, Læse en lille bog, One cat, two cats, Big, bigger, biggest, **Do you like it?**, I, you, he, she, She is running, Slå op og gætte
- *Fortælle:* Fange det vigtigste, Hvor taler man engelsk?, Børn i andre lande, Film uden danske tekster, Yesterday I went, **Holde samtalen i gang**, Læse om det, jeg elsker, Skrive en historie, Will og going to
- *Nuancer:* Can, must, should, Have you ever?, Mange slags engelsk, USA og Storbritannien, Because, although, if, I disagree, It was made, Læse en hel roman, Præsentere på engelsk, Raining cats and dogs
- *Sprog i brug:* Hvorfor blev det engelsk?, Berømte taler, Digte og sangtekster, Shakespeare, Skrive et essay, Formelt og uformelt, Ordenes rejse

### Filosofi

- *Undre sig:* **Er det fair?**, **Godt og ondt**, **Spørgsmål uden facit**, **Drømmer jeg?**, **Liv og død**
- *Tænke sammen:* Ansvar, Hvad mener vi med det?, Gode og dårlige grunde, Hvad er en ven?, Theseus' skib, Lykke, Når begge valg gør ondt
- *Tænke skarpt:* Er alt lovligt i orden?, Hvad er kunst?, Alene og sammen, Hvis det er sandt, så, Hvordan ved du det?, Hvad er tid?, Paradokser, Tankefejl
- *Store tanker:* Hvad er et menneske?, Krop og bevidsthed, Dydsetik, Har naturen rettigheder?, Hvornår er noget videnskab?, Nytteetik, Pligtetik, Sokrates, Platon og Aristoteles, Kan alt være en illusion?
- *De svære spørgsmål:* Har vi fri vilje?, Kan maskiner tænke?, At vælge sit liv, Et retfærdigt samfund, Hvad skylder vi dyrene?, Hvorfor er der noget og ikke ingenting?, Kan man tænke uden ord?

### Fransk

- *Lytte og lege:* **Fransk, du allerede kan**, **Bonjour!**, **Lyde i næsen**
- *Faste sætninger:* Je m'appelle, Un, deux, trois, Bogstaver, man ikke siger, Fransk melodi, Qui, où, quand
- *Bygge sætninger:* Fange det vigtigste, Je parle, tu parles, Le og la, Tu og vous, Fransk på fem kontinenter, Ne og pas, Un chat noir, Être og avoir
- *Fortælle:* Hos bageren, Læse en kort tekst, Aller, faire, vouloir, J'ai mangé, Ung i Frankrig og Senegal, Je vais, Skrive en besked
- *Nuancer:* Den lille prins, Digt og sang, Je le vois, Je pense que
- *Sprog i brug:* Hvorfor taler man fransk i Afrika?, Frihed, lighed, broderskab, Latins børn

### Fysik

- *Opdage:* **Et spørgsmål, man kan undersøge**, **Flyde eller synke**, **Lyd er noget, der ryster**, **Magneter**, **Ting falder ned**, **Dag og nat**
- *Måle og forudsige:* **Gnidning**, Gæt med en grund, **Hvad er energi?**, Høje og dybe toner, **Ledere og isolatorer**, Hjul og aksel, **Kompasset**, Lys og spejle, Skråplan, Hvorfor falder snurretoppen ikke?, **Måle kræfter**, Månens former, **Solsystemet**, Trisse og talje, Gynger og penduler
- *Sammenhænge:* Farver i lyset, Modeller af virkeligheden, **Energiformer**, Et fair forsøg, **Serie og parallel**, Energikæder, Knaster og krumtap, Magnetfelter, Energikilder, Formørkelser, Hvorfor vi har årstider, **Masse og tyngdekraft**, **Varme flytter sig**, Varme får ting til at fylde mere, Massefylde, **Snekke, kegle og tandstang**, Broer, der holder, Kæde, rem og cykelgear, Urværket
- *Love:* Bølger, Konkludere ud fra data, Arbejde, Fra Jorden i midten til Solen i midten, **Kræfter i ligevægt**, **Strøm og spænding**, **Tryk**, Dampmaskinen, Elektromagnet, Energi forsvinder ikke, Hvor præcist måler vi?, **Hvorfor flyver et fly?**, Linser og brydning, Lydens fart, Resonans, Sol, vind og vand, Tidevand, **Differentialet**, Enheder bygget af enheder, **Grafer over bevægelse**, Hvorfor skibe flyder, **Hydraulik**, Maskinernes gyldne regel, Effekt
- *Det usynlige:* Bølger, der lægger sammen, Usynligt lys, Jordens magnetfelt og nordlys, Motoren i en bil, Galakser og lysår, **Hvorfor planeter bliver i deres bane**, Isotoper, Kaos, Elmotor, Hvorfor går tiden kun én vej?, Induktion, Radioaktivitet, Beliggenheds- og bevægelsesenergi, Fra energikilde til stikkontakt, Hvor meget varme skal der til?, Vekselstrøm, Ohms lov, **Acceleration**, Bølgeligningen, Elektroniske komponenter, Nyttevirkning, Watt og kilowatt-timer, Newtons love
- *Store systemer:* Bølge og partikel på én gang, Liv andre steder?, Superledere, Mindre end atomet, Raketter og sammenstød, Big Bang, Kernesammensmeltning, Satellitter og rumfart, Sorte huller, Stjerners liv, Tiden går ikke lige hurtigt, Tyngdekraft som krumt rum, Halveringstid, Kernespaltning, Stråling, der skader og helbreder, Kernekraft, Transformator, Gemme energi, Danmarks energiforsyning, Trådløs kommunikation

### Geografi

- *Stedet, hvor jeg er:* **By og land**, **Hvor kommer det fra?**, **Set oppefra**, **Vejret i dag**, **Sten og jord**
- *Kort og vejr:* **Kortets tegn**, Verdenshjørnerne, Danmarkskortet, Globus og fladt kort, Skyer og regn, Vand former landet, Vandets kredsløb, Verdensdele og have, **Måle vejret**, Tegn din egen verden
- *Jordens mønstre:* Derfor ligger byen der, **Højdekurver**, Jordens indre, Kort, der viser data, Huler, grotter og havgrave, Hvor mange bor hvor?, Istiden formede Danmark, Jorden under os, Lande og hovedstæder, Grundvand, **Hvorfor det blæser**, Længde og bredde, Vejr er ikke klima, Klimazoner, Plantebælter, Verdens yderste steder, **Afstande på kort**
- *Kræfter og processer:* Jordens lange tid, Jordens plader, Bjerge, Danske landskaber, Folk flytter, Jordskælv og tsunamier, Vulkaner, Alle verdenskort lyver, Drivhuseffekten, Havstrømme, **Lufttryk og fronter**, Orkaner og tornadoer, Stenenes kredsløb, Befolkningspyramider, Jordens store vinde, Klimadiagrammer, Hvad lever folk af?
- *Mennesker og ressourcer:* Råstoffer, Grænser, Kul, olie og gas, Byer, der vokser, Hvorfor ligger magten der?, Klimaet før mennesker, Vulkaner på andre planeter, Klimaforandringer, Mad til verden, For lidt og for meget vand, Levevilkår, Digitale kort, Når et land skifter fart
- *Verden hænger sammen:* Bæredygtighed, Den grønne omstilling, Klimaets fremtid, Leve med et nyt klima, En T-shirts rejse, Kamp om ressourcer, Hvem laver hvad i verden?, Rige og fattige lande, Hjælp mellem lande, Virksomheder i mange lande

### Historie

- *Før og nu:* **Før og nu**, **At være barn før**, **Hvad fortæller en ting?**, **Min families historie**
- *Spor og tidslinje:* Jægere og samlere, Spor bliver til kilder, De første billeder, Ertebøllefolket, Grave som en arkæolog, Årstal og århundreder
- *De første riger:* Runer, Da mennesker blev bønder, Demokratiet i Athen, Kejser Augustus og Rom, Kina og Indien i oldtiden, Silkevejen og andre ruter, Skriften bliver opfundet, Solvognen og bronzealderen, Tutankhamon og Egypten, Vikingerne, Jellingstenen, Romernes byggeri
- *Middelalder og nye verdener:* Aztekere og inkaer, Bagdads visdomshus, Columbus, Livet i middelalderen, Mongolerne, Reformationen, Renæssancen, Riger i Afrika, Absalon og byerne, Bogtrykket, Borge og belejring, Den sorte død, Kalmarunionen
- *Enevælde og oplysning:* Christian 4., Industrialiseringen, Kolonier og imperier, Oplysningstiden, Slavehandlen og dens ophør, Statskuppet 1660, Den Westfalske Fred, Galilei og Newton, Stavnsbåndets ophævelse, Stormen på Bastillen, Københavns bombardement
- *Den moderne verden:* 11. september 2001, Dybbøl 1864, Grønland, Færøerne og Danmark, Kapløbet til Månen, Den russiske revolution, Energikrisen 1973, Første Verdenskrig, Genforeningen, Grundloven 1849, Kampen for lige rettigheder, Lande bliver frie, Slaget på Fælleden, Hvordan demokratier dør, Kanslergadeforliget, Kvinders valgret, Systemskiftet 1901, Anden Verdenskrig, Holocaust og redningen i 1943, Hvem fortæller?, Kvindekamp og ungdomsoprør, Maastricht 1992, Danmark besat, Den kolde krig, FN's menneskerettigheder, Historie bruges, Hvad nu, hvis?, Murens fald

### Hjernen og sindet

- *Mærke efter:* **Følelsernes navne**, **Hvad ved de andre?**, **Følelser i kroppen**, **Hvor meget kan jeg huske?**, **Synsbedrag**
- *Tricks og vaner:* Huskepaladset, **Hvordan øver man bedst?**, Løse en uenighed, **Når følelsen er for stor**, **Opmærksomhed**, Vaner
- *Sådan virker sindet:* Hvorfor drømmer vi?, Frygt og mod, Kort og lang hukommelse, Når alle andre gør det, Når det skal være perfekt, Test dig selv, Hjernens genveje, Hvad vil det sige at være klog?
- *Undersøge sindet:* Et forsøg med mennesker, Hvorfor adlyder mennesker?, Hvorfor gider jeg?, Født sådan eller blevet sådan?, Hjernen ændrer sig, Hvad er bevidsthed?, Vi ser det, vi tror på, Reklamens tricks

### Håndværk og design

- *Prøve materialer:* **Sikkert værksted**, **Stærkt papir**, **Flette og knytte**, **Mærke materialer**
- *Grundteknikker:* Snitte, Sy i hånden, Knob, Måle to gange, Væve, Save, file og slibe
- *Samle:* Metallers karakter, Strikke og hækle, Symaskinen, Bøje og forme metal, Søm, skruer og lim, Arbejdstegning, Mønster og pynt, Stærke former
- *Designe:* Lave noget til en anden, Lodde, Reparere, Ting, der bevæger sig, Form og funktion, Samle uden søm, Snitmønster
- *Mester:* Et materiales liv, Lave det, som de gjorde, Automaten, Design, der holder, Laserskærer og 3D-printer

### Idræt

- *Grundbevægelser:* **Balancere**, **Kaste og gribe**, **Løbe, hoppe og lande**, **Rulle, klatre og hænge**, **Tryg i vand**, **Aftale en leg**
- *Sammensatte bevægelser:* **Drible**, Ruller og hovedstand, **Sparke og ramme**, **Svømme**, Trin til rytmen, Tage imod hinanden, Vinde og tabe
- *Spille og skabe:* **Aflevere i fart**, **Finde det frie rum**, Finde vej i skoven, Håndstand og vejrmølle, Lave en dans, Varme op, Kæmpe med respekt, **Udholdenhed**
- *Forstå:* Redde en anden, Tyngdepunkt, Fairplay, Spring, **Taktik**, Parkour, Sådan bliver man bedre
- *Undersøge og skabe:* Dans i verden, Hvorfor drejer man hurtigere?, Kroppen som maskine, Hvem får lov at være med?, Opfind et spil, Styrke og restitution, Kropsidealer

### Kemi

- *Materialer:* **Hvad er det lavet af?**, **Materialers egenskaber**
- *Blande og skille:* **Opløse**, Sikkert i laboratoriet, **Blandinger**, Krystaller, Farvernes hemmelighed, **Ild**, **Skille blandinger ad**, Sortere og genbruge
- *Partikler:* Surt og basisk, **Rene stoffer**, Rent vand, **Nyt stof eller samme stof?**, Stoffers fingeraftryk
- *Atomer og grundstoffer:* **Grundstoffer**, **Det periodiske system**, **Ioner**, Hvorfor metaller leder, Jagten på grundstofferne, **Kemiens alfabet**, **Salte**, Hvad er luft lavet af?
- *Reaktioner:* Hurtige og langsomme reaktioner, **Intet forsvinder**, Reaktioner med varme, Diamant og grafit, Kemisk detektiv, Kulbrinter, **Reaktionsskemaer**, Vand er mærkeligt, **Forbrænding**, Koncentration, **Rust og redox**, Fyrværkeri, pH-skalaen, Reaktioner begge veje, Syre møder base
- *Kemi i verden:* Vi er lavet af stjerner, Katalysator, Alkoholer og organiske syrer, Kvælstoffets kredsløb, Ozonlaget, Plast, **Batteri**, Fra råstof til produkt, Gødning, Kulstoffets kredsløb, Madens molekyler, Materialer, der husker, Drivhusgasser, **Elektrolyse**

### Madkundskab

- *I køkkenet:* **Skære sikkert**, **Følge en opskrift**, **De fem smage**, **Rent køkken**
- *Grundteknikker:* Fra jord til bord, Koge, Måle og veje i køkkenet, Smage til, Bage
- *Teknik og forståelse:* Mad til fest, Hvorfor bliver mad dårlig?, Næsen smager med, Jævne, Kostrådene, Stege og brune, Hvad får dejen til at hæve?, Opskrift til mange
- *Undersøge:* Brug resterne, Verdens køkkener, Få olie og vand til at blive venner, Mad og klima, Hvorfor smager skorpen bedst?, Læse en vare, Mad, der lever, Når ægget stivner
- *Skabe:* Fremtidens mad, Krydderier, der ændrede verden, Opfinde en ret, Et helt måltid

### Matematik

- *Tal og former:* **Chance**, **Mønstre**, **Plane figurer**, **Riddere og løgnere**, **Placering i gitter**, **Rumlige figurer**, **Samle former**, **Vind hver gang**, **Labyrinter**, **Tabeller og søjlediagrammer**
- *Regnearter:* Broerne i Königsberg, **Vinkler**, Cirklen, Fire farver er nok, Foldning, Omkreds, **Parallelle og vinkelrette linjer**, **Talfølger**, **Tænke flere træk frem**, **Areal med tern**, **Bytte om og samle**, **Chanceforsøg**, Egen undersøgelse, Gemte klodser, Kaninernes tal, Magiske kvadrater, Median, typetal og variationsbredde, Og, eller, ikke, **Plus og minus med store tal**, Tal på andre måder, Trekanttal og kvadrattal, Afrunding og overslag, **Gange og dele store tal**, Gennemsnit, **Måle vinkler**, Flytninger, Polygoner, Mønstre, der dækker gulvet, Polyedre og cylindre
- *Talområder og forhold:* Den korteste vej, Linjer i cirkler, **Negative tal**, Papiret med kun én side, Spil med to vindere, **Tælle kombinationer**, **Brøker**, **Koordinatsystemet**, Pascals trekant, **Regne med negative tal**, **Rumfang af kasser**, **Decimaltal**, Der må være to ens, **Forlænge og forkorte**, Kvadratrod, Kvartiler og boksplot, Primtal og faktorer, **Udfald og sandsynlighed**, Vinkler ved linjer, Areal af trekanter og firkanter, **Gange og dele med brøker**, Kongruens, Linjer i trekanter, Plus og minus med brøker, **Procent**, **Regne med decimaltal**, Tricks med delelighed, Vinkelsum, Brøk, decimaltal og procent, De fem perfekte legemer, Hjørner, kanter og flader, Hyppighed og frekvens, **Omregne enheder**, Penge og budget, Pi og cirklens omkreds, Procentvis ændring, Præcise konstruktioner, Tegne rum på papir, Cirkeldiagram, Grupperede data, **Målestoksforhold**, Rente, Sammensatte enheder, Simulere chance, Stikprøver, Sumkurver, Teori mod forsøg
- *Algebra og formler:* **Variable**, **Grafer**, **Udtryk med variable**, **Formler**, Gange ind i parenteser, Potensregler, Uligheder, Hvorfor virker tricket?, Læg 1 til 100 sammen, Meget store og små tal, Sætte uden for parentes, Cirklens areal, Overfladeareal, Rumfang af prismer og cylindre, Rumfang af kegler, pyramider og kugler
- *Sammenhænge:* Det gyldne snit, Fraktaler, **Funktioner**, Ligedannethed, Pythagoras, Afstand mellem punkter, Irrationelle og reelle tal, **Ligefrem proportionalitet**, **Lineære funktioner**, Omvendt proportionalitet, Længde-, areal- og rumfangsforhold, Sammenhæng mellem datasæt, To ligninger med to ubekendte, Kritisk blik på statistik
- *Modeller:* Den fjerde dimension, **Sammensat sandsynlighed**, Kan spillet betale sig?, Trigonometri, Eksponentiel vækst, Parabler, Sandsynlighedsmodeller, Andengradsligninger, Hvor stejl er kurven lige her?, Renters rente, lån og opsparing
- *Beviser og uendelighed:* Hilberts hotel, Et bevis, Bevis ved modstrid, Dominobeviset, En halv plus en kvart plus, Ét modeksempel er nok, Der er altid et primtal mere, Større end uendelig, Symmetriens regning, Bevis for Pythagoras, Tallet, der ikke er en brøk, Et tal, der ganget med sig selv giver minus 1

### Musik

- *Mærke musikken:* **Puls**, **Hvem spiller?**, **Høj og dyb**, **Kraftig og svag**, **Synge sammen**
- *Lege med lyd:* Bevægelse til musik, Rytme, Takt, Byg et instrument, Melodi, Vers og omkvæd
- *Spille sammen:* Rytmer, der skubber, Stemmen som instrument, Noder, Skalaer, Spille sammen, Finde på undervejs, Rytme på papir
- *Sådan virker det:* Hvorfor bliver man rørt?, Fra folkemusik til hiphop, Musik til film, Akkorder, Optage og klippe, Synge i to stemmer, Pythagoras' streng, To mod tre
- *Komponere:* Musik gennem tiden, Kanon og fuga, Skrive en sang, Kvintcirklen, Skrive sit eget stykke
- *Lyd som materiale:* Programmere musik, Andre skalaer, Lyd fra bunden, Hvorfor er klaveret lidt falsk?

### Religion

- *Fortællinger og fester:* **Fortællinger om Jesus**, **Hellige steder**, **Hvordan begyndte verden?**, **Hvorfor fejrer vi det?**, **Odin, Thor og Loke**
- *Mennesker, der fortæller:* Fødsel, voksen, bryllup, død, Jul og påske, Kors, stjerne og halvmåne, Noa, Abraham og Moses, Zeus og de andre, Det, kristne tror på
- *Religioner:* Livssyn uden gud, Ånder i naturen, Helligt og almindeligt, Hinduisme, Hvordan Bibelen blev til, Jødedom, Buddhisme, Islam, Fra Jerusalem til Danmark, Luther og den danske kirke
- *Sammenligne:* Kan man bevise Gud?, Tre religioner, samme stamfar, Hvad er målet?, Hvorfor findes lidelse?, Folkekirken i Danmark, Katolsk, ortodoks og protestantisk, Bibelen i kunsten
- *Religion i dag:* Nye religioner, Tro og videnskab, Læse Bibelen som kilde, Religioner i Danmark, Religion og magt

### Samfund

- *Sammen:* **Hvem gør hvad i byen?**, **Mine fællesskaber**, **Regler og love**, **Bestemme sammen**, **Bytte og penge**, **Børns rettigheder**
- *Samfundets dele:* Kultur, Behov og ønsker, Handel, Kommunen, Når folk vil noget forskelligt, Spørge mange
- *Systemer:* Hvordan bliver vi, som vi er?, Demokrati, Hvorfor koster det det?, Folketinget og regeringen, Forbruger, Magtens tredeling, Grundloven i dag, Løn, pris og overskud, Retssikkerhed, Skat, Valg og mandater, Menneskerettigheder, Ytringsfrihed, Min egen økonomi
- *Sammenhænge:* Ideologier, Stereotyper, Når kulturer mødes, Arbejdsmarkedet, Lighed og ulighed, Marked og stat, Partierne, Banken, Diktatur og demokrati, Medier og magt, Velfærdsstaten, Det økonomiske kredsløb, Undersøge et samfundsproblem
- *Verden og fremtiden:* Græsmarken, der blev spist op, Byg dit eget land, Krig, diplomati og fred, EU, Findes et perfekt valg?, Aktier og bobler, Bryde mønstre, FN, NATO og andre alliancer, Falske nyheder, Globalisering, Når penge taber værdi, Opsving og krise, Vækst og klodens grænser

### Teknologi

- *Trin og regler:* **En opskrift i trin**, **Hvad er teknologi?**, **Et problem, der er værd at løse**, **Hemmelige koder**, **Åbne, lukke, dreje**
- *De første programmer:* **Ind og ud**, **Rækkefølgen betyder noget**, Tegne en algoritme, **Finde fejlen**, **Gentagelser**, Gode kodeord, **Prototyper**, Vand, varme og strøm til huset
- *Styring:* **Hvis, så**, Tal med 0 og 1, Dele et problem op, Fra idé til færdig ting, Livets spil, Når noget sker, Sandt og falsk, **Variable i kode**, Logiske porte, Sensorer, Bygge en robot, Tegne med gentagelser
- *Data og maskiner:* Hvem styrer din opmærksomhed?, Inde i computeren, Lave et spil, Lave sine egne kommandoer, Lister, Se, hvordan andre bruger det, Tal, tekst og sandt/falsk, Billeder, lyd og tekst som tal, En maskine, der lægger sammen, Verden som data, Noget, der kalder på sig selv, Simulere virkeligheden
- *Netværk og design:* Internettet, Koder, der retter sig selv, Svindel og sikkerhed, Hvad kan en computer ikke?, Kode som tekst, Søge og sortere, Databaser, Hvor hurtig er en algoritme?, Kryptering, Styring, der retter sig selv, Gøre filer mindre, Knække en kode, Tegne til 3D-print
- *Teknologi og samfund:* Opfindelser, der ændrede verden, Kvantecomputere, Opfindelser med følger, Forestille sig fremtiden, Hvem ved hvad om dig?, Maskiner, der lærer, AI, der skriver og tegner, Neurale netværk, Kode sammen med en AI, Skæve data

### Tysk

- *Lytte og lege:* **Ord, der ligner**, **Hallo!**, **Tyske lyde**
- *Faste sætninger:* Eins, zwei, drei, Ich heiße, Fra lyd til skrift, Verdens længste ord, Wer, wie, was
- *Bygge sætninger:* Der, die, das, Du og Sie, Fange det vigtigste, Ich spiele, du spielst, Alle navneord er store, Sein og haben, Tyskland, Østrig og Schweiz, Udsagnsordet på plads to
- *Fortælle:* Købe ind og spise ude, Den og ham, Können og müssen, Læse en kort tekst, Ich habe gespielt, Ung i Tyskland, Skrive en besked
- *Nuancer:* Dativ, Weil og dass, Es war einmal, Ich finde, dass, Ind i eller inde i?, Brødrene Grimm
- *Sprog i brug:* Dansk og tysk i grænselandet, Sange og digte, Øst og Vest, Dansk, tysk og engelsk er fætre
