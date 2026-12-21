# Pulciņi Rīgā

Latvian extracurricular activity MVP built with React, ASP.NET Core and Entity Framework Core.

## Development

1. Start API:

```powershell
cd Pulcini.Api
dotnet run --launch-profile http
```

API: `http://localhost:5257`  
Swagger: `http://localhost:5257/swagger`

2. Start web app:

```powershell
cd Pulcini.Web
npm run dev
```

Web app: `http://localhost:5173`

## Features

- Paginated activity catalogue
- Search, category, age and weekday filters
- Activity detail view
- Add, edit and deactivate activity records
- Schedule management
- SQLite persistence for local development
- Seeded data from the RJTC Bauskas iela 88 timetable

The database file is `Pulcini.Api/pulcini.db`.