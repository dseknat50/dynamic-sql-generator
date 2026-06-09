using DynamicSqlBuilder.Core.Models;

namespace DynamicSqlBuilder.Core.Filters;

[DistinctColumnBuilder("Category")]
public sealed class DistinctCategory : IDistinctColumn<Product>
{
    public string ColumnName => "Category";
}
