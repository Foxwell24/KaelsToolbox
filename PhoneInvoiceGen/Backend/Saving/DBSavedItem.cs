using SQLite;

namespace PhoneInvoiceGen.Backend.Saving;

public class DBSavedItem
{

    [PrimaryKey, AutoIncrement, Unique]
    public int ID { get; init; }

    public DateTime Created { get; init; } = DateTime.UtcNow;
    public DateTime Modified { get; set; } = DateTime.UtcNow;
    public DateTime? Deleted { get; set; }
}