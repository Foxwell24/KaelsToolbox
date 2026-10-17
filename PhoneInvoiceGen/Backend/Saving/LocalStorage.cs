using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneInvoiceGen.Backend.Saving;

internal class LocalStorage
{
    public static LocalStorage Instance = new();

    // https://github.com/praeclarum/sqlite-net
    public SQLiteConnection database;

    public LocalStorage()
    {
        database = new SQLiteConnection(Path.Combine(FileSystem.Current.AppDataDirectory, "SaveData.db"));

        GetData();
    }

    public static bool Ping() => Instance is not null;

    public static string InvoicePath(Invoice invoice)
    {
        Directory.CreateDirectory(Path.Combine(FileSystem.Current.AppDataDirectory, "PDFs"));
        return Path.Combine(Path.Combine(FileSystem.Current.AppDataDirectory, "PDFs"), InvoiceFileName(invoice));
    }
    public static string InvoiceFileName(Invoice invoice) => $"{invoice.Profile.Company} - {invoice.Number}.pdf";
    public static async void OpenPDF(Invoice invoice)
    {
        OpenFileRequest file = new(InvoiceFileName(invoice), new ReadOnlyFile(InvoicePath(invoice)));
        await Launcher.OpenAsync(file);
    }
    
    private async void GetData(bool getDeleted = false)
    {
        await Task.Delay(1); // Allows time for database to open

        // Additional arguments used in all the commands, put \n at start of each
        string AditionalArgs = string.Empty;
        if (!getDeleted) AditionalArgs += $"\nWHERE {nameof(DBSavedItem.Deleted)} IS NULL";


        // Get Profile
        database.CreateTable<Profile>();
        List<Profile> profiles = database.Query<Profile>(
            $"SELECT * FROM {nameof(Profile)}\n" +
            $"WHERE {nameof(DBSavedItem.Deleted)} IS NULL\n" +
            $"ORDER BY {nameof(DBSavedItem.Modified)}\n" +
            $"LIMIT 1");
        if (profiles.Count != 0) Profile.SetCurent(profiles[0], false);
        else
        {
            Profile defaultProfile = new();
            database.Insert(defaultProfile);
            Profile.SetCurent(defaultProfile, false);
        }

        // Create tables, does nothing if already exists
        database.CreateTable<Item>();
        database.CreateTable<Client>();
        database.CreateTable<Invoice>();

        // get all non-deleted objects
        List<Item> items = database.Query<Item>($"SELECT * FROM {nameof(Item)} {AditionalArgs}");
        List<Client> clients = database.Query<Client>($"SELECT * FROM {nameof(Client)} {AditionalArgs}");
        List<Invoice> invoices = database.Query<Invoice>($"SELECT * FROM {nameof(Invoice)} {AditionalArgs}");

        // populate save data into the app
        if (items.Count != 0) Item.ReplaceList(items);
        if (clients.Count != 0) Client.Replace(clients);
        if (invoices.Count != 0) Invoice.Replace(invoices);
    }

    public static void Delete<T>(T item, List<T> list) where T : DBSavedItem
    {
        item.Deleted = DateTime.UtcNow;
        Update(item, list);
        list.Remove(item);
    }
    public static bool Update<T>(T item, List<T> list) where T : DBSavedItem
    {
        // find item in the existing list, return if none fcund
        var found = list.FindIndex(_item => _item.ID == item.ID);
        if (found == -1) return false;

        // get all columns for this Item and check if they changed, and log the changes
        bool modified = false;
        var mapping = Instance.database.GetMapping<T>();
        foreach (var col in mapping.Columns)
        {
            object newValue = col.GetValue(item);
            object oldValue = col.GetValue(list[found]);
            if (newValue == oldValue) continue;

            item.Modify(col.PropertyName, oldValue?.ToString() ?? "null", newValue?.ToString() ?? "null");
            modified = true;
        }

        // if no modifications, no need to do anything, leave
        if (!modified) return false;


        if (item.Deleted is not null) list.RemoveAt(found); // if one of the changes was its now deleted, remove it from the list
        else list[found] = item; // else set to new updated version of the item

        Instance.database.InsertOrReplace(item);

        return true;
    }
}
