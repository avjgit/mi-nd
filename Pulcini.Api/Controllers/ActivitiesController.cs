using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pulcini.Api.Data;

namespace Pulcini.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivitiesController(PulciniDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ActivityPageResponse>> Get(
        [FromQuery] string? search,
        [FromQuery] string? category,
        [FromQuery] int? age,
        [FromQuery] string? weekday,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        if (page < 1) return BadValidation("Lapas numurs nevar būt mazāks par 1.");
        if (pageSize is < 1 or > 50) return BadValidation("Lapas izmēram jābūt no 1 līdz 50 ierakstiem.");

        var query = db.Activities
            .Include(x => x.Category)
            .Include(x => x.Institution)
            .Include(x => x.Schedules)
            .AsNoTracking()
            .Where(x => x.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.Name.Contains(term) ||
                                     (x.Teacher != null && x.Teacher.Contains(term)) ||
                                     (x.Description != null && x.Description.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(x => x.Category.Name == category);

        if (age is not null)
        {
            if (age is < 1 or > 100) return BadValidation("Vecumam jābūt no 1 līdz 100 gadiem.");
            query = query.Where(x => (x.MinimumAge == null || x.MinimumAge <= age) &&
                                     (x.MaximumAge == null || x.MaximumAge >= age));
        }

        if (!string.IsNullOrWhiteSpace(weekday))
            query = query.Where(x => x.Schedules.Any(s => s.Weekday == weekday.Trim()));

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.GroupName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => ActivityResponse.FromEntity(x))
            .ToListAsync();

        return Ok(new ActivityPageResponse(items, total, page, pageSize));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ActivityResponse>> GetById(int id)
    {
        if (id < 1) return BadValidation("Pulciņa identifikatoram jābūt pozitīvam skaitlim.");

        var activity = await db.Activities
            .Include(x => x.Category)
            .Include(x => x.Institution)
            .Include(x => x.Schedules)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

        return activity is null
            ? NotFound(new { message = "Pulciņš nav atrasts." })
            : Ok(ActivityResponse.FromEntity(activity));
    }

    [HttpPost]
    [Authorize(Policy = "ActivityEditors")]
    public async Task<ActionResult<ActivityResponse>> Create(ActivityRequest request)
    {
        var validation = await ValidateRequestAsync(request);
        if (validation is not null) return validation;

        var activity = await BuildEntityAsync(request);
        db.Activities.Add(activity);
        await db.SaveChangesAsync();

        await db.Entry(activity).Reference(x => x.Category).LoadAsync();
        await db.Entry(activity).Reference(x => x.Institution).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = activity.Id }, ActivityResponse.FromEntity(activity));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "ActivityEditors")]
    public async Task<ActionResult<ActivityResponse>> Update(int id, ActivityRequest request)
    {
        if (id < 1) return BadValidation("Pulciņa identifikatoram jābūt pozitīvam skaitlim.");

        var activity = await db.Activities
            .Include(x => x.Schedules)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (activity is null) return NotFound(new { message = "Pulciņš nav atrasts." });

        var validation = await ValidateRequestAsync(request);
        if (validation is not null) return validation;

        var updated = await BuildEntityAsync(request);
        activity.Name = updated.Name;
        activity.GroupName = updated.GroupName;
        activity.Room = updated.Room;
        activity.Teacher = updated.Teacher;
        activity.Description = updated.Description;
        activity.MinimumAge = updated.MinimumAge;
        activity.MaximumAge = updated.MaximumAge;
        activity.Price = updated.Price;
        activity.PricePeriod = updated.PricePeriod;
        activity.Contact = updated.Contact;
        activity.SourceUrl = updated.SourceUrl;
        activity.VerifiedAt = updated.VerifiedAt;
        activity.VerificationNotes = updated.VerificationNotes;
        activity.CategoryId = updated.CategoryId;
        activity.InstitutionId = updated.InstitutionId;
        activity.IsActive = updated.IsActive;

        db.Schedules.RemoveRange(activity.Schedules);
        foreach (var schedule in updated.Schedules)
            activity.Schedules.Add(new ActivitySchedule
            {
                Weekday = schedule.Weekday,
                StartTime = schedule.StartTime,
                EndTime = schedule.EndTime,
            });

        await db.SaveChangesAsync();
        await db.Entry(activity).Reference(x => x.Category).LoadAsync();
        await db.Entry(activity).Reference(x => x.Institution).LoadAsync();

        return Ok(ActivityResponse.FromEntity(activity));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "ActivityEditors")]
    public async Task<IActionResult> Delete(int id)
    {
        var activity = await db.Activities.FirstOrDefaultAsync(x => x.Id == id);
        if (activity is null) return NotFound(new { message = "Pulciņš nav atrasts." });

        activity.IsActive = false;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<CategoryResponse>>> GetCategories()
    {
        var categories = await db.Categories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new CategoryResponse(x.Id, x.Name))
            .ToListAsync();
        return Ok(categories);
    }

    [HttpGet("institutions")]
    public async Task<ActionResult<List<InstitutionResponse>>> GetInstitutions()
    {
        var institutions = await db.Institutions
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new InstitutionResponse(x.Id, x.Name, x.Address, x.District, x.Phone, x.Email, x.Website))
            .ToListAsync();
        return Ok(institutions);
    }

    private ActionResult? ValidateAgeRange(ActivityRequest request)
    {
        if (request.MinimumAge is not null && request.MaximumAge is not null && request.MinimumAge > request.MaximumAge)
            return BadValidation("Minimālais vecums nevar būt lielāks par maksimālo vecumu.");
        if (request.MinimumAge is < 0 or > 100 || request.MaximumAge is < 0 or > 100)
            return BadValidation("Vecuma robežām jābūt no 0 līdz 100 gadiem.");
        return null;
    }

    private async Task<ActionResult?> ValidateRequestAsync(ActivityRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadValidation("Pulciņa nosaukums ir obligāts.");
        if (request.Name.Trim().Length > 200)
            return BadValidation("Pulciņa nosaukums nedrīkst būt garāks par 200 rakstzīmēm.");

        var ageValidation = ValidateAgeRange(request);
        if (ageValidation is not null) return ageValidation;

        if (request.Price is < 0)
            return BadValidation("Cena nedrīkst būt negatīva.");

        if (!await db.Categories.AnyAsync(x => x.Id == request.CategoryId))
            return BadValidation("Norādītā kategorija neeksistē.");
        if (!await db.Institutions.AnyAsync(x => x.Id == request.InstitutionId))
            return BadValidation("Norādītā iestāde neeksistē.");

        foreach (var schedule in request.Schedules)
        {
            if (!TimeOnly.TryParse(schedule.StartTime, out var start) || !TimeOnly.TryParse(schedule.EndTime, out var end))
                return BadValidation("Grafika laikam jābūt derīgam 24 stundu formātā.");
            if (end <= start)
                return BadValidation("Grafika beigu laikam jābūt vēlākam par sākuma laiku.");
        }

        return null;
    }

    private async Task<Activity> BuildEntityAsync(ActivityRequest request)
    {
        var activity = new Activity
        {
            Name = request.Name.Trim(),
            GroupName = request.GroupName?.Trim(),
            Room = request.Room?.Trim(),
            Teacher = request.Teacher?.Trim(),
            Description = request.Description?.Trim(),
            MinimumAge = request.MinimumAge,
            MaximumAge = request.MaximumAge,
            Price = request.Price,
            PricePeriod = request.PricePeriod?.Trim(),
            Contact = request.Contact?.Trim(),
            SourceUrl = request.SourceUrl?.Trim() ?? string.Empty,
            VerifiedAt = request.VerifiedAt ?? DateOnly.FromDateTime(DateTime.UtcNow),
            VerificationNotes = request.VerificationNotes?.Trim(),
            CategoryId = request.CategoryId,
            InstitutionId = request.InstitutionId,
            IsActive = request.IsActive,
        };

        foreach (var schedule in request.Schedules)
        {
            activity.Schedules.Add(new ActivitySchedule
            {
                Weekday = schedule.Weekday.Trim(),
                StartTime = TimeOnly.Parse(schedule.StartTime),
                EndTime = TimeOnly.Parse(schedule.EndTime),
            });
        }

        return activity;
    }

    private BadRequestObjectResult BadValidation(string message) => BadRequest(new { message });
}

