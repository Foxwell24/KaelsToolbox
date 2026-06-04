namespace KaelsToolBox_2.Database;

/// <summary>
/// The goal of this is a variable object that can be put into and retreived from any database
/// </summary>
public struct DatabaseItem
{
    private static readonly object Lock = new();
    public DatabaseItem()
    {
    }

    #region Props
    public string ID { get; init; } = Guid.NewGuid().ToString();
    private DateTime createdAt { get; init; } = DateTime.UtcNow;
    private bool isDeleted { get; set; } = false;
    private List<Change> changes { get; set; } = [];
    private List<Property> properties { get; set; } = [];
    #endregion


    public readonly DateTime CreatedAt => createdAt;
    public bool IsDeleted(bool? value = null, string? note = null)
    {
        if (value is bool Value && note is string Note)
        {
            LogChange(nameof(isDeleted), isDeleted.ToString(), Value.ToString(), Note);
            isDeleted = Value;
        }
        return isDeleted;
    }
    public readonly List<Property> Properties => [.. properties];
    public readonly List<Change> Changes => [.. changes];

    public readonly Property? Get(string Name)
    {
        return properties.FirstOrDefault(prop => prop.Name == Name);
    }
    /// <summary>
    /// Threadsafe. Adds or Updates property in Item
    /// </summary>
    /// <param name="property"></param>
    /// <param name="Note"></param>
    public readonly void Set(Property property, string Note)
    {
        lock (Lock)
        {
            int foundIndex = properties.FindIndex(prop => prop.Name == property.Name);

            if (foundIndex == -1)
            {
                LogChange(property.Name, string.Empty, property.Value, Note);
                properties.Add(property);
            }
            else
            {
                LogChange(property.Name, properties[foundIndex].Value, property.Value, Note);
                properties[foundIndex] = property;
            }
        }

    }

    public struct Change(string iD, DateTime createdAt, string propertyName, string propertyValue_Old, string propertyValue_New, string note)
    {
        public string ID { get; set; } = iD;
        public DateTime CreatedAt { get; set; } = createdAt;
        public string PropertyName { get; set; } = propertyName;
        public string PropertyValue_Old { get; set; } = propertyValue_Old;
        public string PropertyValue_New { get; set; } = propertyValue_New;
        public string Note { get; set; } = note;
    }
    public struct Property
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string[] Arguments { get; set; }
    }

    private readonly void LogChange(string PropertyName,  string PropertyValue_Old, string PropertyValue_New, string Note)
    {
        changes.Add(new Change(Guid.NewGuid().ToString(), DateTime.UtcNow, PropertyName, PropertyValue_Old, PropertyValue_New, Note));
    }
}
