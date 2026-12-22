# Izvietošana Azure vidē

## Arhitektūra

- React lietotne: Azure Static Web Apps
- ASP.NET Core REST API un MCP serveris: Azure Container Apps
- Dati: Azure SQL Database
- Veselības pārbaude: `GET /healthz`
- MCP transporta adrese: `/mcp`

## Viena administratora konts

Entra ID nav vajadzīgs. Publiskā kataloga un MCP lasīšana paliek atvērta; `POST`, `PUT` un `DELETE /api/activities` API pusē prasa administratora bearer pilnvaru. Lietotājvārdu un paroli glabā tikai API servera vidē kā `Admin__Username` un `Admin__Password`; parakstīšanas atslēgu kā `Admin__SigningKey`. API izdod parakstītu pilnvaru ar 8 stundu derīgumu. Pieteikšanās endpointam ir ierobežojums — 5 mēģinājumi minūtē no vienas IP adreses.

Izvēlieties garu, unikālu administratora paroli (vismaz 16 nejaušas rakstzīmes) un nejaušu parakstīšanas atslēgu vismaz 32 baitus garu. Nekad nelieciet tās Git, `.env` failā, kas nav ignorēts, vai `VITE_` mainīgajos. Pārlūks glabā piekļuves pilnvaru tikai atmiņā; pēc lapas pārlādes administratoram jāpiesakās atkārtoti.

Lokālajai izstrādei un palaišanai ar Visual Studio F5 glabājiet akreditācijas datus .NET User Secrets, kas atrodas ārpus repozitorija. Ja projektam tie vēl nav inicializēti, izpildiet `dotnet user-secrets init --project .\Pulcini.Api\Pulcini.Api.csproj`. Tad PowerShell terminālī iestatiet lietotājvārdu, paroli un nejaušu parakstīšanas atslēgu:

```powershell
$env:ADMIN_PASSWORD = Read-Host 'Administratora parole'
$random = [Security.Cryptography.RandomNumberGenerator]::Create()
$bytes = New-Object byte[] 48
$random.GetBytes($bytes)
$random.Dispose()
$signingKey = [Convert]::ToBase64String($bytes)
dotnet user-secrets set 'Admin:Username' 'pulcini-admin' --project .\Pulcini.Api\Pulcini.Api.csproj
dotnet user-secrets set 'Admin:Password' $env:ADMIN_PASSWORD --project .\Pulcini.Api\Pulcini.Api.csproj
dotnet user-secrets set 'Admin:SigningKey' $signingKey --project .\Pulcini.Api\Pulcini.Api.csproj
$env:ADMIN_PASSWORD = $null
```

Pēc tam F5/Development vide šīs vērtības ielādē automātiski. Lokālai `dotnet run` lietošanai tās var padot arī vides mainīgajos, piemēram, `Admin__Username`, `Admin__Password` un `Admin__SigningKey`.

Azure Container Apps noslēpumus var iestatīt ar Azure CLI (aizstājiet vietturus ar izveidotās lietotnes un resursu grupas nosaukumiem):

```powershell
$env:ADMIN_PASSWORD = Read-Host 'Administratora parole (vismaz 16 rakstzīmes)'
$env:ADMIN_SIGNING_KEY = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
az containerapp secret set --name <APP-NAME> --resource-group <RESOURCE-GROUP> --secrets "admin-password=$env:ADMIN_PASSWORD" "admin-signing-key=$env:ADMIN_SIGNING_KEY"
az containerapp update --name <APP-NAME> --resource-group <RESOURCE-GROUP> --set-env-vars "Admin__Username=pulcini-admin" "Admin__Password=secretref:admin-password" "Admin__SigningKey=secretref:admin-signing-key"
$env:ADMIN_PASSWORD = $null
$env:ADMIN_SIGNING_KEY = $null
```

