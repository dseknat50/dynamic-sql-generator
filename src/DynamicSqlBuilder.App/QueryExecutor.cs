using System.Linq.Expressions;
using System.Text.Json;
using DynamicSqlBuilder.Core.Filters;
using DynamicSqlBuilder.Core.Query;
using static DynamicSqlBuilder.Core.Query.LogicalOperator;

namespace DynamicSqlBuilder.App;

static class QueryExecutor
{
    private static readonly JsonSerializerOptions _opts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static SqlQueryResult Execute<T>(
        string json,
        FilterRegistry<T>?  filterRegistry  = null,
        DistinctRegistry<T>? distinctRegistry = null)
    {
        var req = JsonSerializer.Deserialize<QueryRequest>(json, _opts)!;

        var builder = req.TableName is not null
            ? new SqlQueryBuilder<T>(req.TableName)
            : new SqlQueryBuilder<T>();

        if (req.Select is { Count: > 0 })
            builder = builder.SelectColumns(req.Select);

        // Grouped OR: produces (A OR B OR ...) ANDed with subsequent where conditions
        if (req.OrGroup is { Count: > 0 } && filterRegistry is not null)
        {
            var exprs = req.OrGroup
                .Select(c => filterRegistry.BuildExpression(c.Field, ToFilterRequest(c)))
                .OfType<Expression<Func<T, bool>>>()
                .ToArray();

            builder = exprs.Length == 1
                ? builder.Where(exprs[0])
                : builder.WhereOr(exprs);
        }

        // Main WHERE filters
        if (req.Where is { Count: > 0 } && filterRegistry is not null)
        {
            var dict = req.Where.ToDictionary(c => c.Field, c => ToFilterRequest(c));
            var connector = req.WhereLogic.Equals("Or", StringComparison.OrdinalIgnoreCase) ? Or : And;
            builder = filterRegistry.ApplyFilters(builder, dict, connector);
        }

        // SELECT DISTINCT on specified columns
        if (req.Distinct is { Count: > 0 } && distinctRegistry is not null)
            builder = distinctRegistry.ApplyDistinct(builder, req.Distinct);

        // ORDER BY
        if (req.OrderBy is { Count: > 0 })
            foreach (var o in req.OrderBy)
                builder = builder.OrderByColumn(o.Column,
                    o.Direction.Equals("Desc", StringComparison.OrdinalIgnoreCase));

        if (req.Skip.HasValue) builder = builder.Skip(req.Skip.Value);
        if (req.Take.HasValue) builder = builder.Take(req.Take.Value);

        return builder.Build();
    }

    private static FilterRequest ToFilterRequest(FilterCondition c) => new()
    {
        Value    = Unbox(c.Value),
        Value2   = Unbox(c.Value2),
        Operator = c.Operator
    };

    // Converts a JsonElement to its natural CLR type so downstream Convert.ToXxx calls work.
    private static object? Unbox(JsonElement? el)
    {
        if (el is null) return null;
        return el.Value.ValueKind switch
        {
            JsonValueKind.Null   => null,
            JsonValueKind.True   => (object)true,
            JsonValueKind.False  => (object)false,
            JsonValueKind.String => el.Value.GetString(),
            JsonValueKind.Number when el.Value.TryGetInt32(out var i) => (object)i,
            JsonValueKind.Number when el.Value.TryGetInt64(out var l) => (object)l,
            JsonValueKind.Number => (object)el.Value.GetDecimal(),
            _                   => el.Value.GetRawText()
        };
    }
}
