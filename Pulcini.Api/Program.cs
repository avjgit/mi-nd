using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using Pulcini.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PulciniDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PulciniDatabase") ??
        "Server=(localdb)\\mssqllocaldb;Database=PulciniRiga;Trusted_Connection=True;TrustServerCertificate=True"));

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

app.UseCors("PulciniWeb");
app.UseAuthorization();
app.MapControllers();
app.MapMcp("/mcp");
app.MapGet("/healthz", async (PulciniDbContext db, CancellationToken cancellationToken) =>
    await db.Database.CanConnectAsync(cancellationToken)
        ? Results.Ok(new { status = "ok" })
        : Results.StatusCode(StatusCodes.Status503ServiceUnavailable));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PulciniDbContext>();
    await SeedData.InitializeAsync(db, app.Environment);
}

app.Run();
