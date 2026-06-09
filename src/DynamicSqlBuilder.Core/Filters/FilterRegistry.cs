using System.Linq.Expressions;
using System.Reflection;
using DynamicSqlBuilder.Core.Query;
using static DynamicSqlBuilder.Core.Query.LogicalOperator;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Scans an assembly for all IPropertyFilter&lt;TEntity&gt; classes decorated with
/// [WhereParameterBuilder] and maps them by property name for dynamic filter dispatch.
/// </summary>
public sealed class FilterRegistry<TEntity>
{
    private readonly Dictionary<string, IPropertyFilter<TEntity>> _filters;

    /// <param name="filterAssembly">
    /// Assembly to scan. Pass typeof(SomeFilterClass).Assembly or typeof(TEntity).Assembly
    /// if filters and entity live in the same assembly.
    /// </param>
    public FilterRegistry(Assembly filterAssembly)
    {
        var target = typeof(IPropertyFilter<TEntity>);

        _filters = filterAssembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface
                     && target.IsAssignableFrom(t)
                     && t.GetCustomAttribute<WhereParameterBuilderAttribute>() is not null)
            .ToDictionary(
                t => t.GetCustomAttribute<WhereParameterBuilderAttribute>()!.PropertyName,
                t => (IPropertyFilter<TEntity>)Activator.CreateInstance(t)!,
                StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Applies each filter in the request to the builder.
    /// <paramref name="connector"/> controls how filters are joined (AND by default).
    /// Unknown property names are silently ignored.
    /// </summary>
    public SqlQueryBuilder<TEntity> ApplyFilters(
        SqlQueryBuilder<TEntity> builder,
        IReadOnlyDictionary<string, FilterRequest> request,
        LogicalOperator connector = And)
    {
        bool first = true;
        foreach (var (property, req) in request)
        {
            if (_filters.TryGetValue(property, out var filter))
            {
                // The first clause added has no preceding clause, so its connector is irrelevant.
                // Subsequent clauses use the supplied connector.
                builder.Where(filter.Apply(req), first ? And : connector);
                first = false;
            }
        }

        return builder;
    }

    /// <summary>
    /// Builds a WHERE expression for a single property.
    /// Returns null when the property name is unknown.
    /// </summary>
    public Expression<Func<TEntity, bool>>? BuildExpression(string property, FilterRequest request)
    {
        if (_filters.TryGetValue(property, out var filter))
            return filter.Apply(request);
        return null;
    }

    /// <summary>Returns the property names this registry can handle.</summary>
    public IReadOnlyCollection<string> SupportedProperties => _filters.Keys;
}
