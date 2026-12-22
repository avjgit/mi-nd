# Lietotāja pamācība — Pulciņi Rīgā

## 1. Lietotnes atvēršana

**Pulciņi Rīgā** ir interešu izglītības pulciņu katalogs. Kataloga pārlūkošanai nav nepieciešams konts.

- Lokālā izstrādes versija: `http://localhost:5173` (React lietotne; API jādarbojas `http://localhost:5257`).
- Render publicētā versija: `https://pulcini-riga.onrender.com/`. Administratoram: precīza publiskā adrese ir atkarīga no izveidotā Render servisa nosaukuma - atveriet Render Dashboard, izvēlieties `pulcini-riga` tīmekļa servisu un izmantojiet tā norādīto `onrender.com` adresi.

Render bezmaksas tīmekļa serviss pēc neaktivitātes var būt apturēts. Pirmās lapas ielādes laikā pēc pauzes uzgaidiet, kamēr tas atkal startējas.

## 2. Pulciņu meklēšana un atlase

1. Sākumlapā meklēšanas laukā ievadiet pulciņa nosaukumu vai tā daļu. Meklēšana tiek veikta pēc nosaukuma, pedagoga vai apraksta.
2. Izmantojiet filtrus, lai sašaurinātu rezultātus:
   - **Kategorija** — izvēlieties pulciņa kategoriju.
   - **Vecums** — ievadiet bērna vecumu gados (no 1 līdz 100).
   - **Nedēļas diena** — izvēlieties nodarbību dienu.
3. Rezultāti atjaunojas, mainot meklēšanas tekstu vai filtru. Filtri tiek piemēroti kopā.
4. Nospiediet **Notīrīt filtrus**, lai noņemtu atlasi un sāktu no jauna.
5. Ja rezultātu ir vairāk par vienu lapu, izmantojiet **Iepriekšējā** un **Nākamā** pogas.

Ja piemērotu pulciņu nav, pārbaudiet meklēšanas pareizrakstību un noņemiet dažus filtrus.

## 3. Pulciņa informācijas apskate

Pulciņu kartītē ir redzama kategorija, vecuma informācija, adrese un daļa no grafika. Nospiediet **Skatīt pulciņu**, lai atvērtu detalizētu skatu.

Detalizētajā skatā, ja informācija ir pieejama, var apskatīt:

- iestādi, adresi un telpu;
- pedagogu un kontaktinformāciju;
- vecuma ierobežojumus un maksu;
- nodarbību nedēļas dienas un laikus;
- avota pārbaudes datumu un saiti uz avotu.

Lauks, kuram nav ievadītas vērtības, var netikt parādīts. Maksa vai vecuma ierobežojums, kas nav norādīts, nenozīmē, ka pakalpojums ir bez maksas vai pieejams jebkurā vecumā — sazinieties ar iestādi.

## 4. Administratora pieteikšanās

Publiskie apmeklētāji var skatīt katalogu. Pulciņu pievienošanai un mainīšanai jāpiesakās ar administratora kontu.

1. Nospiediet **Administratora pieteikšanās**.
2. Ievadiet lietotājvārdu un paroli, ko lietotnes administrators konfigurējis servera vidē.
3. Nospiediet **Pieteikties**.
4. Pēc veiksmīgas pieteikšanās lapas galvenē redzams administratora lietotājvārds un administrēšanas darbības.

Lietotne pati nepiešķir vai neatjauno paroles. Ja pieteikšanās neizdodas, sazinieties ar lietotnes administratoru. Paroli nevajag sūtīt citiem vai ievietot publiskos ziņojumos.

Piekļuves pilnvara derīga līdz 8 stundām un tiek glabāta tikai pārlūka atmiņā. Pēc lapas pārlādes vai sesijas beigām piesakieties vēlreiz.

## 5. Pulciņa pievienošana

1. Piesakieties administratora kontā.
2. Nospiediet **+ Pievienot pulciņu**.
3. Aizpildiet pulciņa nosaukumu un pieejamo informāciju.
4. Izvēlieties kategoriju un iestādi.
5. Ja zināms, norādiet grupu, telpu, pedagogu, vecuma robežas, maksu, kontaktus, aprakstu un informācijas avota URL.
6. Norādiet avota pārbaudes datumu, ja tas ir zināms.
7. Sadaļā **Grafiks** nospiediet **+ Pievienot dienu**, izvēlieties nedēļas dienu un ievadiet sākuma un beigu laiku. Atkārtojiet, ja pulciņam ir vairākas nodarbības.
8. Pārbaudiet informāciju un nospiediet **Pievienot pulciņu**.

Nosaukums ir obligāts. Beigu laikam jābūt vēlākam par sākuma laiku, vecuma minimums nedrīkst pārsniegt maksimumu un cena nevar būt negatīva. Ja dati nav derīgi, lietotne parāda kļūdas paziņojumu; izlabojiet laukus un mēģiniet vēlreiz.

## 6. Pulciņa rediģēšana vai deaktivizēšana

### Rediģēšana

