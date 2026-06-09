using System.Linq.Expressions;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Builds WHERE expressions for string properties.
/// </summary>
public sealed class StringFilter<TEntity>
{
    private static readonly System.Reflection.MethodInfo _contains      = typeof(string).GetMethod(nameof(string.Contains),      [typeof(string)])!;
    private static readonly System.Reflection.MethodInfo _startsWith    = typeof(string).GetMethod(nameof(string.StartsWith),    [typeof(string)])!;
    private static readonly System.Reflection.MethodInfo _endsWith      = typeof(string).GetMethod(nameof(string.EndsWith),      [typeof(string)])!;
    private static readonly System.Reflection.MethodInfo _isNullOrEmpty = typeof(string).GetMethod(nameof(string.IsNullOrEmpty), [typeof(string)])!;

    private readonly ParameterExpression _param;
    private readonly Expression _member;

    public StringFilter(Expression<Func<TEntity, string>> selector)
    {
        _param  = selector.Parameters[0];
        _member = selector.Body;
    }

    /// <summary>p.Prop == value</summary>
    public Expression<Func<TEntity, bool>> EqualTo(string value) =>
        Build(Expression.Equal(_member, Expression.Constant(value)));

    /// <summary>p.Prop != value</summary>
    public Expression<Func<TEntity, bool>> NotEqualTo(string value) =>
        Build(Expression.NotEqual(_member, Expression.Constant(value)));

    /// <summary>p.Prop.Contains(value)  →  LIKE '%value%'</summary>
    public Expression<Func<TEntity, bool>> Contains(string value) =>
        Build(Expression.Call(_member, _contains, Expression.Constant(value)));

    /// <summary>p.Prop.StartsWith(value)  →  LIKE 'value%'</summary>
    public Expression<Func<TEntity, bool>> StartsWith(string value) =>
        Build(Expression.Call(_member, _startsWith, Expression.Constant(value)));

    /// <summary>p.Prop.EndsWith(value)  →  LIKE '%value'</summary>
    public Expression<Func<TEntity, bool>> EndsWith(string value) =>
        Build(Expression.Call(_member, _endsWith, Expression.Constant(value)));

    /// <summary>string.IsNullOrEmpty(p.Prop)  →  (p.Prop IS NULL OR p.Prop = '')</summary>
    public Expression<Func<TEntity, bool>> IsNullOrEmpty() =>
        Build(Expression.Call(_isNullOrEmpty, _member));

    private Expression<Func<TEntity, bool>> Build(Expression body) =>
        Expression.Lambda<Func<TEntity, bool>>(body, _param);
}
