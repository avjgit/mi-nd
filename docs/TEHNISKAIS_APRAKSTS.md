# Tehniskais apraksts — Pulciņi Rīgā

## 1. Projekta mērķis

**Pulciņi Rīgā** ir tīmekļa katalogs, kurā vecāki un bērni var atrast interešu izglītības nodarbības Rīgā. Lietotne ļauj pārlūkot un filtrēt pulciņus, apskatīt to informāciju un grafikus, kā arī administratoram pievienot, rediģēt un deaktivizēt ierakstus. Tos pašus kataloga datus var lasīt arī ar MCP (Model Context Protocol) saderīgs mākslīgā intelekta klients.

Sākotnējais datu kopums satur 133 Rīgas Jauniešu tehniskā centra pulciņus, kuru norādītā adrese ir Bauskas iela 88, Rīgā. Sākotnējie dati ir projekta JSON failā; tas nav ārēja reģistra tiešsaistes savienojums un dati netiek automātiski atjaunoti.

## 2. Izmantotās tehnoloģijas

| Tehnoloģija | Pielietojums |
|---|---|
| C# un .NET 10 | API, lietotnes serveris un MCP serveris |
| ASP.NET Core | HTTP API, autentifikācija un React statisko failu apkalpošana |
| Entity Framework Core | Datubāzes piekļuves un objektu-relāciju kartēšana |
| SQL Server un LocalDB | Lokālā izstrāde; pieejams arī SQL Server izvietošanas variants |
| PostgreSQL un Npgsql EF Core nodrošinātājs | Render izvietošanas konfigurācijā paredzētais datu glabāšanas variants |
| React 19, TypeScript un Vite | Tīmekļa lietotāja saskarne un tās būvēšana |
| React Router | Navigācija starp kataloga, detaļu un administrēšanas skatiem |
| Model Context Protocol SDK | MCP rīku publicēšana HTTP transportā |
| Docker | API un React lietotnes apvienota būvēšana izvietošanai |
| Render Blueprint (`render.yaml`) | Render tīmekļa servisa un PostgreSQL resursa konfigurācija |
| Git un GitHub | Pirmkods un versiju kontrole |

## 3. Sistēmas arhitektūra

Sistēma sastāv no trim loģiskām daļām:

1. **React tīmekļa lietotne** — katalogs, meklēšana, filtri, detalizēta informācija un administratora veidlapas.
2. **ASP.NET Core API un MCP serveris** — kopīgs servera process, kas apkalpo REST pieprasījumus, autentifikāciju, MCP rīkus un React statiskos failus.
3. **Relāciju datubāze** — pulciņu, kategoriju, iestāžu un grafiku glabāšana.

Pārlūks saņem React lietotni no tā paša servera, uz kuru sūta API pieprasījumus. Izvietojot tās vienā domēnā, API adrese tiek noteikta no pašreizējās lapas adreses; atsevišķs `VITE_API_URL` nav nepieciešams. MCP klienti pieslēdzas servera `/mcp` adresei. REST API un MCP izmanto vienu un to pašu datubāzi.

Render konfigurācijā Docker attēls tiek būvēts divos posmos: Node.js posmā tiek uzbūvēta React lietotne, bet .NET posmā tiek publicēts API un React būvēšanas faili tiek iekopēti servera `wwwroot` mapē. `render.yaml` paredz Render tīmekļa servisu un tam piesaistītu PostgreSQL datubāzi Frankfurtē.

## 4. Datu modelis

Datu modelī ir četras galvenās entītijas:

| Entītija | Nozīme un būtiskākie lauki |
|---|---|
| `Category` (kategorija) | Identifikators un kategorijas nosaukums. Nosaukums ir unikāls. |
| `Institution` (iestāde) | Identifikators, nosaukums, adrese un izvēles kontaktinformācija. Nosaukums ir unikāls. |
| `Activity` (pulciņš) | Nosaukums, grupa, telpa, pedagogs, apraksts, vecuma robežas, maksa, kontaktinformācija, avota URL, pārbaudes datums un aktīvuma statuss. Atsaucas uz kategoriju un iestādi. |
| `ActivitySchedule` (grafiks) | Nedēļas diena, sākuma un beigu laiks. Katrs grafika ieraksts pieder vienam pulciņam. |

