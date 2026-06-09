namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Contract for a per-property distinct-column class.
/// Returns the SQL column name to include in a SELECT DISTINCT clause.
/// </summary>
public interface IDistinctColumn<TEntity>
{
    string ColumnName { get; }
}
