# Beslutningslog

## Besluttet

| # | Beslutning | Begrundelse |
|---|---|---|
| 1 | Alt kører lokalt i browseren på familiens egne enheder, med en profil til hvert barn, der bruger enheden (se 54) | Data om børnene skal ikke ligge andre steder, og der er ikke brug for en server |
| 2 | Varve, .NET og Blazor | Valgt af redaktøren |
| 3 | Afhængigheder ligger mellem koncepter, ikke fag | Fagene er ikke flade: fysik kræver matematik, og alt kræver sprog |
| 4 | 5 rigtige i alt giver mestring | Man kommer hurtigt videre, og fejl koster ikke noget. Forskningen peger på, at et højere krav næsten ikke giver bedre hukommelse |
| 5 | Redaktøren, Claude og en lokal model laver indhold | Alle tre leverer samme kontrakt: et modul med opgaver |
| 6 | Kontrol afhænger af opgavetypen, se nedenfor | Et forkert facit er værre end ingen opgave |
| 7 | Børnene navigerer med både kort og mål | Kortet giver frihed, målet giver retning |
| 8 | Forældrene ser mestrede koncepter og hvor de sidder fast | Nok til at hjælpe |
| 9 | Første version er én vej på tværs af fag | Afprøver hele idéen med lidt indhold |
| 10 | Dansk indhold, engelsk kode | Valgt af redaktøren |
| 11 | Forældre sætter et startniveau pr. barn. En ung, der bruger platformen alene, gør det selv (se 64). Alt under det regnes som kendt | Et barn, der allerede læser, skal ikke løse bogstavopgaver. Reglen om 5 gælder kun nyt stof |
| 12 | Hvert fag har egne trin. Matematik starter med tal, så de fire regnearter, og bygger op derfra | Samme princip inden i faget som mellem fagene |
| 13 | Matematik har fem spor på tværs af trinnene, og geometri er et selvstændigt spor | Geometri bygger kun delvist på regnearterne |
| 14 | `matematik.ttl` er kilden. `04-matematik.md` er et kort over den | Én sandhed, som kan valideres |
| 15 | App'en bruges på en Raspberry Pi (Ubuntu 24+) med skærm, mus og tastatur, eller en iPad | App'en er den samme, så styresystemet betyder mindre |
| 16 | Hver enhed har sit eget fremskridt. Det flyttes med eksport og import | Ingen server, og eksporten er også backup |
| 17 | Nyt indhold hentes automatisk, når app'en åbnes, og er adskilt fra børnenes events | Redaktøren udgiver ét sted, og en opdatering kan ikke ødelægge fremskridt |
| 18 | Indhold til børnene (moduler, opgaver, skabeloner og grafen) kommer kun på `main` efter redaktørens ja. Kode, platform og dokumentation merges uden. Kun `main` udgives | Redaktøren skal stå inde for det, børnene lærer, ikke for platformen. Git er allerede loggen, så der skal ikke bygges et godkendelsesværktøj |
| 19 | Id'er i indholdet slettes eller omdøbes aldrig | Børnenes svar peger på dem |
| 20 | SHACL kører i Varve, i CI (lukker spørgsmål D) | Afprøvet på `matematik.ttl` |
| 21 | Forklaringen vises først, men kan altid springes over | Hjælp gavner begyndere, men bremser den, der allerede kan |
| 22 | Hvert modul åbner med et ægte spørgsmål, som *Hvorfor kører cyklen hurtigere i et højt gear?* | Børn husker mere af det, de undrer sig over |
| 23 | Ingen point, badges eller sammenligning mellem børnene | Spilelementer løfter kun motivationen lidt, og konkurrence frarådes |
| 24 | Mestrede koncepter kommer igen senere, men først efter første version. Et forkert svar fjerner aldrig mestring | Viden falmer, og genkaldelse hjælper |
| 25 | *Omdrejning*, *Tandhjul* og *Udveksling* får mindst to rumlige opgaver hver, hvor man bygger, drejer eller forudsiger | Rumlig træning løfter også matematik. Opgaverne er for alle børn |
| 26 | Et modul må bede børnene bygge noget i klodser og skrive svaret | Fysiske materialer virker bedre end skærm alene |
| 27 | Vejen efter *Udveksling* går mod *Tegne rum på papir* i geometrisporet | Bygger videre på det rumlige |
| 28 | Et koncept kan besvares med både tal og figur. Alle børn vælger selv, og begge dele tæller med i de 5 rigtige | Valget er barnets, og platformen gætter ikke på en læringsstil |
| 29 | Et koncept uden facit, fx *Skrive en historie*, er *prøvet* efter 5 færdige forsøg. Ingen retter dem. Prøvet åbner vejen videre ligesom mestret | Børnene skal ikke vente på nogen, og en maskine kan ikke bedømme en historie |
| 30 | Kortet går ud over skolens mål. Fælles Mål og fagplaner indgår, men begrænser ikke | Målet er fri læring til alle børn og unge (se 64) |
| 31 | `requires` bruges kun, når noget ikke kan forstås uden. Andre sammenhænge er `related` og spærrer aldrig | Ellers krævede *Den kolde krig* kernefysik, og vejen til humanistiske emner blev kunstigt lang |
| 32 | Alle fag ligger på kortet med det samme, også uden moduler | Børnene kan gå på opdagelse og vælge et mål |
| 33 | Tunge emner har en mindstealder (`f:minAge`). Forældrene sætter alderen pr. profil på enheden, og den forlader den kun i en backup (se 56). Et koncept over alderen er helt væk for barnet, også som navn, nabo og mål. Mangler alderen, er alle emner med en grænse skjult | Kortet når hele 9. klasses pensum, også folkedrab og misbrug. Klassetrin spærrer stadig aldrig |
| 34 | App'en ligger på en Ubuntu-server på hjemmenetværket. Serveren henter selv det nyeste fra `main` og leverer kun app og godkendt indhold | Børnenes data bliver stadig på hver enhed |
| 35 | Den faste adresse er `https://fundament.local`, også på selve serveren. Den ændres ikke efter første brug | Browseren gemmer fremskridt pr. adresse. `.local` virker på iPad uden opsætning i routeren, hvor `fundament.home.arpa` kræver et DNS-navn dér |
| 36 | Serveren laver sit eget certifikat, som hver enhed godkender én gang. Det kan kun bruges til den ene adresse | Offline-delen kræver https. Et offentligt certifikat kræver et domæne. Begrænsningen gør, at en stjålet nøgle ikke kan bruges mod andre sider |
| 37 | GitHub bygger siden, når alle tests er grønne, og serveren henter den færdige | Serveren skal ikke have .NET, det samme virker på arm64 og x64, og en fejl på `main` når ikke børnene |
| 38 | Oplæsning er færdige lydfiler i indholdet (lukker spørgsmål B). En lydfil er navngivet efter sin tekst. Mangler den, bruges en dansk stemme på enheden, aldrig en på nettet | Ubuntus egen danske stemme er for robotagtig. Lydfiler lyder ens på alle enheder og virker uden netværk |
| 39 | Faget hedder *Dansk* på kortet. *Sprog* er familien med dansk, engelsk, tysk og fransk. Id'et `f:Sprog` er uændret | *Sprog* var ikke til at genkende som dansk |
| 40 | *Læse og skrive* er et spor for sig og vises som fundament under alle fag. Det spærrer ikke. `requires` bruges kun, hvor en opgave kræver læsning eller skrivning | Læse og skrive er grundsten i alt det andet. Modulerne læses højt, så tal og dyr behøver ikke vente på læsningen |
| 41 | *Lydene i et ord* er et krav for *Læse ord*. *Rim* er ikke et krav for *Lydene i et ord* | I en dansk undersøgelse flyttede træningen mest på at dele ord i lyde og kun lidt på rim. At rim ikke er et krav, er en faglig vurdering. Se `07-sprog.md` |
| 42 | Der skrives flere moduler til læsesporet nu, selv om `03-foerste-version.md` ville afprøve *Sammensatte ord* først | Der er brug for et spor til at lære at læse. Modulerne kommer ét ad gangen, så formen stadig kan rettes undervejs |
| 43 | Dyrenes stamtræ er med fra første version, ved siden af modulerne. Det er en opslagsflade uden opgaver, og det tæller ikke med i mestring | Mange børn er vilde med dyr. Det gør første version større, men kræver ingen moduler |
| 44 | Stamtræet er sin egen graf. Koncepter kan have en vej ind i det, men `requires` går aldrig derhen | Slægtskab er ikke et krav. Ellers ændrede dyrene dybden og vejen til et mål |
| 45 | Slægtskabet følger NCBI Taxonomy. Er forskerne uenige, står grenene ved siden af hinanden, og det siges højt. Fossiler er mærket, fordi de er placeret uden gener | Et træ, der ser sikkert ud, hvor det ikke er det, ville være forkert |
| 46 | Biologi er med fra første version med ét modul, *Dyregrupper*, ved siden af de 13 koncepter. Grupperne har biologernes navne | Mange børn er vilde med dyr, og det er interessen, der får dem til selv at åbne platformen |
| 47 | Regnemodulerne laver stykkerne fra skabeloner, og barnet vælger selv talstørrelsen, fra 10 til 2000. Regnearterne har først hvert sit modul og bliver så blandet lidt efter lidt | Barnet kan gøre det sværere, når det selv vil, og der kommer altid et nyt stykke |
| 48 | Stemmen er Nic fra den danske model Røst v3. Den kører på egen maskine, og hver sætning kontrolleres med talegenkendelse | Valgt ud af ti stemmer. Den er trænet på dansk og ramte ord alene bedst |
| 49 | Det periodiske system er med fra første version som et opslag uden opgaver og mestring. Barnet skruer på temperaturen og ser stofferne skifte fase. `requires` går aldrig derhen | Man skal kunne se stofferne og deres faser med temperaturer. Det gør første version større, men kræver ingen moduler |
| 50 | Forældre sætter startniveau på én stige pr. fag. Trinnene er fagets egne, og alt på trinnene under det valgte er kendt (præciserer 11). Fag uden opgaver er foldet sammen. Enkelte koncepter, der er valgt før, gælder, til forældrene vælger et lavere trin i faget | At vælge enkelte koncepter var alt for granuleret. Et fag giver færre valg end et spor, og trinnene fandtes allerede |
| 51 | Et modul laves først, når alt det, konceptet kræver, har et modul, hele vejen ned | Grunden skal være der først. Ellers fører *Gå et skridt ned* til et koncept, der ikke er noget i |
| 52 | Vejen til en googol går gennem *Potenser af ti* og uden om *Potensregler* og *Decimaltal*. *Meget store og små tal* er stadig konceptet for tierpotenser med decimaler og negative eksponenter | At gange 10-taller sammen kræver kun gange. Ellers skulle barnet gennem brøker, negative tal og bogstavregning for at skrive 1 med 100 nuller |
| 53 | Tal med fem cifre eller mere skrives med punktum: 25.000. Tal med op til fire cifre skrives uden: 2000 | Grupperne gør tallet til at læse, og regnemodulerne op til 2000 skriver allerede uden |
| 54 | En ny enhed begynder med én profil, og forældrene tilføjer flere på forældresiden. En backup tager sine profiler med. Hvordan den kendes, står i 56. Ændrer *tre profiler* i 1 | Tomme profiler forvirrer, og ikke alle enheder bruges af alle børn |
| 55 | Børnenes knapper viser ikoner i stedet for tekst. Samme handling har samme ikon overalt. Navnet findes stadig til skærmlæser. Forældresiden beholder tekst | Et barn, der ikke læser endnu, skal også kunne bruge knapperne |
| 56 | Hver profil har et unikt id, som ikke siger noget om barnet. En backup lægger sin profil ind ved siden af dem, der er på enheden, med navn, alder, svar, mål, startniveau, dyr, farve og valg. Er profilen der allerede, får den kun det, den mangler. Gamle numre bliver til et id ud fra den enhed, de er skrevet på | To enheder kan hver have en profil nummer 1, og de må ikke blandes. Alle enheder regner det samme id ud, så gamle backupfiler stadig virker. Navn og alder er med, så profilen er helt klar efter en hentning. Filen flyttes kun i hånden mellem familiens egne enheder |
| 57 | Barnet kan bladre tilbage til sine svar i et koncept og lave dem om. Det nye svar er en ny event, og det gamle bliver i loggen. En opgave tæller stadig kun én gang, og mestring kan kun vokse. Et svar bliver stående efter *Prøv igen* i alle svarformer | Svarene ligger allerede i loggen. Varves historik ruller hele enheden tilbage, også andre børns svar |
| 58 | Tidspunktet for mestring regnes ud af svarene og er ikke en event. Forældresiden viser datoen | Efter en import kan de 5 svar komme fra to enheder, og så har ingen af dem set det ske. Det virker også for det, der allerede er mestret |
| 59 | Dyr, tal/figur og talstørrelse er events. Navn og alder er stadig indstillinger på enheden | Det nyeste valg gælder, også efter en import. Det, der er skrevet i loggen, bliver i dens historik, og derfor holdes navn og alder ude |
| 60 | Alt indhold følger `11-indholdsspecifikation.md`. En regel, en maskine kan se, står i testene. En ny regel eller et nyt felt kommer i specifikationen og testene samtidig | Moduler og emner skal være nemme og sikre at lave. Reglerne lå spredt i projektinstruktionerne, README og testene |
| 61 | *Mit træ* er et skill tree som i et computerspil. Alle moduler er med, sorteret topologisk i lag: begyndelsen står øverst, og hvert modul ligger i laget efter det sidste, det kræver. Det mestrede og kendte er tændt, det næste lyser, og resten er dæmpet, men kan åbnes. Et modul med flere krav har en streg fra dem alle. Et modul flytter sig ikke, når barnet mestrer noget. Ingen point | Et skill tree er let at genkende, og hele vejen kan ses. Pladserne er faste, fordi barnet skal kunne huske, hvor noget står, og beslutning 23 siger ingen point |
| 62 | Et modul forklarer hele emnet så detaljeret, vi kan. Det eneste, der må vente, er det, der kræver matematik på et højt niveau. Der er ingen øvre grænse for trin og opgaver. Sætningerne er stadig korte og kan læses højt | Målet er at forstå alt om et emne, så intet holdes tilbage, bare fordi det er til børn |
| 63 | Al matematik med modul skal også indgå i en kobling: et modul, der kun sætter kendte ting sammen og viser, hvad der bliver nemmere. En kobling er et emne med `combines`, og app'en foreslår den først, når den åbner. I alle fag bruger de sidste opgaver det nye sammen med noget kendt | Læring er at sætte ting sammen og bygge nyt. Uden feltet `combines` kan testen ikke se, hvad der mangler en kobling |
| 64 | Platformen er til alle børn og unge. Den er bygget til hurtige hjerner, og `00-hvorfor.md` er det, alt andet måles mod. En ung kan bruge den alene og selv sætte alder og startniveau. Mindstealderen på tunge emner (33) gælder stadig | Grundidéen er fri læring uden begrænsninger, og en forklaring går ikke på kompromis med detaljerne, bare fordi det er børn. Satte den unge ikke selv sit niveau, begyndte en på 15 ved at tælle. *Uden begrænsninger* handler om det svære, ikke det tunge |
| 65 | Mål er rammen om modulerne. Et mål er noget, børn gerne vil være, fx racerkører, jægersoldat eller brandmand. Det peger på emner i grafen og siger, hvad hvert af dem bliver brugt til i jobbet. Barnet vælger ét, og hvert modul på vejen viser det. Et enkelt emne kan stadig vælges som mål og er så et stop på vejen. Målet ændrer aldrig et krav, og alt andet er stadig åbent | Børn lærer lettere det, de kan se en brug for. Et mål er en fil for sig og ikke felter i modulerne, så et modul kan høre til mange mål uden at blive ændret |
| 66 | Hvert fag har sit eget farvetema: en fuld farve, en kantfarve og en lys flade. Alt, der hører til faget, har dem, og toppen af skærmen viser fagets farve og tegn. Fagfamilien giver stadig formen. Arbejdsfladen i et modul er hvid. En test kræver, at teksten kan læses, at fag i samme familie også kan skelnes med rød-grøn farveblindhed, og at ingen fagfarve ligner farven for rigtigt, dele i en figur eller det, der lyser | Man skal kunne se, hvor man er. Med 20 fag er farven ikke nok alene, så tegn og form følger altid med. Farver i figurer og svar betyder noget andet, og derfor må de ikke blandes sammen |
| 67 | Kalejdoskopet er en rigtig model af to spejle: kun stykket mellem dem er ægte, og resten er spejlet derfra. Barnet kan altid slå spejlbillederne fra og se det ægte stykke. Der er kun vinkler, hvor billederne går op. Det har sin egen side og kan stå i en forklaring | Det må gerne være flot for at være flot, for det får et barn til selv at åbne platformen. Men det flotte skal også være sandt, så det forklarer noget |
| 68 | Et almindeligt spejl med et ord på et ark forklarer, hvorfor skrift ser forkert ud: arket bliver vendt, og spejlet viser det lige over for. Barnet kan skrive sit eget ord. Ordet gemmes aldrig | Et spejl bytter om på for og bag, ikke på højre og venstre. Det kan ses, når barnet selv vender arket. Mange vil skrive deres navn, og et navn hører ikke til i loggen (59) |
| 69 | Hvert nyt eller ændret modul bliver gennemgået af agenten `laerer`, lærer med speciale i børn og unge med høj IQ, før pull requesten vises til redaktøren. Den finder fejl og foreslår nyt, men retter og godkender aldrig selv | Testene ser formen, ikke om forklaringen er dyb og sand. I en prøve fandt den alle fem fejl, der var lagt ind med vilje, og en ægte fejl, ingen havde set. Redaktøren godkender stadig alt indhold |
| 70 | 1.0 er klar, når alle emner på vejen til et mål har et modul, og hvert fag har alle emner på sit første trin. `12-arbejdsliste.md` viser, hvad der mangler, og i hvilken rækkefølge det bygges | Et mål må ikke ende i et tomt emne, og intet fag må være tomt, når det åbnes. Alle emner på kortet ville gøre 1.0 fire gange så stor |
| 71 | Læreren spørger *hvorfor* til hver forklaring og følger svaret ned. Et *hvorfor*, hverken modulet eller fundamentet svarer på, er en mangel (regel D6) | Hurtige hjerner er ekstra nysgerrige og spørger videre. Et ubesvaret *hvorfor* viser præcist, hvor et trin, et krav eller et emne mangler |
| 72 | Et svar med belæg gives ved at pege på de linjer i en tekst, der viser det. Viser flere linjer det, skal barnet finde dem alle. Linjerne kan læses højt, undtagen når opgaven er at læse selv | Hvad en tekst betyder, kan en maskine ikke afgøre, men den kan se, om linjen er den rigtige. Med mindst 6 linjer kan svaret ikke let gættes |
| 73 | Det samme forsøg må gøres igen og tæller hver gang mod de 5 (præciserer 29). App'en gemmer kun, at forsøget er færdigt, ikke det, barnet lavede. Et emne uden facit har kun opgaver af formen `TryTask` | Historie nummer to er lige så meget arbejde som den første. Barnet laver det på papir, med stemmen eller med kroppen, og så skal loggen ikke gemme private tekster. Blandede et emne begge slags, kunne barnet ikke se, hvad der tæller |
| 74 | Kilder er indhold: hver har en påstand, en titel, en adresse og den dag, nogen læste siden. App'en viser dem på hvert modul, også dem, ingen har læst endnu | Et barn, der tænker hurtigt, spørger *hvor ved du det fra?* I en kommentar kunne kun den, der skrev, se svaret, og ingen kunne se, om siden var læst eller kun fundet |
| 75 | Et råd om sikkerhed eller sundhed er kun med, hvor det giver mening og øger forståelsen af emnet | Modulet lærer et emne fra sig og er ikke en liste med advarsler. *Vand gør en oliebrand værre, fordi vandet synker ned og koger* forklarer noget. Et råd uden sit hvorfor gør ikke |
| 76 | Designsystemet er et projekt i løsningen, `src/Fundament.Design`: farver, skrift, ikoner, komponenter og svarformer. App'en har kun skærme og det, der kender barnets fremskridt. Figurer tegnes med `tools/figures`, som har de samme farver og de ting, der går igen. `/design` viser det hele i en udviklingsudgave | Det skal ikke bygges igen til hvert modul. Hver pakke af moduler havde sin egen udgave af det samme tegneværktøj, og de var ved at blive forskellige |
| 77 | Engelsk, tysk og fransk har hver sin stemme: Emma, Thorsten og Siwis. Nic læser alt det danske. Ordene mærkes `{en:…}`, `{de:…}` og `{fr:…}`, og uden lydfil læses teksten ikke op | Barnet lærer den udtale, det hører. En stemme, der er lavet til sproget, siger også enkelte ord rigtigt |
| 78 | En enhed henter lyd til alle fag, til en voksen slår et fag fra på forældresiden. På en side, der er åben for alle, vælger en voksen i stedet lyden til. Hentningen følger aldrig, hvad barnet åbner | Al lyden bliver flere hundrede MB. Blev den hentet, når et modul åbnes, kunne værten se, hvad barnet arbejder med, og det bryder ramme 1 |
| 79 | Platformen hedder *Fundament* (lukker spørgsmål F) | Navnet siger, hvad grafen viser: hvilket fundament hvert koncept står på. Adressen (35) og app'en bruger det allerede |
| 80 | Startskærmen har én ting at gå videre med og tre døre: *Alle fag*, *Mit træ* og målet (fire, hvis barnet har valgt både et mål og et enkelt emne). Fagene og de tre opslag ligger under *Alle fag*. Det store kort fører direkte ind i forklaringen, medmindre skærmen med spørgsmålet også fortæller, hvad emnet bruges til i målet. Er der kun ét barn på enheden, og er det begyndt, springes *Hvem er du?* over | Der var op til 27 ting at trykke på, og det nederste lå under kanten på en iPad. Barnet læste også det samme spørgsmål på to skærme i træk. Jo kortere der er fra appen åbnes til tanken, jo lettere er det selv at komme i gang |

### Kontrol af opgaver

```mermaid
flowchart LR
  U[Udkast] --> V{Automatisk validering}
  V -->|fejl| X[Afvist]
  V -->|ok, beregnelig| S{Skabelon godkendt?}
  V -->|ok, fakta| E{Opgave godkendt?}
  S -->|ja| D[Vises]
  E -->|ja| D
```

## Åbent

| # | Spørgsmål | Hvorfor det betyder noget | Forslag |
|---|---|---|---|
| A | Er kanterne i graferne rigtige? | De er fagligt begrundede, men ikke afprøvet på børn | Ret dem, når børnene sidder fast et uventet sted |
| E | Hvor kører den lokale model? | Den er valgfri, men kræver måske hjemmenetværket | Vent til efter første version |
