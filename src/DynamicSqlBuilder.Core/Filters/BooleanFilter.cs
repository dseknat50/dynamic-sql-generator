using System.Linq.Expressions;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Builds WHERE expressions for a boolean property.
/// </summary>
public sealed class BooleanFilter<TEntity>
{
    private readonly ParameterExpression _param;
    private readonly Expression _member;

    public BooleanFilter(Expression<Func<TEntity, bool>> selector)
    {
        _param  = selector.Parameters[0];
        _member = selector.Body;
    }

    /// <summary>p.Prop == true</summary>
    public Expression<Func<TEntity, bool>> IsTrue() => Build(true);

    /// <summary>p.Prop == false</summary>
    public Expression<Func<TEntity, bool>> IsFalse() => Build(false);

    /// <summary>p.Prop == value</summary>
    public Expression<Func<TEntity, bool>> EqualTo(bool value) => Build(value);

    private Expression<Func<TEntity, bool>> Build(bool value)
    {
        var body = Expression.Equal(_member, Expression.Constant(value));
        return Expression.Lambda<Func<TEntity, bool>>(body, _param);
    }
}
