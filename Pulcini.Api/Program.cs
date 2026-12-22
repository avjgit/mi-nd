using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ModelContextProtocol.Server;
using Pulcini.Api.Controllers;
using Pulcini.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var adminUsername = builder.Configuration["Admin:Username"];
var adminPassword = builder.Configuration["Admin:Password"];
var adminSigningKey = builder.Configuration["Admin:SigningKey"];
if (builder.Environment.IsProduction() &&
    (string.IsNullOrWhiteSpace(adminUsername) ||
     string.IsNullOrWhiteSpace(adminPassword) ||
     adminPassword.Length < 16 ||
     string.IsNullOrWhiteSpace(adminSigningKey)))
{
    throw new InvalidOperationException(
        "Configure Admin:Username, a 16-character Admin:Password, and Admin:SigningKey in production.");
}

if (!string.IsNullOrWhiteSpace(adminSigningKey) && Encoding.UTF8.GetByteCount(adminSigningKey) < 32)
    throw new InvalidOperationException("Admin:SigningKey must be at least 32 bytes long.");

var signingKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(string.IsNullOrWhiteSpace(adminSigningKey)
        ? Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32))
        : adminSigningKey));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = AdminAuthController.TokenIssuer,
            ValidateAudience = true,
            ValidAudience = AdminAuthController.TokenAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            RoleClaimType = "roles",
        };
    });

builder.Services.AddAuthorization(options =>
    options.AddPolicy("ActivityEditors", policy => policy
        .RequireAuthenticatedUser()
        .RequireRole("Pulcini.Admin")
        .RequireClaim("scope", "Activities.Write")));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("AdminLogin", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
        }));
});

var databaseProvider = builder.Configuration["Database:Provider"] ?? "SqlServer";
var databaseConnectionString = databaseProvider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase)
    ? GetPostgresConnectionString(builder.Configuration)
    : builder.Configuration.GetConnectionString("PulciniDatabase") ??
      "Server=(localdb)\\mssqllocaldb;Database=PulciniRiga;Trusted_Connection=True;TrustServerCertificate=True";

builder.Services.AddDbContext<PulciniDbContext>(options =>
{
    if (databaseProvider.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase))
        options.UseNpgsql(databaseConnectionString);
    else if (databaseProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
        options.UseSqlServer(databaseConnectionString);
    else
        throw new InvalidOperationException($"Unsupported database provider '{databaseProvider}'.");
});

builder.Services.AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithToolsFromAssembly();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ??
    ["http://localhost:5173", "https://localhost:5173"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("PulciniWeb", policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("PulciniWeb");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapPost("/api/admin/login", (AdminLoginRequest request, IConfiguration configuration) =>
        AdminAuthController.Login(request, configuration, signingKey))
    .AllowAnonymous()
    .RequireRateLimiting("AdminLogin");
app.MapMcp("/mcp");
app.MapGet("/healthz", async (PulciniDbContext db, CancellationToken cancellationToken) =>
    await db.Database.CanConnectAsync(cancellationToken)
        ? Results.Ok(new { status = "ok" })
        : Results.StatusCode(StatusCodes.Status503ServiceUnavailable));
app.MapFallbackToFile("index.html");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PulciniDbContext>();
    await SeedData.InitializeAsync(db, app.Environment);
}

app.Run();

static string GetPostgresConnectionString(IConfiguration configuration)
{
    var connectionString = configuration.GetConnectionString("PulciniDatabase") ??
        configuration["DATABASE_URL"] ??
        throw new InvalidOperationException("Configure ConnectionStrings:PulciniDatabase or DATABASE_URL for PostgreSQL.");

    if (!Uri.TryCreate(connectionString, UriKind.Absolute, out var databaseUri) ||
        (databaseUri.Scheme != "postgres" && databaseUri.Scheme != "postgresql"))
        return connectionString;

    var credentials = databaseUri.UserInfo.Split(':', 2);
    if (credentials.Length != 2 || string.IsNullOrWhiteSpace(databaseUri.AbsolutePath.Trim('/')))
        throw new InvalidOperationException("DATABASE_URL must include a PostgreSQL database name and credentials.");

    return new Npgsql.NpgsqlConnectionStringBuilder
    {
        Host = databaseUri.Host,
        Port = databaseUri.Port > 0 ? databaseUri.Port : 5432,
        Database = Uri.UnescapeDataString(databaseUri.AbsolutePath.Trim('/')),
        Username = Uri.UnescapeDataString(credentials[0]),
        Password = Uri.UnescapeDataString(credentials[1]),
        SslMode = Npgsql.SslMode.Require,
    }.ConnectionString;
}
