using System.Linq.Expressions;

namespace DynamicSqlBuilder.Core.Query;

internal sealed partial class ExpressionToSqlVisitor
{
    protected override Expression VisitMember(MemberExpression node)
    {
        // Closure variable captured in a lambda — evaluate it as a constant value
        if (node.Expression is ConstantExpression or MemberExpression { Expression: ConstantExpression })
        {
            var value = Expression.Lambda(node).Compile().DynamicInvoke();
            AppendParameter(value);
            return node;
        }

        // Direct property access on the entity parameter
        _sql.Append(node.Member.Name);
        return node;
    }
}
