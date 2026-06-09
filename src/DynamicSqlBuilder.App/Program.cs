using System.Text.RegularExpressions;
using DynamicSqlBuilder.Core.Filters;
using DynamicSqlBuilder.Core.Models;
using DynamicSqlBuilder.Core.Query;
using Microsoft.Data.Sqlite;
using static DynamicSqlBuilder.Core.Query.LogicalOperator;

var dbPath = FindDatabase();
using var connection = new SqliteConnection($"Data Source={dbPath}");
connection.Open();

if (args.Contains("--seed"))
{
    int count = 1_000_000;
    var countArg = args.SkipWhile(a => a != "--seed").Skip(1).FirstOrDefault();
    if (countArg != null && int.TryParse(countArg, out int parsed))
        count = parsed;

    DatabaseSeeder.Seed(connection, count);
    return;
}

Console.WriteLine("=== Dynamic SQL Query Builder — Results from SQLite ===");
Console.WriteLine($"Database: {dbPath}\n");

// ── 1. Simple WHERE with comparison operators ─────────────────────────────────
PrintSection("1. Simple equality + greater-than filter");

var q1 = new SqlQueryBuilder<Product>()
    .Where(p => p.IsActive == true && p.Price > 50m)
    .Build();

RunQuery(connection, q1);

// ── 2. Column projection (SELECT specific columns) ────────────────────────────
PrintSection("2. Column projection + category filter");

var q2 = new SqlQueryBuilder<Product>()
    .Select(p => new { p.Id, p.Name, p.Price })
    .Where(p => p.Category == "Electronics")
    .Build();

RunQuery(connection, q2);

// ── 3. String methods → LIKE ──────────────────────────────────────────────────
PrintSection("3. String.StartsWith / Contains → LIKE");

var q3 = new SqlQueryBuilder<Product>()
    .Select(p => new { p.Id, p.Name })
    .Where(p => p.Name.StartsWith("Pro") || p.Category.Contains("tech"))
    .Build();

RunQuery(connection, q3);

// ── 4. Captured closure variables ────────────────────────────────────────────
PrintSection("4. Captured local variables in lambda");

decimal minPrice = 100m;
decimal maxPrice = 500m;
string targetCategory = "Books";

var q4 = new SqlQueryBuilder<Product>()
    .Where(p => p.Price >= minPrice && p.Price <= maxPrice && p.Category == targetCategory)
    .OrderBy(p => p.Price)
    .Build();

RunQuery(connection, q4);

// ── 5. IN list via List.Contains ─────────────────────────────────────────────
PrintSection("5. List.Contains → IN (...)");

var allowedCategories = new List<string> { "Electronics", "Books", "Clothing" };

var q5 = new SqlQueryBuilder<Product>()
    .Select(p => new { p.Id, p.Name, p.Category, p.Price })
    .Where(p => allowedCategories.Contains(p.Category) && p.Stock > 0)
    .OrderByDescending(p => p.Price)
    .Take(5)
    .Build();

RunQuery(connection, q5);

// ── 6. Pagination (OFFSET / FETCH) ────────────────────────────────────────────
PrintSection("6. Pagination — page 3, 10 items per page");

var q6 = new SqlQueryBuilder<Product>()
    .Select(p => new { p.Id, p.Name, p.Price })
    .Where(p => p.IsActive == true)
    .OrderBy(p => p.Name)
    .Skip(20)
    .Take(10)
    .Build();

RunQuery(connection, q6);

// ── 7. Null checks → IS NULL / IS NOT NULL ───────────────────────────────────
PrintSection("7. Null check → IS NULL / IS NOT NULL");

var q7 = new SqlQueryBuilder<Order>("Orders")
    .Where(o => o.Status != null && o.TotalAmount > 0m)
    .OrderByDescending(o => o.OrderDate)
    .Build();

RunQuery(connection, q7);

// ── 8. Composing multiple Where calls (AND chaining) ─────────────────────────
PrintSection("8. Multiple .Where() calls — each ANDed");

int minStock = 10;

var q8 = new SqlQueryBuilder<Product>()
    .Select(p => new { p.Id, p.Name, p.Stock })
    .Where(p => p.IsActive == true)
    .Where(p => p.Stock >= minStock)
    .Where(p => p.Category != "Discontinued")
    .OrderBy(p => p.Name)
    .Take(20)
    .Build();

RunQuery(connection, q8);

// ── 9-12. Registry-driven dynamic filters ─────────────────────────────────────
var productRegistry = new FilterRegistry<Product>(typeof(PriceFilter).Assembly);

PrintSection("9. Same as q1 — driven by a {property: {Value, Operator}} request");

var q9 = productRegistry
    .ApplyFilters(new SqlQueryBuilder<Product>(), new Dictionary<string, FilterRequest>
    {
        ["IsActive"] = new() { Value = true, Operator = "=" },
        ["Price"]    = new() { Value = 50m,  Operator = ">" },
    })
    .Build();

RunQuery(connection, q9);

