using DynamicSqlBuilder.Core.Models;

namespace DynamicSqlBuilder.Core.Filters;

[DistinctColumnBuilder("Name")]
public sealed class DistinctName : IDistinctColumn<Product>
{
    public string ColumnName => "Name";
}
