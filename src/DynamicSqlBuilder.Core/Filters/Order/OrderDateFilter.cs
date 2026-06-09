using System.Linq.Expressions;
using DynamicSqlBuilder.Core.Models;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Handles dynamic WHERE expressions for Order.OrderDate (DateTime).
/// Supported operators: =, After (&gt;), AfterOrOn (&gt;=), Before (&lt;), BeforeOrOn (&lt;=), Between
/// </summary>
[WhereParameterBuilder("OrderDate")]
public sealed class OrderDateFilter : IPropertyFilter<Order>
{
    private static readonly DateTimeFilter<Order> _filter = new(o => o.OrderDate);

    public Expression<Func<Order, bool>> Apply(FilterRequest request)
    {
        var value = Convert.ToDateTime(request.Value);

        return request.Operator switch
        {
            "="  or "==" => _filter.EqualTo(value),
            ">"  or "After"      => _filter.After(value),
            ">=" or "AfterOrOn"  => _filter.AfterOrOn(value),
            "<"  or "Before"     => _filter.Before(value),
            "<=" or "BeforeOrOn" => _filter.BeforeOrOn(value),
            "Between"            => _filter.Between(value, Convert.ToDateTime(request.Value2)),
            _                    => throw new NotSupportedException(
                                       $"Operator '{request.Operator}' is not supported for OrderDate.")
        };
    }
}
