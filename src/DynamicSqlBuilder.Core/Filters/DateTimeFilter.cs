using System.Linq.Expressions;

namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Builds WHERE expressions for DateTime properties.
/// </summary>
public sealed class DateTimeFilter<TEntity>
{
    private readonly ParameterExpression _param;
    private readonly Expression _member;

    public DateTimeFilter(Expression<Func<TEntity, DateTime>> selector)
    {
        _param  = selector.Parameters[0];
        _member = selector.Body;
    }

    /// <summary>p.Prop == value</summary>
    public Expression<Func<TEntity, bool>> EqualTo(DateTime value) =>
        Build(Expression.Equal(_member, Const(value)));

    /// <summary>p.Prop > value</summary>
    public Expression<Func<TEntity, bool>> After(DateTime value) =>
        Build(Expression.GreaterThan(_member, Const(value)));

    /// <summary>p.Prop >= value</summary>
    public Expression<Func<TEntity, bool>> AfterOrOn(DateTime value) =>
        Build(Expression.GreaterThanOrEqual(_member, Const(value)));

    /// <summary>p.Prop &lt; value</summary>
    public Expression<Func<TEntity, bool>> Before(DateTime value) =>
        Build(Expression.LessThan(_member, Const(value)));

    /// <summary>p.Prop &lt;= value</summary>
    public Expression<Func<TEntity, bool>> BeforeOrOn(DateTime value) =>
        Build(Expression.LessThanOrEqual(_member, Const(value)));

    /// <summary>p.Prop >= from AND p.Prop &lt;= to</summary>
    public Expression<Func<TEntity, bool>> Between(DateTime from, DateTime to)
    {
        var lower = Expression.GreaterThanOrEqual(_member, Const(from));
        var upper = Expression.LessThanOrEqual(_member, Const(to));
        return Build(Expression.AndAlso(lower, upper));
    }

    private static ConstantExpression Const(DateTime value) =>
        Expression.Constant(value, typeof(DateTime));

    private Expression<Func<TEntity, bool>> Build(Expression body) =>
        Expression.Lambda<Func<TEntity, bool>>(body, _param);
}
