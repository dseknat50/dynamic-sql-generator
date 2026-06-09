namespace DynamicSqlBuilder.Core.Query;

public class SqlQueryResult
{
    public string Sql { get; init; } = string.Empty;
    public IReadOnlyDictionary<string, object?> Parameters { get; init; } = new Dictionary<string, object?>();

    public override string ToString()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("SQL:");
        sb.AppendLine(Sql);

        if (Parameters.Count > 0)
        {
            sb.AppendLine("\nParameters:");
            foreach (var (name, value) in Parameters)
                sb.AppendLine($"  {name} = {value ?? "NULL"}");
        }

        return sb.ToString();
    }
}
