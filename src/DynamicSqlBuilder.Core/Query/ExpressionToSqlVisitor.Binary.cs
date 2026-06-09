using System.Linq.Expressions;

namespace DynamicSqlBuilder.Core.Query;

internal sealed partial class ExpressionToSqlVisitor
{
    protected override Expression VisitBinary(BinaryExpression node)
    {
        _sql.Append('(');

        // Handle null comparisons specially: x.Prop == null → x.Prop IS NULL
        if (IsNullConstant(node.Right) && node.NodeType is ExpressionType.Equal or ExpressionType.NotEqual)
        {
            Visit(node.Left);
            _sql.Append(node.NodeType == ExpressionType.Equal ? " IS NULL" : " IS NOT NULL");
            _sql.Append(')');
            return node;
        }

        if (IsNullConstant(node.Left) && node.NodeType is ExpressionType.Equal or ExpressionType.NotEqual)
        {
            Visit(node.Right);
            _sql.Append(node.NodeType == ExpressionType.Equal ? " IS NULL" : " IS NOT NULL");
            _sql.Append(')');
            return node;
        }

        Visit(node.Left);
        _sql.Append(ToSqlOperator(node.NodeType));
        Visit(node.Right);

        _sql.Append(')');
        return node;
    }
}
