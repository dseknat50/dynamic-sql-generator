using System.Linq.Expressions;

namespace DynamicSqlBuilder.Core.Query;

internal sealed partial class ExpressionToSqlVisitor
{
    protected override Expression VisitConstant(ConstantExpression node)
    {
        if (node.Value is null)
        {
            _sql.Append("NULL");
            return node;
        }

        AppendParameter(node.Value);
        return node;
    }
}
