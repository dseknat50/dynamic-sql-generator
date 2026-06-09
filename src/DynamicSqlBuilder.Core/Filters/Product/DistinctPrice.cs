using DynamicSqlBuilder.Core.Models;

namespace DynamicSqlBuilder.Core.Filters;

[DistinctColumnBuilder("Price")]
public sealed class DistinctPrice : IDistinctColumn<Product>
{
    public string ColumnName => "Price";
}
