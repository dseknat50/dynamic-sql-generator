using System.Text.Json;

namespace DynamicSqlBuilder.App;

sealed class QueryRequest
{
    public string?            TableName  { get; set; }
    public List<string>?      Select     { get; set; }
    public List<string>?      Distinct   { get; set; }
    public List<FilterCondition>? OrGroup { get; set; }
    public List<FilterCondition>? Where  { get; set; }
    public string             WhereLogic { get; set; } = "And";
    public List<OrderByClause>?  OrderBy { get; set; }
    public int?               Skip       { get; set; }
    public int?               Take       { get; set; }
}

sealed class FilterCondition
{
    public string       Field    { get; set; } = "";
    public JsonElement? Value    { get; set; }
    public JsonElement? Value2   { get; set; }
    public string       Operator { get; set; } = "=";
}

sealed class OrderByClause
{
    public string Column    { get; set; } = "";
    public string Direction { get; set; } = "Asc";
}
