using DynamicSqlBuilder.Core.Models;

namespace DynamicSqlBuilder.Core.Filters;

[DistinctColumnBuilder("Stock")]
public sealed class DistinctStock : IDistinctColumn<Product>
{
    public string ColumnName => "Stock";
}
