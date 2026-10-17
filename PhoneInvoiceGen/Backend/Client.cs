using PhoneInvoiceGen.Backend.Components;
using PhoneInvoiceGen.Backend.Saving;

namespace PhoneInvoiceGen.Backend;

public class Client : DBSavedItem, IListDisplayable
{
    private static List<Client> list = [];
    public static List<Client> List => [.. list];

    public static bool Add(string Name, string Company, string Email)
    {
        if (list.Find(x => x.Name == Name) is not null) return false;

        Client item = new() { Name = Name, Company = Company, Email = Email, CreatedBy = Profile.Curent.Name };
        list.Add(item);
        LocalStorage.Instance.database.Insert(item);
        return true;
    }

    public void Delete() => LocalStorage.Delete(this, list);
    public void Update() => LocalStorage.Update(this, list);

    public static void Replace(List<Client> clients) => list = clients;

    public string Name { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public IListDisplayable.Cell[] Column => [
        new(){ DisplayText = "Name", Sortable = true, InitialDirection = MudBlazor.SortDirection.Ascending },
        new(){ DisplayText = "Company", Sortable = true },
        new(){ DisplayText = "Email", Sortable = true }];
    public IListDisplayable.Cell[] Row => [
        new(){ DisplayText = Name },
        new(){ DisplayText = Company },
        new(){ DisplayText = Email }];
}
