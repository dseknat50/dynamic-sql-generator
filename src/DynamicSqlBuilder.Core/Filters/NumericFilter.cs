using System.Linq.Expressions;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Builds WHERE expressions for numeric properties (int, decimal, long, …).
/// </summary>
public sealed class NumericFilter<TEntity, TValue> where TValue : struct
{
    private readonly ParameterExpression _param;
    private readonly Expression _member;

    public NumericFilter(Expression<Func<TEntity, TValue>> selector)
    {
        _param  = selector.Parameters[0];
        _member = selector.Body;
    }

    /// <summary>p.Prop == value</summary>
    public Expression<Func<TEntity, bool>> EqualTo(TValue value) =>
        Build(Expression.Equal(_member, Const(value)));

    /// <summary>p.Prop != value</summary>
    public Expression<Func<TEntity, bool>> NotEqualTo(TValue value) =>
        Build(Expression.NotEqual(_member, Const(value)));

    /// <summary>p.Prop > value</summary>
    public Expression<Func<TEntity, bool>> GreaterThan(TValue value) =>
        Build(Expression.GreaterThan(_member, Const(value)));

    /// <summary>p.Prop >= value</summary>
    public Expression<Func<TEntity, bool>> GreaterThanOrEqualTo(TValue value) =>
        Build(Expression.GreaterThanOrEqual(_member, Const(value)));

    /// <summary>p.Prop &lt; value</summary>
    public Expression<Func<TEntity, bool>> LessThan(TValue value) =>
        Build(Expression.LessThan(_member, Const(value)));

    /// <summary>p.Prop &lt;= value</summary>
    public Expression<Func<TEntity, bool>> LessThanOrEqualTo(TValue value) =>
        Build(Expression.LessThanOrEqual(_member, Const(value)));

    /// <summary>p.Prop >= min AND p.Prop &lt;= max</summary>
    public Expression<Func<TEntity, bool>> Between(TValue min, TValue max)
    {
        var lower = Expression.GreaterThanOrEqual(_member, Const(min));
        var upper = Expression.LessThanOrEqual(_member, Const(max));
        return Build(Expression.AndAlso(lower, upper));
    }

    private static ConstantExpression Const(TValue value) =>
        Expression.Constant(value, typeof(TValue));

    private Expression<Func<TEntity, bool>> Build(Expression body) =>
        Expression.Lambda<Func<TEntity, bool>>(body, _param);
}
