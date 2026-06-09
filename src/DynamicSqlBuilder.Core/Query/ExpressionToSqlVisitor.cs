using System.Linq.Expressions;
using System.Text;

namespace DynamicSqlBuilder.Core.Query;

/// <summary>
/// Walks an expression tree and translates it into a parameterized SQL fragment.
/// </summary>
internal sealed partial class ExpressionToSqlVisitor : ExpressionVisitor
{
    private readonly StringBuilder _sql = new();
    private readonly Dictionary<string, object?> _parameters;
    private int _paramIndex;

    public ExpressionToSqlVisitor(Dictionary<string, object?> parameters, int startIndex = 0)
    {
        _parameters = parameters;
        _paramIndex = startIndex;
    }

    public string Translate(Expression expression)
    {
        _sql.Clear();
        Visit(expression);
        return _sql.ToString();
    }
}
