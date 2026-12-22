# MI uzvedņu žurnāls — Pulciņi Rīgā

## Projekts

**Pulciņi Rīgā** — interešu izglītības pulciņu katalogs ar React tīmekļa lietotni, ASP.NET Core API un MCP serveri.

## Izmantotais MI rīks

Microsoft Copilot saruna un IDE palīgs.

> **Piezīme par uzvedņu precizitāti:** žurnālā apkopotas galvenās projekta sarunās izmantotās uzvednes. Vecāko sarunu pilns teksts vairs nav pieejams šajā kontekstā, tāpēc attiecīgās uzvednes ir pēc satura pārfrāzētas, nevis pasniegtas kā burtiski citāti. Lietotāja šeit iesūtītā MCP pārbaudes uzvedne ir saglabāta precīzi.

## 1. Tēmas izvēle un plānošana

### Uzvedne

> “Can you see this discussion with Copilot?”

Pēc tam lietotājs noteica plānošanas secību:

> “do not build first, lets plan”

Piezīme: daļu uzvedņu (vairāk sākumā) rakstīju angliski, lai taupītu tokenus 

### Darba virziens

Tika precizēts projekta mērķis, funkcijas, tehnoloģijas un izstrādes soļi. Plāns paredzēja Rīgas interešu izglītības pulciņu katalogu ar pārlūkošanu, meklēšanu un filtriem, detalizētu skatu, datu rediģēšanu un MCP piekļuvi.

## 2. Lietotnes izstrāde

Tālāk minētās uzvednes ir pēc sarunu satura pārfrāzēti piemēri.

- Izveido React tīmekļa lietotni pulciņu katalogam ar latviešu saskarni, sarakstu, detalizētu skatu un meklēšanu.
- Pievieno filtrus pēc kategorijas, bērna vecuma un nodarbību nedēļas dienas, kā arī lapošanu.
- Izveido ASP.NET Core API un EF Core datu modeli pulciņiem, kategorijām, iestādēm un nodarbību grafikiem.
- Ielādē sākotnējo pulciņu kopu no projekta datu faila un nodrošini, ka publiskajā katalogā redzami tikai aktīvie ieraksti.
- Pievieno administratora iespēju pulciņus izveidot, rediģēt un deaktivizēt; pārbaudi datus servera pusē.

### Rezultāts

Izveidota React/Vite/TypeScript lietotne un .NET 10 ASP.NET Core API. Sākotnējā datu kopā ir 133 Rīgas Jauniešu tehniskā centra pulciņi. Lokālajai izstrādei izmantots SQL Server LocalDB.

## 3. MCP serveris un pārbaude

MCP servera darbības izstrādei izmantoti šādi pārfrāzēti uzvedņu piemēri:

- Pievieno API read-only MCP serveri, kas izmanto to pašu datubāzi un ir pieejams pa HTTP.
- Izveido MCP rīkus pulciņu meklēšanai pēc nosaukuma, kategorijas, vecuma un nedēļas dienas, detalizētas informācijas iegūšanai, kategoriju uzskaitīšanai un meklēšanai pēc grafika.
- Pārbaudi, vai MCP endpoint `http://localhost:5257/mcp` ir sasniedzams un atbalsta inicializācijas protokolu.

### MCP klienta pārbaudes uzvednes

1. **Precīzs lietotāja iesūtītais pieprasījums:**

   > “can you connect to http://localhost:5257/mcp?”

   Sarunas gaitā endpoint sākotnēji atbildēja, ka trūkst MCP protokola galvenes. Pēc atkārtota pieprasījuma ar `Accept: application/json, text/event-stream` tika apstiprināts savienojums, serveris `Pulcini.Api 1.0.0.0`, MCP protokols `2025-03-26` un rīku iespējas.

2. **Pārfrāzēti funkcionālo MCP rīku pārbaudes jautājumi:**
   - Atrodi robotikas pulciņus bērnam 9 gadu vecumā.
   - Kādas kategorijas ir pieejamas katalogā?
   - Atrodi pulciņus otrdienā pēc plkst. 16:00.
   - Parādi pulciņa pilno informāciju pēc tā ID.

MCP rīki ir paredzēti tikai lasīšanai; datu izmaiņas veic administratora REST API.

## 4. Autentifikācija un piekļuves tiesības

Pēc lēmuma vienkāršot autentifikāciju izmantotas šādas pēc satura pārfrāzētas uzvednes:

