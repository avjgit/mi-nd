using Microsoft.EntityFrameworkCore;
using Pulcini.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<PulciniDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("PulciniDatabase") ?? "Data Source=pulcini.db"));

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

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PulciniDbContext>();
    await SeedData.InitializeAsync(db, app.Environment);
}

app.Run();