public record ActivityRequest(
    string Name,
    string? GroupName,
    string? Room,
    string? Teacher,
    string? Description,
    int? MinimumAge,
    int? MaximumAge,
    decimal? Price,
    string? PricePeriod,
    string? Contact,
    string? SourceUrl,
    DateOnly? VerifiedAt,
    string? VerificationNotes,
    int CategoryId,
    int InstitutionId,
    bool IsActive,
    List<ScheduleRequest> Schedules);

public record ScheduleRequest(string Weekday, string StartTime, string EndTime);

public record ScheduleResponse(string Weekday, string StartTime, string EndTime);

public record InstitutionResponse(int Id, string Name, string Address, string? District, string? Phone, string? Email, string? Website);
public record CategoryResponse(int Id, string Name);

public record ActivityResponse(
    int Id,
    string Name,
    string? GroupName,
    string? Room,
    string? Teacher,
    string? Description,
    int? MinimumAge,
    int? MaximumAge,
    decimal? Price,
    string? PricePeriod,
    string? Contact,
    string SourceUrl,
    DateOnly VerifiedAt,
    string? VerificationNotes,
    bool IsActive,
    string Category,
    InstitutionResponse Institution,
    List<ScheduleResponse> Schedules)
{
    public static ActivityResponse FromEntity(Activity x) => new(
        x.Id,
        x.Name,
        x.GroupName,
        x.Room,
        x.Teacher,
        x.Description,
        x.MinimumAge,
        x.MaximumAge,
        x.Price,
        x.PricePeriod,
        x.Contact,
        x.SourceUrl,
        x.VerifiedAt,
        x.VerificationNotes,
        x.IsActive,
        x.Category.Name,
        new InstitutionResponse(x.Institution.Id, x.Institution.Name, x.Institution.Address, x.Institution.District, x.Institution.Phone, x.Institution.Email, x.Institution.Website),
        x.Schedules.Select(s => new ScheduleResponse(s.Weekday, s.StartTime.ToString("HH:mm"), s.EndTime.ToString("HH:mm"))).ToList());
}

public record ActivityPageResponse(List<ActivityResponse> Items, int Total, int Page, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling(Total / (double)PageSize);
}