- Aizsargā pulciņu pievienošanas, rediģēšanas un deaktivizēšanas API darbības ar vienu konfigurējamu administratora kontu; publisko lasīšanu un MCP atstāj bez pieteikšanās.
- Ievies administratora pieteikšanās endpointu, īslaicīgu parakstītu JWT, rakstīšanas politiku un pieteikšanās mēģinājumu ierobežojumu.
- Glabā administratora akreditācijas datus un parakstīšanas atslēgu ārpus avota koda, izmantojot lokāli .NET User Secrets un izvietojumā vides konfigurāciju.

### Rezultāts

Rakstīšanas endpointi pieprasa administratora pilnvaru ar atbilstošu lomu un tvērumu. Publiskā kataloga un MCP lasīšana paliek pieejama bez autentifikācijas. Noslēpumu vērtības šajā žurnālā netiek iekļautas.

## 5. Publicēšana un kļūdu novēršana

### Azure mēģinājumi

Lietotāja pieprasījuma formulējums:

> “ok lets deploy the app to azure”

Tika izvērtēta App Service un PostgreSQL/SQL izvietošanas pieeja, taču Azure resursu izveidi neizdevās sākt, jo CLI piekļuvei tika pieprasīta atkārtota MFA autentifikācija un tenant pieteikšanās saskārās ar personīgā Microsoft konta/tenant ierobežojumu. Šīs problēmas nav lietotnes koda kļūdas; Azure izvietojums netika apstiprināts kā pabeigts.

### Render virziens

Lietotāja pieprasījuma formulējums:

> “lets try this Render”

Pēc tā tika sagatavots Render Blueprint ar Docker tīmekļa servisu un PostgreSQL, kā arī PostgreSQL/Npgsql atbalsts, saglabājot SQL Server lokālajai videi.

### Kļūdas žurnāls

1. **MCP pārbaude bez nepieciešamās `Accept` galvenes**
   - **Kas notika:** pirmais inicializācijas pieprasījums tika noraidīts ar paziņojumu par trūkstošām MCP protokola galvenēm.
   - **Risinājums:** atkārtoti nosūtīts JSON-RPC pieprasījums ar `Accept: application/json, text/event-stream`; MCP inicializācija tika apstiprināta.

2. **Render PostgreSQL starta kļūda — `trusted_connection`**
   - **Kas notika:** Npgsql mēģināja interpretēt lokālo SQL Server LocalDB savienojuma virkni, kurā ir SQL Server parametrs `Trusted_Connection`.
   - **Risinājums:** PostgreSQL konfigurācijā vispirms tiek izmantots Render `DATABASE_URL`, bet SQL Server konfigurācija paliek lokālajam/SQL Server režīmam. Pēc labojuma API Release būvējums un solution test komanda izpildījās veiksmīgi; lokālā pārbaude apstiprināja, ka Npgsql parsē PostgreSQL URL un sāk savienojumu.

3. **Azure piekļuves/MFA šķērslis**
   - **Kas notika:** Azure resursu grupas izveide tika noraidīta, jo vadības plaknes pieprasījums prasīja atkārtotu MFA autentifikāciju; turpmākajā pieteikšanās plūsmā radās personīgā Microsoft konta un tenant ierobežojums.
   - **Risinājums/statuss:** tika izskatīti konta un MFA novēršanas soļi. Azure resursi netika izveidoti, tāpēc izvietošana tika pārorientēta uz Render.

## 6. Dokumentācijas un prezentācijas uzvednes

Pēc satura pārfrāzēti darba pieprasījumi:

- Sagatavo projekta tehnisko aprakstu latviešu valodā, izmantojot pārbaudīto koda bāzi.
- Izveido lietotāja pamācību ar kataloga lietošanu, administratora darbībām un MCP savienojumu.
- Izveido noslēguma darba prezentāciju par projektu, izmantojot iepriekš ģenerēto dokumentāciju.
- Uzskaiti projektā pieejamos MCP rīkus un izskaidro to darbību.

## 7. MI izmantošanas secinājumi

MI tika izmantots plānošanā, koda un dokumentācijas izstrādē, kļūdu analīzē un MCP pārbaudēs. Piedāvātais kods tika pārbaudīts ar API un frontend būvējumiem, konfigurācijas validāciju un praktiskiem savienojuma mēģinājumiem. Atsevišķs automatizēts testprojekts risinājumā pašlaik nav.

Izstrāde parādīja, ka MI ieteikumi jāpārbauda faktiskajā izpildes vidē: piemēram, MCP savienojumam bija vajadzīgas protokola galvenes, bet Render PostgreSQL konfigurācijai — atbilstošs datubāzes URL, nevis LocalDB savienojuma virkne. Gala arhitektūras un izvietošanas izvēles pieņēma lietotājs.
