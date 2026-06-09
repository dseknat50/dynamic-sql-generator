using System.Reflection;
using DynamicSqlBuilder.Core.Query;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Scans an assembly for all IDistinctColumn&lt;TEntity&gt; classes decorated with
/// [DistinctColumnBuilder] and maps them by property name for dynamic dispatch.
/// </summary>
public sealed class DistinctRegistry<TEntity>
{
    private readonly Dictionary<string, IDistinctColumn<TEntity>> _columns;

    /// <param name="columnAssembly">
    /// Assembly to scan. Pass typeof(SomeDistinctColumnClass).Assembly.
    /// </param>
    public DistinctRegistry(Assembly columnAssembly)
    {
        var target = typeof(IDistinctColumn<TEntity>);

        _columns = columnAssembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface
                     && target.IsAssignableFrom(t)
                     && t.GetCustomAttribute<DistinctColumnBuilderAttribute>() is not null)
            .ToDictionary(
                t => t.GetCustomAttribute<DistinctColumnBuilderAttribute>()!.PropertyName,
                t => (IDistinctColumn<TEntity>)Activator.CreateInstance(t)!,
                StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Applies SELECT DISTINCT for the requested property names.
    /// Unknown property names are silently ignored.
    /// Returns the builder unchanged if no properties match.
    /// </summary>
    public SqlQueryBuilder<TEntity> ApplyDistinct(
        SqlQueryBuilder<TEntity> builder,
        IEnumerable<string> requestedProperties)
    {
        var columns = requestedProperties
            .Where(_columns.ContainsKey)
            .Select(p => _columns[p].ColumnName)
            .ToList();

        if (columns.Count == 0)
            return builder;

        return builder.SelectColumns(columns).Distinct();
    }

    /// <summary>Returns the property names this registry can handle.</summary>
    public IReadOnlyCollection<string> SupportedProperties => _columns.Keys;
}
