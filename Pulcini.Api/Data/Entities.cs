using System.ComponentModel.DataAnnotations;

namespace Pulcini.Api.Data;

public class Category
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Activity> Activities { get; set; } = [];
}

public class Institution
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? District { get; set; }

    [MaxLength(100)]
    public string? Phone { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(500)]
    public string? Website { get; set; }

    public ICollection<Activity> Activities { get; set; } = [];
}

public class Activity
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? GroupName { get; set; }

    [MaxLength(100)]
    public string? Room { get; set; }

    [MaxLength(200)]
    public string? Teacher { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Range(0, 100)]
    public int? MinimumAge { get; set; }

    [Range(0, 100)]
    public int? MaximumAge { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? Price { get; set; }

    [MaxLength(30)]
    public string? PricePeriod { get; set; }

    [MaxLength(500)]
    public string? Contact { get; set; }

    [MaxLength(500)]
    public string SourceUrl { get; set; } = string.Empty;

    public DateOnly VerifiedAt { get; set; }

    [MaxLength(1000)]
    public string? VerificationNotes { get; set; }

    public bool IsActive { get; set; } = true;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int InstitutionId { get; set; }
    public Institution Institution { get; set; } = null!;

    public ICollection<ActivitySchedule> Schedules { get; set; } = [];
}

public class ActivitySchedule
{
    public int Id { get; set; }
    public int ActivityId { get; set; }
    public Activity Activity { get; set; } = null!;

    [Required, MaxLength(20)]
    public string Weekday { get; set; } = string.Empty;

    [Required]
    public TimeOnly StartTime { get; set; }

    [Required]
    public TimeOnly EndTime { get; set; }
}
