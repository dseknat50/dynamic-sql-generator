using System.Linq.Expressions;
using DynamicSqlBuilder.Core.Models;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Handles dynamic WHERE expressions for Product.IsActive (bool).
/// Supported operators: =
/// </summary>
[WhereParameterBuilder("IsActive")]
public sealed class IsActiveFilter : IPropertyFilter<Product>
{
    private static readonly BooleanFilter<Product> _filter = new(p => p.IsActive);

    public Expression<Func<Product, bool>> Apply(FilterRequest request)
    {
        var value = Convert.ToBoolean(request.Value);

        return request.Operator switch
        {
            "=" or "==" => _filter.EqualTo(value),
            _           => throw new NotSupportedException(
                               $"Operator '{request.Operator}' is not supported for IsActive.")
        };
    }
}
