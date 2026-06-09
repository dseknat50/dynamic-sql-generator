using System.Linq.Expressions;
using DynamicSqlBuilder.Core.Models;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Handles dynamic WHERE expressions for Order.TotalAmount (decimal).
/// Supported operators: =, !=, &gt;, &gt;=, &lt;, &lt;=, Between
/// </summary>
[WhereParameterBuilder("TotalAmount")]
public sealed class TotalAmountFilter : IPropertyFilter<Order>
{
    private static readonly NumericFilter<Order, decimal> _filter = new(o => o.TotalAmount);

    public Expression<Func<Order, bool>> Apply(FilterRequest request)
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
                                $"Operator '{request.Operator}' is not supported for TotalAmount.")
        };
    }
}
