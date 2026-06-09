using System.Linq.Expressions;
using DynamicSqlBuilder.Core.Models;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Handles dynamic WHERE expressions for Order.Status (string).
/// Supported operators: =, !=, Contains, StartsWith, EndsWith, IsNullOrEmpty
/// </summary>
[WhereParameterBuilder("Status")]
public sealed class StatusFilter : IPropertyFilter<Order>
{
    private static readonly StringFilter<Order> _filter = new(o => o.Status);

    public Expression<Func<Order, bool>> Apply(FilterRequest request)
    {
        var value = request.Value?.ToString() ?? string.Empty;

        return request.Operator switch
        {
            "="  or "==" => _filter.EqualTo(value),
            "!=" or "<>" => _filter.NotEqualTo(value),
            "Contains"      => _filter.Contains(value),
            "StartsWith"    => _filter.StartsWith(value),
            "EndsWith"      => _filter.EndsWith(value),
            "IsNullOrEmpty" => _filter.IsNullOrEmpty(),
            _               => throw new NotSupportedException(
                                   $"Operator '{request.Operator}' is not supported for Status.")
        };
    }
}
