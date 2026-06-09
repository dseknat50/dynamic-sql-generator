using System.Linq.Expressions;
using DynamicSqlBuilder.Core.Models;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Handles dynamic WHERE expressions for Product.Price (decimal).
/// Supported operators: =, !=, &gt;, &gt;=, &lt;, &lt;=, Between
/// </summary>
[WhereParameterBuilder("Price")]
public sealed class PriceFilter : IPropertyFilter<Product>
{
    private static readonly NumericFilter<Product, decimal> _filter = new(p => p.Price);

    public Expression<Func<Product, bool>> Apply(FilterRequest request)
    {
        var value = Convert.ToDecimal(request.Value);

        return request.Operator switch
        {
            "="  or "==" => _filter.EqualTo(value),
            "!=" or "<>" => _filter.NotEqualTo(value),
            ">"          => _filter.GreaterThan(value),
            ">="         => _filter.GreaterThanOrEqualTo(value),
            "<"          => _filter.LessThan(value),
            "<="         => _filter.LessThanOrEqualTo(value),
            "Between"    => _filter.Between(value, Convert.ToDecimal(request.Value2)),
            _            => throw new NotSupportedException(
                                $"Operator '{request.Operator}' is not supported for Price.")
        };
    }
}
