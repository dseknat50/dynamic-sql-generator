using System.Linq.Expressions;

namespace DynamicSqlBuilder.Core.Query;

internal sealed partial class ExpressionToSqlVisitor
{
    protected override Expression VisitUnary(UnaryExpression node)
    {
        if (node.NodeType == ExpressionType.Not)
        {
            _sql.Append("NOT ");
            Visit(node.Operand);
            return node;
        }

        // Strip type casts (e.g. Convert(x, Int32)) and visit inner
        if (node.NodeType == ExpressionType.Convert)
        {
            Visit(node.Operand);
            return node;
        }

        return base.VisitUnary(node);
    }
}
