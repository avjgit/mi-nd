# Pulciņi Rīgā

Lietotne interešu izglītības pulciņu meklēšanai. Lietotne izveidota ar React, ASP.NET Core un Entity Framework Core.

## Izstrāde

Visual Studio:

1. Atveriet `Pulcini.slnx`.
2. Izvēlieties `Pulcini.Api` kā palaižamo projektu.
3. Nospiediet `F5`.

Datubāze tiek izveidota automātiski SQL Server LocalDB instancē `MSSQLLocalDB`.

1. Palaidiet API ar komandrindu:

```powershell
cd Pulcini.Api
dotnet run --launch-profile http
```

API: `http://localhost:5257`  
Swagger: `http://localhost:5257/swagger`  
MCP serveris: `http://localhost:5257/mcp`

### MCP rīki

MCP serveris izmanto tos pašus SQL Server datus un nodrošina tikai lasāmas darbības:

- `search_activities` — meklē pulciņus pēc nosaukuma, kategorijas, vecuma un nedēļas dienas.
- `get_activity_details` — atgriež pilnu pulciņa informāciju pēc ID.
- `get_categories` — parāda pieejamās kategorijas.
- `find_activities_by_schedule` — atrod pulciņus pēc dienas, sākuma laika un vecuma.

Vietējai pārbaudei MCP klientam norādiet `http://localhost:5257/mcp`. Lai tam pieslēgtos no ārēja klienta vai cita datora, serveris vispirms jāpublicē internetā ar HTTPS adresi, piemēram, `https://<jūsu-domēns>/mcp`.

2. Palaidiet tīmekļa lietotni PowerShell terminālī:

```powershell
cd Pulcini.Web
npm.cmd run dev
```

Tīmekļa lietotne: `http://localhost:5173`

## Funkcionalitāte

- Pulciņu saraksts ar lapošanu
- Meklēšana pēc nosaukuma
- Filtri pēc kategorijas, vecuma un nedēļas dienas
- Pulciņa detalizēts skats
- Pulciņu pievienošana, rediģēšana un deaktivizēšana (ar administratora kontu)
- Nodarbību grafika pārvaldība
- SQL Server LocalDB datu glabāšana lokālajā izstrādes vidē
- Sākotnējie dati no RJTC pulciņu saraksta Bauskas ielā 88

Lokālā datubāze: `PulciniRiga` ar SQL Server LocalDB instanci `MSSQLLocalDB`.

Administratora konts tiek konfigurēts API vides noslēpumos — Entra ID un Azure portāls nav nepieciešams. Lokālās palaišanas un Azure CLI noslēpumu konfigurācijas norādes ir [Azure rokasgrāmatā](docs/AZURE.md#viena-administratora-konts).

## Dokumentācija

Projekta prezentācija ir [Pulciņi Rīgā noslēguma darba prezentācija](Pulcini_Riga_prezentacija.pptx). MI darba gaitā izmantotās uzvednes apkopotas [uzvedņu žurnālā](uzvednes.md). Lietotāju darbības ir aprakstītas [lietotāja pamācībā](docs/LIETOTAJA_PAMACIBA.md). Sistēmas arhitektūra, datu modelis, API, MCP rīki, drošība un pārbaudes ir aprakstītas [tehniskajā aprakstā](docs/TEHNISKAIS_APRAKSTS.md).

Render izvietošanas instrukcijas, Blueprint konfigurācija un bezmaksas plāna ierobežojumi aprakstīti [Render izvietošanas rokasgrāmatā](docs/RENDER.md). Azure izvietošanas informācija pieejama [Azure rokasgrāmatā](docs/AZURE.md).
