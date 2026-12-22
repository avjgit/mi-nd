# Izvietošana Azure vidē

## Arhitektūra

- React lietotne un ASP.NET Core REST API/MCP: viena Azure App Service tīmekļa lietotne (Windows Free F1)
- Dati: Azure SQL Database Free serverless tier ar automātisku pauzi pie bezmaksas limita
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

Azure App Service noslēpumus iestatiet ar Azure CLI. Pirms tam `PULCINI_SQL_CONNECTION_STRING` ielādējiet droši izveidotajā terminālī; SQL savienojuma virknē izmantojiet `Encrypt=True;TrustServerCertificate=False`:

```powershell
$env:ADMIN_PASSWORD = Read-Host 'Administratora parole (vismaz 16 rakstzīmes)'
$env:ADMIN_SIGNING_KEY = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
$settings = @(
  'ASPNETCORE_ENVIRONMENT=Production',
  'Admin__Username=pulcini-admin',
  "Admin__Password=$env:ADMIN_PASSWORD",
  "Admin__SigningKey=$env:ADMIN_SIGNING_KEY",
  "ConnectionStrings__PulciniDatabase=$env:PULCINI_SQL_CONNECTION_STRING"
)
az webapp config appsettings set --name <APP-NAME> --resource-group <RESOURCE-GROUP> --settings $settings --output none
az webapp update --name <APP-NAME> --resource-group <RESOURCE-GROUP> --https-only true
$env:ADMIN_PASSWORD = $null
$env:ADMIN_SIGNING_KEY = $null
$env:PULCINI_SQL_CONNECTION_STRING = $null
```

Vispirms pārbaudiet, ka `az account show` rāda pareizo abonementu. Nelieciet īsto paroli komandā burtiski vai Git repozitorijā. Ja parole vai parakstīšanas atslēga noplūst, nomainiet noslēpumu; parakstīšanas atslēgas maiņa anulē visas esošās pilnvaras.

Šis ir viens koplietots konts bez atsevišķu administratoru identitātēm vai darbību audita. Nododiet to tikai uzticamam administratoram. Paroles nomaiņa liedz jaunus pieteikumus, bet jau izsniegtās pilnvaras paliek derīgas līdz to termiņa beigām; parakstīšanas atslēgas rotācija anulē tās uzreiz. Serveris vienmēr pārbauda pilnvaru — ar klienta pogu paslēpšanu vien nepietiek.

## Izvietošana ar Azure CLI

Šī izvietošanas shēma izmanto atsevišķu resursu grupu North Europe reģionā, Windows App Service `F1` plānu un Azure SQL serverless datubāzes bezmaksas kvotu. Pārbaudiet aktīvo abonementu ar `az account show` un izmantojiet savam abonementam pieejamos bezmaksas limitus. Neizmainiet esošās, citām lietotnēm piederošās resursu grupas vai plānus.

1. Izveidojiet jaunu, tikai šai lietotnei paredzētu resursu grupu, SQL serveri un `GeneralPurpose` serverless datubāzi ar `--use-free-limit --free-limit-exhaustion-behavior AutoPause`. SQL administratora paroli ģenerējiet nejaušu un glabājiet ārpus repozitorija. Ja bezmaksas kvota šim abonementam nav pieejama, neizveidojiet parastu maksas datubāzi bez atsevišķa lēmuma.
2. Izveidojiet jaunu Windows App Service plānu ar SKU `F1` un jaunu `.NET 10` tīmekļa lietotni; neizmantojiet jau esošos plānus.
3. SQL Server ugunsmūrī pievienojiet tikai App Service tīmekļa lietotnes norādītās izejošās IP adreses. Neieslēdziet `0.0.0.0` noteikumu.
4. Iestatiet noslēpumus ar iepriekš aprakstīto CLI komandu, ieslēdziet HTTPS-only un pārbaudiet, ka SQL datubāze ir ar `freeLimitExhaustionBehavior=AutoPause`.
5. Salieciet React lietotni (`npm.cmd run build`), publicējiet API (`dotnet publish .\Pulcini.Api\Pulcini.Api.csproj -c Release -o <publish-mape>`), kopējiet `Pulcini.Web\dist` saturu uz publicētā API `wwwroot` un izveidojiet ZIP pakotni. Izvietojiet to ar `az webapp deploy`. API un vietne tiek apkalpoti no viena domēna; `VITE_API_URL` nav vajadzīgs.
6. Pārbaudiet `https://<lietotne>.azurewebsites.net/healthz`, publisko katalogu, `https://<lietotne>.azurewebsites.net/mcp` un administratora pieteikšanos.

`VITE_API_URL` ir publiska pārlūka konfigurācija, nevis noslēpums. Ja React un API publicēti kopā vienā App Service, mainīgais nav vajadzīgs. Nekad nelieciet nevienā `VITE_` mainīgajā SQL savienojuma virkni vai paroles.

## Datu inicializācija

Pirmajā API palaišanas reizē EF Core izveido tabulas un importē pulciņus no `Data/pulcini-activities.json`, ja datubāze ir tukša. Jaunai Azure SQL datubāzei jābūt izveidotai pirms API palaišanas. Pirms atkārtotas izvietošanas saglabājiet datubāzes rezerves kopiju.

## Izmaksas un drošība

Azure SQL Free tier pieļauj ierobežotu ikmēneša vCore-sekunžu, datu un rezerves kopiju kvotu. `AutoPause` režīmā datubāze apstājas, kad bezmaksas limits sasniegts; aplikācija tad uz laiku nevar piekļūt datiem, nevis turpina SQL patēriņu ārpus limita. App Service `F1` ir bez maksas, bet tam ir maza koplietota CPU kvota un nav SLA. Citas Azure komponentes var radīt izmaksas; pārbaudiet abonementa bezmaksas piedāvājuma nosacījumus un izveidoto resursu konfigurāciju.

MCP rīki ir tikai lasāmi. Rakstīšanas API aizsargā konfigurētais administratora konts un API parakstīta 8 stundu bearer pilnvara. Pārbaudiet, ka anonīms `POST`/`PUT`/`DELETE` saņem `401`, nepareiza parole saņem `401`, derīga administratora sesija var veikt izmaiņas, bet publiski `GET` un MCP lasīšanas rīki darbojas bez pilnvaras.
