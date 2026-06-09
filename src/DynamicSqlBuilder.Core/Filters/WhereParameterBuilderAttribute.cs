namespace DynamicSqlBuilder.Core.Filters;

/// <summary>
/// Marks a property filter class with the entity property name it handles,
/// enabling the FilterRegistry to discover and map it by name.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class WhereParameterBuilderAttribute : Attribute
{
    public string PropertyName { get; }

    public WhereParameterBuilderAttribute(string propertyName)
    {
        PropertyName = propertyName;
    }
}