PrintSection("10. String operators — Name StartsWith + Category equals");

var q10 = productRegistry
    .ApplyFilters(new SqlQueryBuilder<Product>().Select(p => new { p.Id, p.Name, p.Category }), new Dictionary<string, FilterRequest>
    {
        ["Name"]     = new() { Value = "Pro",         Operator = "StartsWith" },
        ["Category"] = new() { Value = "Electronics", Operator = "="         },
    })
    .Build();

RunQuery(connection, q10);

PrintSection("11. Between operator — Price 100–500, active only");

var q11 = productRegistry
    .ApplyFilters(new SqlQueryBuilder<Product>(), new Dictionary<string, FilterRequest>
    {
        ["Price"]    = new() { Value = 100m, Value2 = 500m, Operator = "Between" },
        ["IsActive"] = new() { Value = true,                Operator = "="       },
    })
    .OrderBy(p => p.Price)
    .Build();

RunQuery(connection, q11);

PrintSection("12. Unknown keys are silently skipped (safe for sparse API requests)");

var q12 = productRegistry
    .ApplyFilters(new SqlQueryBuilder<Product>().Select(p => new { p.Id, p.Name, p.Stock }), new Dictionary<string, FilterRequest>
    {
        ["Stock"]       = new() { Value = 0,  Operator = ">"  },
        ["NonExistent"] = new() { Value = 99, Operator = "="  },
    })
    .Build();

RunQuery(connection, q12);

// ── 13-15. Order registry-driven dynamic filters ──────────────────────────────
var orderRegistry = new FilterRegistry<Order>(typeof(TotalAmountFilter).Assembly);

PrintSection("13. Order — TotalAmount > 0 AND Status != Cancelled");

var q13 = orderRegistry
    .ApplyFilters(new SqlQueryBuilder<Order>("Orders"), new Dictionary<string, FilterRequest>
    {
        ["TotalAmount"] = new() { Value = 0m,           Operator = ">"  },
        ["Status"]      = new() { Value = "Cancelled",  Operator = "!=" },
    })
    .OrderByDescending(o => o.OrderDate)
    .Build();

RunQuery(connection, q13);

PrintSection("14. Order — date range with Between + customer filter");

var q14 = orderRegistry
    .ApplyFilters(new SqlQueryBuilder<Order>("Orders"), new Dictionary<string, FilterRequest>
    {
        ["CustomerId"] = new() { Value = 42,                              Operator = "="       },
        ["OrderDate"]  = new() { Value = new DateTime(2024, 1, 1),
                                 Value2 = new DateTime(2024, 12, 31),     Operator = "Between" },
    })
    .OrderBy(o => o.OrderDate)
    .Build();

RunQuery(connection, q14);

PrintSection("15. Order — Status StartsWith + TotalAmount range");

var q15 = orderRegistry
    .ApplyFilters(new SqlQueryBuilder<Order>("Orders"), new Dictionary<string, FilterRequest>
    {
        ["Status"]      = new() { Value = "Pen",  Operator = "StartsWith" },
        ["TotalAmount"] = new() { Value = 100m, Value2 = 5000m, Operator = "Between" },
    })
    .Build();

RunQuery(connection, q15);

// ── 16-18. DistinctRegistry ───────────────────────────────────────────────────
var productDistinctRegistry = new DistinctRegistry<Product>(typeof(DistinctPrice).Assembly);

PrintSection("16. SELECT DISTINCT Price — single column");

var q16 = productDistinctRegistry
    .ApplyDistinct(new SqlQueryBuilder<Product>(), ["Price"])
    .Build();

RunQuery(connection, q16);

PrintSection("17. SELECT DISTINCT Name, Stock — multiple columns");

var q17 = productDistinctRegistry
    .ApplyDistinct(new SqlQueryBuilder<Product>(), ["Name", "Stock"])
    .Build();

RunQuery(connection, q17);

PrintSection("18. DISTINCT + WHERE combined — distinct active categories with price filter");

var q18 = productDistinctRegistry
    .ApplyDistinct(
        productRegistry.ApplyFilters(
            new SqlQueryBuilder<Product>(),
            new Dictionary<string, FilterRequest>
            {
                ["IsActive"] = new() { Value = true, Operator = "=" },
                ["Price"]    = new() { Value = 20m,  Operator = ">" },
            }),
        ["Category", "Name"])
    .Build();

RunQuery(connection, q18);

// ── 19-21. OR conditions and grouped OR ───────────────────────────────────────
PrintSection("19. Top-level OR between .Where() calls");

var q19 = new SqlQueryBuilder<Product>()
    .Where(p => p.IsActive == true)
    .Where(p => p.Price > 100m, Or)
    .Build();

RunQuery(connection, q19);

PrintSection("20. Grouped OR — (Cat = 'Electronics' OR Cat = 'Books') AND Price > 50");

var q20 = new SqlQueryBuilder<Product>()
    .WhereOr(
        p => p.Category == "Electronics",
        p => p.Category == "Books")
    .Where(p => p.Price > 50m)
    .Build();

