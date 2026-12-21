# Izvietošana Azure vidē

## Arhitektūra

- React lietotne: Azure Static Web Apps
- ASP.NET Core REST API un MCP serveris: Azure Container Apps
- Dati: Azure SQL Database
- Veselības pārbaude: `GET /healthz`
- MCP transporta adrese: `/mcp`

## Pirms izvietošanas

1. Izveidojiet vai izvēlieties Azure abonementu un pārbaudiet pašreizējās cenas un bezmaksas piedāvājuma nosacījumus.
2. Izveidojiet Azure SQL serveri un datubāzi. Izvēlieties reģionu un vismazāko piemēroto datubāzes līmeni.
3. Atļaujiet savienojumu tikai no API izvietošanas tīkla vai lietojiet privātu savienojumu. Neatveriet SQL portu visam internetam.
4. API resursā konfigurējiet `ConnectionStrings__PulciniDatabase` kā Azure SQL savienojuma virkni ar TLS, piemēram, ar `Encrypt=True;TrustServerCertificate=False`. Paroli glabājiet Azure resursa noslēpumos, nevis Git, React mainīgajos vai šajā dokumentā.
5. Publicējiet API Docker konteineru ar `Pulcini.Api/Dockerfile`. Konteiners klausās 8080 portā.
6. Azure Container App iespējojiet publisku HTTPS ingress uz portu 8080, iestatiet `Cors__AllowedOrigins__0` uz precīzu Static Web Apps domēnu un pievienojiet `ConnectionStrings__PulciniDatabase` kā noslēpumu.
7. Pārbaudiet `https://<api-domēns>/healthz`, `https://<api-domēns>/api/activities?page=1&pageSize=1` un `https://<api-domēns>/mcp`.
8. Izveidojiet Azure Static Web App no GitHub repozitorija. Build iestatījumos norādiet lietotnes mapi `Pulcini.Web`, izvades mapi `dist` un build mainīgo `VITE_API_URL=https://<api-domēns>`.
9. Pievienojiet publicēto API domēnu MCP klientam kā `https://<api-domēns>/mcp`.

`VITE_API_URL` ir publiska pārlūka konfigurācija, nevis noslēpums. Nekad nelieciet tajā SQL savienojuma virkni vai paroles.

## Datu inicializācija

Pirmajā API palaišanas reizē EF Core izveido tabulas un importē pulciņus no `Data/pulcini-activities.json`, ja datubāze ir tukša. Jaunai Azure SQL datubāzei jābūt izveidotai pirms API palaišanas. Pirms atkārtotas izvietošanas saglabājiet datubāzes rezerves kopiju.

## Izmaksas un drošība

Azure cenas un bezmaksas kvotas mainās. Pirms resursu izveides pārbaudiet savam abonementam piemērojamos nosacījumus, izveidojiet budžeta brīdinājumu un pārbaudiet, vai datubāzes SKU automātiski nerada izdevumus ārpus plāna.

MCP rīki ir tikai lasāmi, taču tīmekļa API pašlaik ļauj publiski pievienot, rediģēt un deaktivizēt pulciņus. Pirms publiskas palaišanas ierobežojiet rakstīšanas endpointus ar autentifikāciju vai administrēšanas API atslēgu, glabājot noslēpumu tikai servera konfigurācijā. Neievietojiet noslēpumu React lietotnē.
