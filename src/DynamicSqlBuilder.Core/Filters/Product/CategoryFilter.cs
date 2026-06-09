using System.Linq.Expressions;
using DynamicSqlBuilder.Core.Models;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Handles dynamic WHERE expressions for Product.Category (string).
/// Supported operators: =, !=, Contains, StartsWith, EndsWith, IsNullOrEmpty
/// </summary>
[WhereParameterBuilder("Category")]
public sealed class CategoryFilter : IPropertyFilter<Product>
{
    private static readonly StringFilter<Product> _filter = new(p => p.Category);

    public Expression<Func<Product, bool>> Apply(FilterRequest request)
    {
        var value = request.Value?.ToString() ?? string.Empty;

        return request.Operator switch
        {
            "="  or "==" => _filter.EqualTo(value),
            "!=" or "<>" => _filter.NotEqualTo(value),
            "Contains"     => _filter.Contains(value),
            "StartsWith"   => _filter.StartsWith(value),
            "EndsWith"     => _filter.EndsWith(value),
            "IsNullOrEmpty" => _filter.IsNullOrEmpty(),
            _              => throw new NotSupportedException(
                                 $"Operator '{request.Operator}' is not supported for Category.")
        };
    }
}
