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

builder.Services.AddCors(options =>
{
    options.AddPolicy("PulciniWeb", policy => policy
        .WithOrigins("http://localhost:5173", "https://localhost:5173")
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

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PulciniDbContext>();
    await SeedData.InitializeAsync(db, app.Environment);
}

app.Run();
