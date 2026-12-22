namespace Pulcini.Api.Data;

public static class ActivitySearch
{
    public static IQueryable<Activity> ApplyTextSearch(
        IQueryable<Activity> query,
        string? search)
    {
        if (string.IsNullOrWhiteSpace(search))
            return query;

        var term = search.Trim().ToLowerInvariant();
        return query.Where(x =>
            x.Name.ToLower().Contains(term) ||
            (x.GroupName != null && x.GroupName.ToLower().Contains(term)) ||
            (x.Teacher != null && x.Teacher.ToLower().Contains(term)) ||
            (x.Description != null && x.Description.ToLower().Contains(term)) ||
            x.Category.Name.ToLower().Contains(term) ||
            x.Institution.Name.ToLower().Contains(term));
    }
}