Attiecības:

- Vienai kategorijai var būt vairāki pulciņi (1:N).
- Vienai iestādei var būt vairāki pulciņi (1:N).
- Vienam pulciņam var būt vairāki grafika ieraksti (1:N).
- Dzēšot pulciņu datubāzē, tā grafika ieraksti tiek kaskadēti dzēsti; kategorijas un iestādes saites ir ierobežotas ar `Restrict`.

EF Core konfigurē cenu kā `decimal(10,2)`. Lietotnes dzēšanas darbība pulciņu fiziski neizdzēš — tā iestata `IsActive=false`. Publiskie kataloga vaicājumi rāda tikai aktīvos ierakstus.

## 5. Tīmekļa lietotnes funkcionalitāte

- Pulciņu saraksts ar lapošanu.
- Meklēšana pēc nosaukuma, pedagoga vai apraksta.
- Filtrēšana pēc kategorijas, bērna vecuma un nedēļas dienas.
- Pulciņa detalizētas informācijas, kontaktu, avota un grafika apskate.
- Administratora pieteikšanās.
- Pulciņu pievienošana, rediģēšana un deaktivizēšana.
- Nodarbību grafiku pārvaldīšana pulciņa formā.
- Saskarne un paziņojumi latviešu valodā.

## 6. REST API

| Metode un adrese | Piekļuve | Apraksts |
|---|---|---|
| `GET /api/activities` | Publiska | Aktīvo pulciņu saraksts; atbalsta `search`, `category`, `age`, `weekday`, `page` un `pageSize`. Lapas izmērs ir no 1 līdz 50. |
| `GET /api/activities/{id}` | Publiska | Viena aktīva pulciņa informācija pēc ID. |
| `GET /api/activities/categories` | Publiska | Kategoriju saraksts. |
| `GET /api/activities/institutions` | Publiska | Iestāžu saraksts. |
| `POST /api/admin/login` | Publiska, ierobežots mēģinājumu skaits | Pārbauda administratora akreditācijas datus un atgriež JWT piekļuves pilnvaru. |
| `POST /api/activities` | Administratora pilnvara | Izveido pulciņu un tā grafiku. |
| `PUT /api/activities/{id}` | Administratora pilnvara | Atjaunina pulciņu un tā grafiku. |
| `DELETE /api/activities/{id}` | Administratora pilnvara | Deaktivizē pulciņu. |
| `GET /healthz` | Publiska | Pārbauda, vai API var sasniegt datubāzi; atgriež `503`, ja savienojums nav pieejams. |

API servera pusē pārbauda ievaddatus, tostarp vecuma diapazonu, cenu, saistītās kategorijas un iestādes esamību, kā arī grafika laikus. Kļūdainiem pieprasījumiem tiek atgriezts atbilstošs HTTP kļūdas statuss un paziņojums.

## 7. MCP serveris

MCP serveris izmanto Streamable HTTP transportu bez stāvokļa saglabāšanas un publicē rīkus adresē `/mcp`. MCP funkcionalitāte ir tikai lasīšanai paredzēta; datu izmaiņas veic tikai aizsargātie REST API galapunkti.

| Rīks | Galvenie parametri | Apraksts |
|---|---|---|
| `search_activities` | `search`, `category`, `age`, `weekday`, `limit` | Meklē aktīvos pulciņus pēc teksta, kategorijas, vecuma un nedēļas dienas. |
| `get_activity_details` | `activityId` | Atgriež viena aktīva pulciņa pilnu informāciju pēc ID. |
| `get_categories` | — | Atgriež visas datubāzē reģistrētās kategorijas. |
| `find_activities_by_schedule` | `weekday`, `timeAfter`, `age`, `limit` | Meklē pulciņus norādītajā nedēļas dienā un, ja norādīts, sākuma laikā vai vēlāk. |

