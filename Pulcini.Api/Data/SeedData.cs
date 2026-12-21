using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace Pulcini.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(PulciniDbContext db, IWebHostEnvironment environment)
    {
        await db.Database.EnsureCreatedAsync();
        if (await db.Activities.AnyAsync())
            return;

        var seedPath = Path.Combine(environment.ContentRootPath, "Data", "pulcini-activities.json");
        if (!File.Exists(seedPath))
            return;

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        await using var stream = File.OpenRead(seedPath);
        var seed = await JsonSerializer.DeserializeAsync<SeedPayload>(stream, options);
        if (seed?.Activities is null)
            return;

        foreach (var categoryName in seed.Activities.Select(x => x.Category).Distinct().OrderBy(x => x))
            db.Categories.Add(new Category { Name = categoryName });

        await db.SaveChangesAsync();

        var institution = await db.Institutions.FirstOrDefaultAsync(x => x.Name == seed.Institution);
        if (institution is null)
        {
            institution = new Institution
            {
                Name = seed.Institution,
                Address = seed.Address,
                District = "Zemgales priekšpilsēta",
            };
            db.Institutions.Add(institution);
            await db.SaveChangesAsync();
        }

        var categories = await db.Categories.ToDictionaryAsync(x => x.Name, x => x.Id);

        foreach (var item in seed.Activities)
        {
            var verifiedAt = DateOnly.TryParse(item.VerifiedAt, out var date)
                ? date
                : DateOnly.FromDateTime(DateTime.UtcNow);

            var activity = new Activity
            {
                Name = item.Name,
                GroupName = item.Group,
                CategoryId = categories[item.Category],
                InstitutionId = institution.Id,
                Teacher = item.Teacher,
                Room = item.Room,
                MinimumAge = item.MinimumAge,
                MaximumAge = item.MaximumAge,
                Price = item.Price,
                PricePeriod = item.PricePeriod,
                Contact = item.Contact is { Count: > 0 } ? string.Join("; ", item.Contact) : null,
                SourceUrl = item.SourceUrl ?? string.Empty,
                VerifiedAt = verifiedAt,
                IsActive = item.Active,
            };

            foreach (var schedule in item.Schedules)
            {
                if (TimeOnly.TryParse(schedule.StartTime, out var start) &&
                    TimeOnly.TryParse(schedule.EndTime, out var end))
                {
                    activity.Schedules.Add(new ActivitySchedule
                    {
                        Weekday = schedule.Weekday,
                        StartTime = start,
                        EndTime = end,
                    });
                }
            }

            db.Activities.Add(activity);
        }

        await db.SaveChangesAsync();
    }

    private sealed class SeedPayload
    {
        public string Institution { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public List<SeedActivity> Activities { get; set; } = [];
    }

    private sealed class SeedActivity
    {
        public string Name { get; set; } = string.Empty;
        public string? Group { get; set; }
        public string Category { get; set; } = "Citi";
        public string? Teacher { get; set; }
        public string? Room { get; set; }
        public int? MinimumAge { get; set; }
        public int? MaximumAge { get; set; }
        public decimal? Price { get; set; }
        public string? PricePeriod { get; set; }
        public List<SeedSchedule> Schedules { get; set; } = [];
        public List<string>? Contact { get; set; }
        public string? SourceUrl { get; set; }
        public string? VerifiedAt { get; set; }
        public bool Active { get; set; } = true;
    }

    private sealed class SeedSchedule
    {
        public string Weekday { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
    }
}
