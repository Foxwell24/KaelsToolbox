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

    public bool Ping() => Instance is not null;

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

    public LocalStorage()
    {
        database = new SQLiteConnection(Path.Combine(FileSystem.Current.AppDataDirectory, "SaveData.db"));

        GetData();
    }

    private async void GetData()
    {
        await Task.Delay(1);

        // Get Profile
        database.CreateTable<Profile>();
        List<Profile> profiles = database.Query<Profile>($"SELECT * FROM {nameof(Profile)} WHERE {nameof(Profile.Deleted)} IS NULL\nORDER BY {nameof(Profile.Modified)}\nLIMIT 1");
        if (profiles.Count != 0) Profile.SetCurent(profiles[0], false);
        else
        {
            Profile defaultProfile = new();
            database.Insert(defaultProfile);
            Profile.SetCurent(defaultProfile, false);
        }

        // Get Items
        database.CreateTable<Item>();
        List<Item> items = database.Query<Item>($"SELECT * FROM {nameof(Item)}");
        if (items.Count != 0) Item.ReplaceList([.. items.Where(obj=>obj.Deleted is null)]);

        // Get Clients
        database.CreateTable<Client>();
        List<Client> clients = database.Query<Client>($"SELECT * FROM {nameof(Client)}");
        if (clients.Count != 0) Client.Replace([.. clients.Where(obj => obj.Deleted is null)]);


        // Get Invoices
        database.CreateTable<Invoice>();
        List<Invoice> invoices = database.Query<Invoice>($"SELECT * FROM {nameof(Invoice)}");
        if (invoices.Count != 0) Invoice.Replace([.. invoices.Where(obj => obj.Deleted is null)]);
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
