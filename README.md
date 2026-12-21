# Pulciņi Rīgā

Latviešu valodas MVP lietotne interešu izglītības pulciņu meklēšanai. Lietotne izveidota ar React, ASP.NET Core un Entity Framework Core.

## Izstrāde

1. Palaidiet API:

```powershell
cd Pulcini.Api
dotnet run --launch-profile http
```

API: `http://localhost:5257`  
Swagger: `http://localhost:5257/swagger`

2. Palaidiet tīmekļa lietotni:

```powershell
cd Pulcini.Web
npm run dev
```

Tīmekļa lietotne: `http://localhost:5173`

## Funkcionalitāte

- Pulciņu saraksts ar lapošanu
- Meklēšana pēc nosaukuma
- Filtri pēc kategorijas, vecuma un nedēļas dienas
- Pulciņa detalizēts skats
- Pulciņu pievienošana, rediģēšana un deaktivizēšana
- Nodarbību grafika pārvaldība
- SQLite datu glabāšana lokālajā izstrādes vidē
- Sākotnējie dati no RJTC pulciņu saraksta Bauskas ielā 88

Datubāzes fails: `Pulcini.Api/pulcini.db`.