Meklēšanas rīki pieņem ne vairāk kā 50 rezultātus vienā atbildē, pārbauda norādīto vecumu un latvisko nedēļas dienas nosaukumu. Rīki atgriež JSON tekstu ar rezultātiem vai saprotamu kļūdas/rezultātu neesamības paziņojumu.

## 8. Autentifikācija un drošība

- Lasīšanas REST galapunkti un MCP rīki ir publiski pieejami.
- Rakstīšanas REST galapunktiem obligāta autentifikācija un `ActivityEditors` politika: JWT jāietver administratora loma `Pulcini.Admin` un tvērums `Activities.Write`.
- Administratora lietotājvārds, parole un JWT parakstīšanas atslēga tiek ielādēta servera konfigurācijā (`Admin__Username`, `Admin__Password`, `Admin__SigningKey`). Ražošanas vidē lietotne atsakās startēt, ja vērtības nav konfigurētas vai parole ir īsāka par 16 rakstzīmēm.
- Pieteikšanās izdod HMAC-SHA256 parakstītu JWT, kas derīgs 8 stundas. Parakstīšanas atslēgai jābūt vismaz 32 baitus garai.
- Pieteikšanās ir ierobežota līdz pieciem mēģinājumiem minūtē no vienas IP adreses.
- Paroles salīdzināšana serverī izmanto nemainīga laika salīdzināšanu, lai mazinātu laika analīzes risku.
- Tīmekļa klients piekļuves pilnvaru glabā tikai JavaScript atmiņā. Lapas pārlāde beidz sesiju un prasa administratoram pieteikties vēlreiz.
- Noslēpumus nedrīkst ievietot pirmkodā, Git repozitorijā vai publiskos `VITE_` mainīgajos. Render ģenerē JWT parakstīšanas atslēgu; administratora paroli iestata kā Render noslēpumu.
- Datu bāzes savienojumam jāizmanto Render privātajam tīklam paredzētā `DATABASE_URL` vai konfigurēta SQL Server savienojuma virkne. PostgreSQL savienojumam no Render URL tiek izveidota Npgsql TLS savienojuma virkne.

## 9. Datu inicializācija un konfigurācija

Pirmajā API palaišanas reizē `SeedData` izsauc EF Core `EnsureCreated`, lai izveidotu trūkstošo datubāzes shēmu. Ja tabulā ir kaut viens pulciņš, sākotnējo datu ielāde tiek izlaista. Ja pulciņu nav, API nolasa `Pulcini.Api/Data/pulcini-activities.json`, izveido kategorijas, iestādi, pulciņus un derīgos grafika ierakstus.

Pašreizējā sākotnējās shēmas izveide izmanto `EnsureCreated`, nevis versētas EF Core datubāzes migrācijas. Esošas shēmas attīstīšanai nākotnē jāplāno migrāciju ieviešana; `EnsureCreated` nav paredzēts esošas shēmas pakāpeniskai atjaunināšanai.

Datu bāzes nodrošinātāju izvēlas ar `Database__Provider`:

- Neuzstādot mainīgo, tiek izmantots SQL Server (`SqlServer`) — lokālai izstrādei pēc noklusējuma LocalDB.
- Render Blueprint iestata `Database__Provider=PostgreSQL` un piesaista `DATABASE_URL` no Render PostgreSQL resursa.
- SQL Server izvietojumā jākonfigurē `ConnectionStrings__PulciniDatabase`.

## 10. Lokālā palaišana un pārbaude

### API

Visual Studio atveriet `Pulcini.slnx`, kā palaižamo projektu izvēlieties `Pulcini.Api` un palaidiet ar F5. Vai PowerShell terminālī:

```powershell
cd Pulcini.Api
dotnet run --launch-profile http
```

