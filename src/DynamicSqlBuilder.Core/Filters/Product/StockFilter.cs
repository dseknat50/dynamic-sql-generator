using System.Linq.Expressions;
using DynamicSqlBuilder.Core.Models;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Handles dynamic WHERE expressions for Product.Stock (int).
/// Supported operators: =, !=, &gt;, &gt;=, &lt;, &lt;=, Between
/// </summary>
[WhereParameterBuilder("Stock")]
public sealed class StockFilter : IPropertyFilter<Product>
{
    private static readonly NumericFilter<Product, int> _filter = new(p => p.Stock);

    public Expression<Func<Product, bool>> Apply(FilterRequest request)
    {
        var value = Convert.ToInt32(request.Value);

        return request.Operator switch
        {
            "="  or "==" => _filter.EqualTo(value),
            "!=" or "<>" => _filter.NotEqualTo(value),
            ">"          => _filter.GreaterThan(value),
            ">="         => _filter.GreaterThanOrEqualTo(value),
            "<"          => _filter.LessThan(value),
            "<="         => _filter.LessThanOrEqualTo(value),
            "Between"    => _filter.Between(value, Convert.ToInt32(request.Value2)),
            _            => throw new NotSupportedException(
                                $"Operator '{request.Operator}' is not supported for Stock.")
        };
    }
}
