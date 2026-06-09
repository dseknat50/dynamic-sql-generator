using System.Linq.Expressions;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Contract for a per-property filter class that translates a FilterRequest
/// into a typed WHERE expression.
/// </summary>
public interface IPropertyFilter<TEntity>
{
    Expression<Func<TEntity, bool>> Apply(FilterRequest request);
}