1. Piesakieties administratora kontā.
2. Atveriet attiecīgā pulciņa detalizēto skatu.
3. Nospiediet **Rediģēt**.
4. Veiciet nepieciešamās izmaiņas, tai skaitā pievienojiet vai noņemiet grafika ierakstus.
5. Nospiediet **Saglabāt izmaiņas**.

### Deaktivizēšana

1. Piesakieties administratora kontā un atveriet pulciņa detalizēto skatu.
2. Nospiediet **Deaktivizēt**.
3. Apstipriniet darbību pārlūka jautājumā.

Deaktivizēts pulciņš tiek paslēpts publiskajā katalogā, bet ieraksts netiek fiziski dzēsts no datubāzes. MCP meklēšanas rīki arī atgriež tikai aktīvos pulciņus.

## 7. Pulciņu meklēšana ar MCP saderīgā asistentā

MCP ļauj saderīgam asistentam nolasīt kataloga informāciju. MCP servera adrese ir:

```text
https://pulcini-riga.onrender.com/mcp
```

Aizstājiet vietturi ar precīzu servisa HTTPS adresi no Render Dashboard. Lokālai pārbaudei izmantojiet `http://localhost:5257/mcp`.

MCP klienta iestatīšanas nosaukumi un izvēlnes dažādās lietotnēs atšķiras. Pievienojiet jaunu pielāgotu MCP serveri/connector, norādiet iepriekš minēto adresi un izpildiet klienta savienojuma apstiprināšanas soļus. Ja klients neatbalsta attālo Streamable HTTP transportu, ar šo adresi tas savienoties nevarēs.

Varat uzdot, piemēram, šādus jautājumus:

- “Atrodi robotikas pulciņus bērnam 9 gadu vecumā.”
- “Kādi pulciņi notiek otrdienās?”
- “Atrodi pulciņus, kas sākas ceturtdien pēc plkst. 16:00.”
- “Parādi pulciņa informāciju ar ID 12.”
- “Kādas kategorijas ir pieejamas katalogā?”

MCP rīki ir tikai lasīšanai. Tie nepievieno, nerediģē un nedeaktivizē pulciņus. Lai izmaiņas būtu redzamas, asistentam jāveic jauns pieprasījums; asistenta iepriekšējās sarunas atbildes var neatjaunoties automātiski.

Pieejamie MCP rīki:

| Rīks | Ko tas dara |
|---|---|
| `search_activities` | Meklē pēc teksta, kategorijas, vecuma un nedēļas dienas. |
| `get_activity_details` | Atgriež detalizētu informāciju pēc pulciņa ID. |
| `get_categories` | Parāda pieejamās kategorijas. |
| `find_activities_by_schedule` | Meklē pēc nedēļas dienas, sākuma laika un, ja norādīts, vecuma. |

## 8. Biežākās problēmas

| Problēma | Ko darīt |
|---|---|
| Render lapa ielādējas lēni vai sākumā rāda gaidīšanas lapu | Uzgaidiet, kamēr bezmaksas serviss pamostas, pēc tam atsvaidziniet lapu. |
| Katalogā nav rezultātu | Noņemiet dažus filtrus, pārbaudiet vecumu un meklēšanas tekstu. |
| Lapa rāda kļūdu vai katalogs neielādējas | Pārbaudiet interneta savienojumu un mēģiniet vēlreiz; ja kļūda turpinās, sazinieties ar administratoru. |
| Neizdodas pieteikties | Pārbaudiet lietotājvārdu un paroli. Pēc vairākiem neveiksmīgiem mēģinājumiem uzgaidiet minūti un mēģiniet vēlreiz. |
| Pēc lapas pārlādes vairs nevar rediģēt | Piesakieties administratora kontā vēlreiz. |
| Neizdodas saglabāt pulciņu | Izlasiet kļūdas paziņojumu, pārbaudiet obligāto nosaukumu, vecuma robežas, cenu un grafika laikus. |
| MCP asistents neatrod pulciņus vai savienojumu | Pārbaudiet MCP URL, klienta savienojuma statusu un uzdodiet jaunu jautājumu. Pārliecinieties, ka datu ieraksts ir aktīvs. |
| `/healthz` atgriež `503` | API nevar piekļūt datubāzei; tas jānovērš lietotnes administratoram Render konfigurācijā. |

## 9. Datu aktualitāte un ierobežojumi

Katalogā sākotnēji ir 133 no projekta datu kopas ielādēti Rīgas Jauniešu tehniskā centra pulciņi. Dati netiek automātiski sinhronizēti ar ārēju avotu, tāpēc pārbaudiet informāciju pie pašas iestādes. Katalogs nav visu Rīgas pulciņu saraksts.

Ja lietotne darbojas Render bezmaksas plānā, tīmekļa serviss var aiziet miega režīmā. Render bezmaksas PostgreSQL datubāzei ir ierobežots termiņš un nav rezerves kopiju; ilgtermiņa datu saglabāšanai nepieciešams savlaicīgi eksportēt datus vai izvēlēties atbilstošu maksas plānu. Detalizēta informācija ir [Render izvietošanas rokasgrāmatā](RENDER.md).