Pēc projekta palaišanas API ir pieejams `http://localhost:5257`, Swagger — `http://localhost:5257/swagger`, MCP — `http://localhost:5257/mcp`.

### React lietotne

Atsevišķā terminālī:

```powershell
cd Pulcini.Web
npm.cmd ci
npm.cmd run dev
```

Vite izstrādes serveris ir pieejams `http://localhost:5173` un lokāli API pieprasījumus nosūta uz `http://localhost:5257`.

Lokālā administratora konta noslēpumus glabā .NET User Secrets, nevis repozitorijā. MCP klientam norādiet vietējo `http://localhost:5257/mcp` adresi.

### Pārbaudes

Projektam pārbaudīti API Release būvējums (`dotnet build Pulcini.Api/Pulcini.Api.csproj -c Release`) un React būvējums (`npm.cmd run build`). Izpildīta arī komanda `dotnet test Pulcini.slnx -c Release --no-restore`, taču pašreizējā risinājumā nav atsevišķa testprojekta, tāpēc tas nav uzskatāms par uzvedības testu kopas izpildi. Frontend koda pārbaudē ir fiksēts esošs `react(set-state-in-effect)` brīdinājums failā `src/App.tsx`; tas neaptur būvēšanu. PostgreSQL `DATABASE_URL` konfigurācija lokāli pārbaudīta, palaižot API pret apzināti nepieejamu testa adresi: Npgsql sasniedza savienojuma mēģinājumu, bet pilna mākoņdatubāzes integrācijas pārbaude ar šo testu netika veikta.

## 11. Izvietošana Render vidē

Projekta saknes `render.yaml` apraksta vienu Render Docker tīmekļa servisu ar React vietni, REST API un MCP, kā arī PostgreSQL datubāzi. Render izmanto GitHub repozitorijā publicēto zaru, kurā atrodas Blueprint un PostgreSQL atbalsta izmaiņas. Pēc Blueprint sinhronizācijas galīgo servisa URL un izvietošanas žurnālus skatiet Render Dashboard; šajā dokumentā konkrēta publiskā adrese netiek pieņemta.

Izvietošanas soļi un vides mainīgo konfigurācija ir aprakstīta [Render izvietošanas rokasgrāmatā](RENDER.md).

Render bezmaksas plāna ierobežojumi jāņem vērā:

- bezmaksas tīmekļa serviss tiek apturēts pēc 15 minūtēm bez pieprasījumiem, un pirmais pieprasījums pēc tam var aizkavēties, kamēr serviss startējas;
- bezmaksas PostgreSQL datubāzei ir 1 GB ierobežojums un tā beidzas 30 dienas pēc izveides; datu saglabāšanai tā savlaicīgi jājaunina uz maksas plānu vai dati jāeksportē;
- bezmaksas PostgreSQL nav rezerves kopiju, tādēļ bezmaksas datubāze paredzēta demonstrēšanai un izmēģināšanai, nevis ilgtermiņa datu glabāšanai.

Pirms publicēšanas pārbaudiet Render aktuālos bezmaksas plāna noteikumus un cenas.

## 12. Ierobežojumi un turpmākā attīstība

- Sākotnējais katalogs aptver tikai projekta datu kopā iekļautos pulciņus; tas nav pilns visu Rīgas pulciņu saraksts.
- Sākotnējie dati tiek ielādēti no statiska JSON faila un netiek automātiski sinhronizēti ar avotu.
- Administratoram ir viens koplietots konts; nav individuālu lietotāju, lomu pārvaldības vai darbību audita.
- MCP nodrošina tikai lasīšanas rīkus; datu izmaiņas jāveic tīmekļa lietotnē ar administratora kontu.
- Render bezmaksas resursiem ir aukstās palaišanas, stundu kvotas un datubāzes termiņa ierobežojumi.
- Datubāzes shēmas izmaiņām jāievieš EF Core migrācijas, pirms turpmāk tiek mainīts modelis.
