using System.Linq.Expressions;

namespace DynamicSqlBuilder.Core.Query;

internal sealed partial class ExpressionToSqlVisitor
{
    private void AppendParameter(object? value)
    {
        var name = AppendParameterReturningName(value);
        _sql.Append(name);
    }

    private string AppendParameterReturningName(object? value)
    {
        var name = $"@p{_paramIndex++}";
        _parameters[name] = value;
        return name;
    }

    private static bool IsNullConstant(Expression expr) =>
        expr is ConstantExpression { Value: null };

    private static string ToSqlOperator(ExpressionType type) => type switch
    {
        ExpressionType.Equal              => " = ",
        ExpressionType.NotEqual           => " <> ",
        ExpressionType.GreaterThan        => " > ",
        ExpressionType.GreaterThanOrEqual => " >= ",
        ExpressionType.LessThan           => " < ",
        ExpressionType.LessThanOrEqual    => " <= ",
        ExpressionType.AndAlso            => " AND ",
        ExpressionType.OrElse             => " OR ",
        ExpressionType.Add                => " + ",
        ExpressionType.Subtract           => " - ",
        ExpressionType.Multiply           => " * ",
        ExpressionType.Divide             => " / ",
        _ => throw new NotSupportedException($"Binary operator '{type}' is not supported.")
    };
}