Vispirms pārbaudiet, ka `az account show` rāda pareizo abonementu. Nelieciet īsto paroli komandā burtiski — izmantojiet vides mainīgo, lai parole nepaliktu komandrindas vēsturē. Ja parole vai parakstīšanas atslēga noplūst, nomainiet noslēpumu; parakstīšanas atslēgas maiņa anulē visas esošās pilnvaras.

Šis ir viens koplietots konts bez atsevišķu administratoru identitātēm vai darbību audita. Nododiet to tikai uzticamam administratoram. Paroles nomaiņa liedz jaunus pieteikumus, bet jau izsniegtās pilnvaras paliek derīgas līdz to termiņa beigām; parakstīšanas atslēgas rotācija anulē tās uzreiz. Serveris vienmēr pārbauda pilnvaru — ar klienta pogu paslēpšanu vien nepietiek.

## Pirms izvietošanas

1. Izveidojiet vai izvēlieties Azure abonementu un pārbaudiet pašreizējās cenas un bezmaksas piedāvājuma nosacījumus.
2. Izveidojiet Azure SQL serveri un datubāzi. Izvēlieties reģionu un vismazāko piemēroto datubāzes līmeni.
3. Atļaujiet savienojumu tikai no API izvietošanas tīkla vai lietojiet privātu savienojumu. Neatveriet SQL portu visam internetam.
4. API resursā konfigurējiet `ConnectionStrings__PulciniDatabase` kā Azure SQL savienojuma virkni ar TLS, piemēram, ar `Encrypt=True;TrustServerCertificate=False`. Paroli glabājiet Azure resursa noslēpumos, nevis Git, React mainīgajos vai šajā dokumentā.
5. Publicējiet API Docker konteineru ar `Pulcini.Api/Dockerfile`. Konteiners klausās 8080 portā.
6. Azure Container App iespējojiet publisku HTTPS ingress uz portu 8080 un iestatiet `Cors__AllowedOrigins__0` uz precīzu Static Web Apps domēnu. API datubāzes un administratora noslēpumus konfigurējiet, kā aprakstīts iepriekš un sadaļā par noslēpumu pievienošanu ar Azure CLI.
7. Pārbaudiet `https://<api-domēns>/healthz`, `https://<api-domēns>/api/activities?page=1&pageSize=1` un `https://<api-domēns>/mcp`.
8. Izveidojiet Azure Static Web App no GitHub repozitorija. Build iestatījumos norādiet lietotnes mapi `Pulcini.Web`, izvades mapi `dist` un build mainīgo `VITE_API_URL`.
9. Pievienojiet publicēto API domēnu MCP klientam kā `https://<api-domēns>/mcp`.

`VITE_API_URL` ir publiska pārlūka konfigurācija, nevis noslēpums. Nekad nelieciet tajā SQL savienojuma virkni vai paroles.

## Datu inicializācija

Pirmajā API palaišanas reizē EF Core izveido tabulas un importē pulciņus no `Data/pulcini-activities.json`, ja datubāze ir tukša. Jaunai Azure SQL datubāzei jābūt izveidotai pirms API palaišanas. Pirms atkārtotas izvietošanas saglabājiet datubāzes rezerves kopiju.

## Izmaksas un drošība

Azure cenas un bezmaksas kvotas mainās. Pirms resursu izveides pārbaudiet savam abonementam piemērojamos nosacījumus, izveidojiet budžeta brīdinājumu un pārbaudiet, vai datubāzes SKU automātiski nerada izdevumus ārpus plāna.

MCP rīki ir tikai lasāmi. Rakstīšanas API aizsargā konfigurētais administratora konts un API parakstīta 8 stundu bearer pilnvara. Pārbaudiet, ka anonīms `POST`/`PUT`/`DELETE` saņem `401`, nepareiza parole saņem `401`, derīga administratora sesija var veikt izmaiņas, bet publiski `GET` un MCP lasīšanas rīki darbojas bez pilnvaras.
