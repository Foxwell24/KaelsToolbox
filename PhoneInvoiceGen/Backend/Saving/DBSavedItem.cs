using SQLite;

namespace PhoneInvoiceGen.Backend.Saving;

public class DBSavedItem
{

    [PrimaryKey, AutoIncrement, Unique]
    public int ID { get; init; }

    public string CreatedBy { get; init; } = "System";
    public DateTime Created { get; init; } = DateTime.UtcNow;
    public DateTime Modified { get; set; } = DateTime.UtcNow;
    public DateTime? Deleted { get; set; }

    /// <summary>
    /// DO NOT USE, Use <see cref="Modify"/> instead
    /// </summary>
    public string ModifiedLog { get; set; } = "TIME,EDITOR,PROPERTY NAME,OLD VALUE,NEW VALUE\n";

    public void Modify(string propertyName, string oldValue, string newValue)
    {
        if (propertyName.Equals(nameof(ModifiedLog))) return;
        ModifiedLog += $"{GetFormattedDateTime(DateTime.UtcNow)},{Profile.Curent.Name},{propertyName},{oldValue},{newValue}\n";
    }

    public static string GetFormattedDateTime(DateTime time) => time.ToString("yyyy/MM/dd HH:mm:ss");
}