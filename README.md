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
- Pulciņu pievienošana, rediģēšana un deaktivizēšana
- Nodarbību grafika pārvaldība
- SQL Server LocalDB datu glabāšana lokālajā izstrādes vidē
- Sākotnējie dati no RJTC pulciņu saraksta Bauskas ielā 88

Lokālā datubāze: `PulciniRiga` ar SQL Server LocalDB instanci `MSSQLLocalDB`.