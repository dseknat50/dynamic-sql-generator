namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Represents a single property filter from a dynamic request.
/// Maps to JSON like: { "Price": { "Value": 50, "Operator": ">" } }
/// For Between, set both Value (lower bound) and Value2 (upper bound).
/// </summary>
public sealed class FilterRequest
{
    /// <summary>The filter value. For Between, this is the lower bound.</summary>
    public object? Value { get; set; }

    /// <summary>Upper bound value used only with the "Between" operator.</summary>
    public object? Value2 { get; set; }

    /// <summary>
    /// Comparison operator. Numeric/DateTime: =, !=, &gt;, &gt;=, &lt;, &lt;=, Between.
    /// String: =, !=, Contains, StartsWith, EndsWith, IsNullOrEmpty.
    /// Boolean: =.
    /// </summary>
    public string Operator { get; set; } = "=";
}
