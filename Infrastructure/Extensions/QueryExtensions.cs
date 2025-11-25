using System.Linq.Expressions;

namespace Far7tnaBackend.Infrastructure.Extensions;
public static class QueryExtensions
{
    public static IQueryable<T> ApplySort<T>(this IQueryable<T> query, string? sortBy, string? sortDir, IDictionary<string, Expression<Func<T, object>>> map, string defaultKey)
    {
        var key = (sortBy != null && map.ContainsKey(sortBy.ToLower())) ? sortBy.ToLower() : defaultKey;
        var expr = map[key];
        bool desc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);
        return desc ? query.OrderByDescending(expr) : query.OrderBy(expr);
    }

    public static IQueryable<T> ApplyPage<T>(this IQueryable<T> query, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        return query.Skip((page - 1) * pageSize).Take(pageSize);
    }
}
