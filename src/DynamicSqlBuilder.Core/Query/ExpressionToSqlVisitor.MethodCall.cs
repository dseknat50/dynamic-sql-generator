using System.Linq.Expressions;

namespace DynamicSqlBuilder.Core.Query;

internal sealed partial class ExpressionToSqlVisitor
{
    protected override Expression VisitMethodCall(MethodCallExpression node)
    {
        var method = node.Method.Name;
        var declType = node.Method.DeclaringType;

        // string.Contains / StartsWith / EndsWith → LIKE
        if (declType == typeof(string))
        {
            switch (method)
            {
                case nameof(string.Contains):
                    Visit(node.Object);
                    _sql.Append(" LIKE '%' + ");
                    Visit(node.Arguments[0]);
                    _sql.Append(" + '%'");
                    return node;

                case nameof(string.StartsWith):
                    Visit(node.Object);
                    _sql.Append(" LIKE ");
                    Visit(node.Arguments[0]);
                    _sql.Append(" + '%'");
                    return node;

                case nameof(string.EndsWith):
                    Visit(node.Object);
                    _sql.Append(" LIKE '%' + ");
                    Visit(node.Arguments[0]);
                    return node;

                case nameof(string.IsNullOrEmpty):
                    _sql.Append('(');
                    Visit(node.Arguments[0]);
                    _sql.Append(" IS NULL OR ");
                    Visit(node.Arguments[0]);
                    _sql.Append(" = '')");
                    return node;
            }
        }

        // Enumerable.Contains / List<T>.Contains → IN (...)
        if (method == nameof(Enumerable.Contains))
        {
            // Static Enumerable.Contains(collection, element)
            Expression collectionExpr = node.Method.IsStatic ? node.Arguments[0] : node.Object!;
            Expression elementExpr   = node.Method.IsStatic ? node.Arguments[1] : node.Arguments[0];

            var collection = Expression.Lambda(collectionExpr).Compile().DynamicInvoke();
            var values = new List<string>();

            if (collection is System.Collections.IEnumerable enumerable)
            {
                foreach (var item in enumerable)
                    values.Add(AppendParameterReturningName(item));
            }

            Visit(elementExpr);
            _sql.Append(" IN (");
            _sql.Append(string.Join(", ", values));
            _sql.Append(')');
            return node;
        }

        throw new NotSupportedException($"Method '{node.Method.DeclaringType?.Name}.{method}' is not supported in SQL translation.");
    }
}
