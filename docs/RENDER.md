# Pulciņi Rīgā izvietošana Render

Render Blueprint izveido vienu Docker tīmekļa servisu, kas apkalpo React vietni, REST API un MCP, kā arī tam piesaistītu PostgreSQL datubāzi. Projekta `render.yaml` satur abu Render resursu konfigurāciju.

## Priekšnoteikumi

- Render konts un piekļuve GitHub repozitorijam `avjgit/mi-nd`.
- Izmaiņas, ieskaitot `render.yaml`, API PostgreSQL atbalstu un Dockerfile, ir jāpievieno un jāpublicē GitHub repozitorija zarā, no kura Render veiks izvietošanu.
- Pirms izvietošanas izvērtējiet bezmaksas plāna ierobežojumus zemāk.

## Izvietošana

1. Atveriet [Render Dashboard](https://dashboard.render.com/) un izvēlieties **New → Blueprint**.
2. Pievienojiet GitHub kontu, ja tiek prasīts, atlasiet `avjgit/mi-nd` un zaru ar `render.yaml`.
3. Pārskatiet Blueprint un izveidojiet resursus `pulcini-riga` un `pulcini-riga-db` Frankfurtē.
4. Kad Blueprint pieprasa `Admin__Password`, iestatiet vismaz 16 rakstzīmju administratora paroli. Neierakstiet to Git vai publiskos būvēšanas mainīgajos.
5. Sagaidiet, līdz Render pabeidz Docker būvēšanu un serviss kļūst pieejams. Render piešķirs HTTPS adresi `https://pulcini-riga.onrender.com` (ja nosaukums ir pieejams; citādi izmantojiet Render parādīto adresi).
6. Pārbaudiet `https://<servisa-adrese>/healthz`, `https://<servisa-adrese>/api/activities?page=1&pageSize=1`, `https://<servisa-adrese>/mcp` un administratora pieteikšanos. MCP klientā izmantojiet `https://<servisa-adrese>/mcp`.

Blueprint savieno datubāzi, iestata `Database__Provider=PostgreSQL` un ģenerē `Admin__SigningKey`. Lietotne un API ir vienā domēnā, tāpēc `VITE_API_URL` nav vajadzīgs. Izmaiņas atlasītajā Git zarā pēc tam var izvietot automātiski.

## Bezmaksas plāna ierobežojumi

Render bezmaksas tīmekļa serviss tiek apturēts pēc 15 minūtēm bez pieprasījumiem; pirmais pieprasījums pēc apturēšanas var gaidīt aptuveni minūti, kamēr serviss atkal startējas. Tam ir koplietota bezmaksas stundu un datu pārraides kvota.

Render bezmaksas PostgreSQL datubāze ir ierobežota līdz 1 GB un **beidzas 30 dienas pēc izveides**. Pēc 30 dienām datubāze nav pieejama; 14 dienu labvēlības periodā to var jaunināt uz maksas plānu, pēc tam dati tiek dzēsti. Bezmaksas datubāzei nav rezerves kopiju. Tāpēc šo konfigurāciju izmantojiet izmēģinājumam, nevis ilgtermiņa datu glabāšanai. Pirms termiņa beigām eksportējiet datus vai jauniniet datubāzi, ja vēlaties tos saglabāt. Pārbaudiet Render aktuālos nosacījumus un cenas.

## Datu bāzes piezīme

Ja datubāze ir tukša, API izveido shēmu un ielasa sākotnējo aktivitāšu katalogu no `Pulcini.Api/Data/pulcini-activities.json`. Pašreizējie lokālie SQL Server dati netiek automātiski kopēti uz Render PostgreSQL. Vides mainīgais `DATABASE_URL` Render PostgreSQL URL tiek pārveidots par Npgsql TLS savienojuma virkni. Lokālajai izstrādei un Azure SQL paliek SQL Server nodrošinātājs.
