using System.ComponentModel;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;
using Pulcini.Api.Data;

namespace Pulcini.Api.Mcp;

[McpServerToolType]
public static class ActivityTools
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly string[] Weekdays =
    [
        "Pirmdiena", "Otrdiena", "Trešdiena", "Ceturtdiena", "Piektdiena", "Sestdiena", "Svētdiena"
    ];

    [McpServerTool(Name = "search_activities"), Description("Meklē aktīvos pulciņus pēc nosaukuma, kategorijas, bērna vecuma un nedēļas dienas. Izmanto šo rīku, ja lietotājs vēlas atrast piemērotus pulciņus. Ja rezultātu nav, atgriež skaidru paziņojumu.")]
    public static async Task<string> SearchActivities(
        PulciniDbContext db,
        [Description("Meklējamais vārds pulciņa nosaukumā, pedagoga vārdā vai aprakstā.")] string? search = null,
        [Description("Precīzs pulciņa kategorijas nosaukums no get_categories rezultāta.")] string? category = null,
        [Description("Bērna vecums gados (1–100).") ] int? age = null,
        [Description("Nedēļas diena latviski, piemēram, Otrdiena.")] string? weekday = null,
        [Description("Maksimālais rezultātu skaits (1–50).") ] int limit = 10,
        CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > 50)
            return Error("Rezultātu skaitam jābūt no 1 līdz 50.");
        if (age is < 1 or > 100)
            return Error("Bērna vecumam jābūt no 1 līdz 100 gadiem.");
        if (!string.IsNullOrWhiteSpace(weekday) && !Weekdays.Contains(weekday.Trim(), StringComparer.OrdinalIgnoreCase))
            return Error("Nedēļas diena nav atpazīta. Izmanto latvisku dienas nosaukumu, piemēram, Otrdiena.");

        var query = ActiveActivities(db);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.Name.Contains(term) ||
                                     (x.Teacher != null && x.Teacher.Contains(term)) ||
                                     (x.Description != null && x.Description.Contains(term)));
        }
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(x => x.Category.Name == category.Trim());
        if (age.HasValue)
            query = query.Where(x => (x.MinimumAge == null || x.MinimumAge <= age) &&
                                     (x.MaximumAge == null || x.MaximumAge >= age));
        if (!string.IsNullOrWhiteSpace(weekday))
        {
            var day = Weekdays.First(x => x.Equals(weekday.Trim(), StringComparison.OrdinalIgnoreCase));
            query = query.Where(x => x.Schedules.Any(s => s.Weekday == day));
        }

        var activityEntities = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.GroupName)
            .Take(limit)
            .ToListAsync(cancellationToken);
        var activities = activityEntities.Select(x => ActivitySummary.FromEntity(x, null)).ToList();

        return activities.Count == 0
            ? JsonSerializer.Serialize(new { message = "Atbilstoši pulciņi netika atrasti.", count = 0 }, JsonOptions)
            : JsonSerializer.Serialize(new { count = activities.Count, activities }, JsonOptions);
    }

    [McpServerTool(Name = "get_activity_details"), Description("Atgriež pilnu informāciju par vienu pulciņu pēc tā ID, tostarp iestādi, vecuma robežas, grafiku, cenu, kontaktinformāciju un datu avotu. Izmanto, ja lietotājs jautā par konkrētu pulciņu.")]
    public static async Task<string> GetActivityDetails(
        PulciniDbContext db,
        [Description("Pulciņa ID, kas iegūts meklēšanas rezultātā.")] int activityId,
        CancellationToken cancellationToken = default)
    {
        if (activityId < 1)
            return Error("Pulciņa ID jābūt pozitīvam skaitlim.");

        var activityEntity = await ActiveActivities(db)
            .FirstOrDefaultAsync(x => x.Id == activityId, cancellationToken);
        var activity = activityEntity is null ? null : ActivitySummary.FromEntity(activityEntity);

        return activity is null
            ? JsonSerializer.Serialize(new { message = $"Pulciņš ar ID {activityId} nav atrasts." }, JsonOptions)
            : JsonSerializer.Serialize(activity, JsonOptions);
    }

    [McpServerTool(Name = "get_categories"), Description("Atgriež visas pieejamās pulciņu kategorijas. Izmanto, ja jānoskaidro, kādas tēmas vai kategorijas katalogā ir atrodamas.")]
    public static async Task<string> GetCategories(PulciniDbContext db, CancellationToken cancellationToken = default)
    {
        var categories = await db.Categories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => x.Name)
            .ToListAsync(cancellationToken);

        return JsonSerializer.Serialize(new { count = categories.Count, categories }, JsonOptions);
    }

    [McpServerTool(Name = "find_activities_by_schedule"), Description("Meklē pulciņus konkrētā nedēļas dienā un, ja norādīts, sākuma laikā vai vēlāk. Var papildus norādīt bērna vecumu. Izmanto, ja lietotājs meklē pēc nodarbību grafika. Ja rezultātu nav, atgriež skaidru paziņojumu.")]
    public static async Task<string> FindActivitiesBySchedule(
        PulciniDbContext db,
        [Description("Nedēļas diena latviski, piemēram, Ceturtdiena.")] string weekday,
        [Description("Agrākais nodarbības sākuma laiks 24 stundu formātā HH:mm, piemēram, 16:00.")] string? timeAfter = null,
        [Description("Bērna vecums gados (1–100).") ] int? age = null,
        [Description("Maksimālais rezultātu skaits (1–50).") ] int limit = 10,
        CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > 50)
            return Error("Rezultātu skaitam jābūt no 1 līdz 50.");
        if (age is < 1 or > 100)
            return Error("Bērna vecumam jābūt no 1 līdz 100 gadiem.");
        var normalizedDay = Weekdays.FirstOrDefault(x => x.Equals(weekday?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (normalizedDay is null)
            return Error("Nedēļas diena nav atpazīta. Izmanto latvisku dienas nosaukumu, piemēram, Ceturtdiena.");
        if (!string.IsNullOrWhiteSpace(timeAfter) && !TimeOnly.TryParse(timeAfter, out _))
            return Error("Laikam jābūt 24 stundu formātā HH:mm, piemēram, 16:00.");

        var query = ActiveActivities(db).Where(x => x.Schedules.Any(s => s.Weekday == normalizedDay));
        if (age.HasValue)
            query = query.Where(x => (x.MinimumAge == null || x.MinimumAge <= age) &&
                                     (x.MaximumAge == null || x.MaximumAge >= age));
        if (TimeOnly.TryParse(timeAfter, out var earliest))
            query = query.Where(x => x.Schedules.Any(s => s.Weekday == normalizedDay && s.StartTime >= earliest));

        var activityEntities = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.GroupName)
            .Take(limit)
            .ToListAsync(cancellationToken);
        var activities = activityEntities.Select(x => ActivitySummary.FromEntity(x, normalizedDay)).ToList();

        return activities.Count == 0
            ? JsonSerializer.Serialize(new { message = "Norādītajā dienā un laikā atbilstoši pulciņi netika atrasti.", count = 0 }, JsonOptions)
            : JsonSerializer.Serialize(new { count = activities.Count, activities }, JsonOptions);
    }

    private static IQueryable<Activity> ActiveActivities(PulciniDbContext db) => db.Activities
        .AsNoTracking()
        .Include(x => x.Category)
        .Include(x => x.Institution)
        .Include(x => x.Schedules)
        .Where(x => x.IsActive);

    private static string Error(string message) => JsonSerializer.Serialize(new { error = message }, JsonOptions);

    private sealed record ActivitySummary(
        int Id,
        string Name,
        string? Group,
        string Category,
        string? Description,
        string Institution,
        string Address,
        string? Room,
        string? Teacher,
        int? MinimumAge,
        int? MaximumAge,
        decimal? Price,
        string? PricePeriod,
        string? Contact,
        string SourceUrl,
        DateOnly VerifiedAt,
        IReadOnlyList<ScheduleSummary> Schedules)
    {
        public static ActivitySummary FromEntity(Activity activity, string? weekday = null) => new(
            activity.Id,
            activity.Name,
            activity.GroupName,
            activity.Category.Name,
            activity.Description,
            activity.Institution.Name,
            activity.Institution.Address,
            activity.Room,
            activity.Teacher,
            activity.MinimumAge,
            activity.MaximumAge,
            activity.Price,
            activity.PricePeriod,
            activity.Contact,
            activity.SourceUrl,
            activity.VerifiedAt,
            activity.Schedules
                .Where(s => weekday is null || s.Weekday == weekday)
                .OrderBy(s => Array.IndexOf(Weekdays, s.Weekday))
                .ThenBy(s => s.StartTime)
                .Select(s => new ScheduleSummary(s.Weekday, s.StartTime.ToString("HH:mm"), s.EndTime.ToString("HH:mm")))
                .ToList());
    }

    private sealed record ScheduleSummary(string Weekday, string StartTime, string EndTime);
}
