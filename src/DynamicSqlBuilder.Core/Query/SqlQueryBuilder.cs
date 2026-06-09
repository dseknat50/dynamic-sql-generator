using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace DynamicSqlBuilder.Core.Query;

/// <summary>
/// Fluent builder that uses expression trees to compose a parameterized SQL SELECT statement.
/// </summary>
public sealed class SqlQueryBuilder<T>
{
    private readonly string _tableName;
    private readonly List<string> _selectedColumns = [];
    private readonly List<(string Clause, LogicalOperator Connector)> _whereClauses = [];
    private readonly List<string> _orderByClauses = [];
    private readonly Dictionary<string, object?> _parameters = new();
    private int? _take;
    private int? _skip;
    private bool _distinct;

    public SqlQueryBuilder()
    {
        _tableName = typeof(T).Name + "s"; // simple pluralisation
    }

    public SqlQueryBuilder(string tableName)
    {
        _tableName = tableName;
    }

    // ── SELECT ────────────────────────────────────────────────────────────────

    /// <summary>Select specific columns via a projection expression.</summary>
    public SqlQueryBuilder<T> Select<TResult>(Expression<Func<T, TResult>> selector)
    {
        _selectedColumns.Clear();

        // new { p.Id, p.Name } → MemberInitExpression or NewExpression
        var body = selector.Body;

        if (body is NewExpression newExpr)
        {
            foreach (var arg in newExpr.Arguments.OfType<MemberExpression>())
                _selectedColumns.Add(arg.Member.Name);
        }
        else if (body is MemberInitExpression init)
        {
            foreach (var binding in init.Bindings.OfType<MemberAssignment>())
                _selectedColumns.Add(binding.Member.Name);
        }
        else if (body is MemberExpression memberExpr)
        {
            _selectedColumns.Add(memberExpr.Member.Name);
        }
        else
        {
            // Select all columns by default
            _selectedColumns.AddRange(GetEntityColumns());
        }

        return this;
    }

    /// <summary>Adds DISTINCT to the SELECT clause, eliminating duplicate rows.</summary>
    public SqlQueryBuilder<T> Distinct()
    {
        _distinct = true;
        return this;
    }

    /// <summary>Select specific columns by name — used by DistinctRegistry.</summary>
    public SqlQueryBuilder<T> SelectColumns(IEnumerable<string> columns)
    {
        _selectedColumns.Clear();
        _selectedColumns.AddRange(columns);
        return this;
    }

    /// <summary>Select all columns (default behaviour).</summary>
    public SqlQueryBuilder<T> SelectAll()
    {
        _selectedColumns.Clear();
        return this;
    }

    // ── WHERE ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Adds a WHERE predicate. <paramref name="connector"/> specifies how this clause
    /// joins the preceding one (ignored for the first clause).
    /// </summary>
    public SqlQueryBuilder<T> Where(Expression<Func<T, bool>> predicate,
        LogicalOperator connector = LogicalOperator.And)
    {
        var visitor = new ExpressionToSqlVisitor(_parameters, _parameters.Count);
        var clause = visitor.Translate(predicate.Body);
        _whereClauses.Add((clause, connector));
        return this;
    }

    /// <summary>
    /// Groups two or more predicates with OR inside parentheses and ANDs the group
    /// with whatever preceded it.
    /// Produces: (pred1 OR pred2 OR ...)
    /// </summary>
    public SqlQueryBuilder<T> WhereOr(params Expression<Func<T, bool>>[] predicates)
    {
        var parts = new List<string>(predicates.Length);
        foreach (var predicate in predicates)
        {
            var visitor = new ExpressionToSqlVisitor(_parameters, _parameters.Count);
            parts.Add(visitor.Translate(predicate.Body));
        }
        _whereClauses.Add(($"({string.Join(" OR ", parts)})", LogicalOperator.And));
        return this;
    }

    // ── ORDER BY ──────────────────────────────────────────────────────────────

    public SqlQueryBuilder<T> OrderBy<TKey>(Expression<Func<T, TKey>> keySelector)
        => AddOrderBy(keySelector, "ASC");

    public SqlQueryBuilder<T> OrderByDescending<TKey>(Expression<Func<T, TKey>> keySelector)
        => AddOrderBy(keySelector, "DESC");

    /// <summary>Adds an ORDER BY clause by column name string — used by the JSON query executor.</summary>
    public SqlQueryBuilder<T> OrderByColumn(string columnName, bool descending = false)
    {
        _orderByClauses.Add($"{columnName} {(descending ? "DESC" : "ASC")}");
        return this;
    }

    private SqlQueryBuilder<T> AddOrderBy<TKey>(Expression<Func<T, TKey>> keySelector, string direction)
    {
        if (keySelector.Body is MemberExpression member)
            _orderByClauses.Add($"{member.Member.Name} {direction}");
        return this;
    }

    // ── PAGINATION ────────────────────────────────────────────────────────────

    public SqlQueryBuilder<T> Take(int count)
    {
        _take = count;
        return this;
    }

    public SqlQueryBuilder<T> Skip(int count)
    {
        _skip = count;
        return this;
    }

    // ── BUILD ─────────────────────────────────────────────────────────────────

    public SqlQueryResult Build()
    {
        var sb = new StringBuilder();

        // SELECT
        var columns = _selectedColumns.Count > 0
            ? string.Join(", ", _selectedColumns)
            : "*";

        var distinctClause = _distinct ? "DISTINCT " : "";

        // TOP (SQL Server style) when Skip is not used
        if (_take.HasValue && !_skip.HasValue)
            sb.Append($"SELECT {distinctClause}TOP ({_take}) {columns}");
        else
            sb.Append($"SELECT {distinctClause}{columns}");

        sb.Append($" FROM {_tableName}");

        // WHERE
        if (_whereClauses.Count > 0)
        {
            var where = new StringBuilder(_whereClauses[0].Clause);
            for (int i = 1; i < _whereClauses.Count; i++)
            {
                var op = _whereClauses[i].Connector == LogicalOperator.Or ? "OR" : "AND";
                where.Append($"\n  {op} {_whereClauses[i].Clause}");
            }
            sb.Append($"\nWHERE {where}");
        }

        // ORDER BY
        if (_orderByClauses.Count > 0)
            sb.Append($"\nORDER BY {string.Join(", ", _orderByClauses)}");

        // OFFSET / FETCH (requires ORDER BY in SQL Server)
        if (_skip.HasValue)
        {
            if (_orderByClauses.Count == 0)
                sb.Append("\nORDER BY (SELECT NULL)");

            sb.Append($"\nOFFSET {_skip} ROWS");

            if (_take.HasValue)
                sb.Append($"\nFETCH NEXT {_take} ROWS ONLY");
        }

        return new SqlQueryResult
        {
            Sql = sb.ToString(),
            Parameters = _parameters
        };
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static IEnumerable<string> GetEntityColumns() =>
        typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                 .Select(p => p.Name);
}