RunQuery(connection, q20);

PrintSection("21. Registry-driven OR filters — Price > 20 OR Stock > 5");

var q21 = productRegistry
    .ApplyFilters(
        new SqlQueryBuilder<Product>().Select(p => new { p.Id, p.Name, p.Price, p.Stock }),
        new Dictionary<string, FilterRequest>
        {
            ["Price"] = new() { Value = 20m, Operator = ">" },
            ["Stock"] = new() { Value = 5,   Operator = ">" },
        },
        Or)
    .Build();

RunQuery(connection, q21);

// ── Helpers ───────────────────────────────────────────────────────────────────

static string FindDatabase()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir != null)
    {
        var candidate = Path.Combine(dir.FullName, "data", "dynamicsql.db");
        if (File.Exists(candidate)) return candidate;
        dir = dir.Parent;
    }
    throw new FileNotFoundException(
        "data/dynamicsql.db not found. Run: sqlite3 data/dynamicsql.db < data/seed.sql");
}

static string AdaptForSqlite(string sql)
{
    // LIKE string concat: SQL Server uses +, SQLite uses ||
    sql = sql.Replace("'%' + ", "'%' || ").Replace(" + '%'", " || '%'");

    // TOP (N) → remove from SELECT, append LIMIT N at the end
    var topMatch = Patterns.Top.Match(sql);
    if (topMatch.Success)
    {
        int n = int.Parse(topMatch.Groups[1].Value);
        sql = sql.Replace(topMatch.Value, "");
        sql += $"\nLIMIT {n}";
    }

    // OFFSET X ROWS / FETCH NEXT Y ROWS ONLY → LIMIT Y OFFSET X
    sql = Patterns.OffsetFetch.Replace(sql,
        m => $"\nLIMIT {m.Groups[2].Value} OFFSET {m.Groups[1].Value}");

    // OFFSET X ROWS without FETCH → LIMIT -1 OFFSET X
    sql = Patterns.OffsetOnly.Replace(sql,
        m => $"\nLIMIT -1 OFFSET {m.Groups[1].Value}");

    // ORDER BY (SELECT NULL) is SQL Server only; remove it for SQLite
    sql = sql.Replace("\nORDER BY (SELECT NULL)", "");

    return sql;
}

static void RunQuery(SqliteConnection conn, SqlQueryResult result)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(result.Sql);
    Console.ResetColor();

    if (result.Parameters.Count > 0)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        foreach (var (name, value) in result.Parameters)
            Console.WriteLine($"  {name,-6} = {value ?? "NULL"}");
        Console.ResetColor();
    }

    try
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = AdaptForSqlite(result.Sql);

        foreach (var (name, value) in result.Parameters)
        {
            var sqliteValue = value switch
            {
                decimal d   => (double)d,
                bool b      => b ? 1 : 0,
                DateTime dt => dt.ToString("yyyy-MM-ddTHH:mm:ss"),
                null        => DBNull.Value,
                _           => value
            };
            cmd.Parameters.AddWithValue(name, sqliteValue);
        }

        using var reader = cmd.ExecuteReader();
        PrintResults(reader);
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  [error: {ex.Message}]");
        Console.ResetColor();
    }
}

static void PrintResults(SqliteDataReader reader)
{
    var columns = Enumerable.Range(0, reader.FieldCount)
        .Select(i => reader.GetName(i))
        .ToList();

    var rows = new List<string[]>();
    while (reader.Read())
    {
        var row = new string[reader.FieldCount];
        for (int i = 0; i < reader.FieldCount; i++)
            row[i] = reader.IsDBNull(i) ? "NULL" : reader.GetValue(i)?.ToString() ?? "";
        rows.Add(row);
    }

    if (rows.Count == 0)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("  (no rows)");
        Console.ResetColor();
        return;
    }

    var widths = columns.Select((c, i) =>
        Math.Max(c.Length, rows.Max(r => r[i].Length))).ToArray();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(string.Join(" | ", columns.Select((c, i) => c.PadRight(widths[i]))));
    Console.WriteLine(string.Join("-+-", widths.Select(w => new string('-', w))));
    foreach (var row in rows)
        Console.WriteLine(string.Join(" | ", row.Select((v, i) => v.PadRight(widths[i]))));
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine($"  ({rows.Count} row{(rows.Count == 1 ? "" : "s")})");
    Console.ResetColor();
}

static void PrintSection(string title)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"\n── {title} ──");
    Console.ResetColor();
}

internal static class Patterns
{
    internal static readonly Regex Top =
        new(@"TOP \((\d+)\) ", RegexOptions.Compiled);
    internal static readonly Regex OffsetFetch =
        new(@"\nOFFSET (\d+) ROWS\s*\nFETCH NEXT (\d+) ROWS ONLY", RegexOptions.Compiled);
    internal static readonly Regex OffsetOnly =
        new(@"\nOFFSET (\d+) ROWS$", RegexOptions.Compiled);
}