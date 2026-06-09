namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Marks a distinct-column class with the entity property name it handles,
/// enabling the DistinctRegistry to discover and map it by name.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class DistinctColumnBuilderAttribute : Attribute
{
    public string PropertyName { get; }

    public DistinctColumnBuilderAttribute(string propertyName)
    {
        PropertyName = propertyName;
    }
}
