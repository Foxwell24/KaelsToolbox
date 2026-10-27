using PhoneInvoiceGen.Backend.Components;
using PhoneInvoiceGen.Backend.Saving;

namespace PhoneInvoiceGen.Backend;

public class Client : DBSavedItem, IListDisplayable
{
    private static List<Client> list = [];
    public static List<Client> List => [.. list];

    public static bool Add(Personal_Info personal_Info, string Company)
    {
        //if (list.Find(x => x.Personal_Info.Name == personal_Info.Name) is not null) return false;

        //Client item = new() { Personal_Info = personal_Info, Company = Company, CreatedBy = Profile.Curent.Name };
        //list.Add(item);
        //LocalStorage.Instance.database.Insert(item);
        return true;
    }

    public void Delete() => LocalStorage.Delete(this, list);
    public void Update() => LocalStorage.Update(this, list);

    public static void Replace(List<Client> clients) => list = clients;

    public string Name { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    //public required Personal_Info Personal_Info { get; set; }

    public IListDisplayable.Cell[] Column => [
        new(){ DisplayText = "FullName", Sortable = true, InitialDirection = MudBlazor.SortDirection.Ascending },
        new(){ DisplayText = "Company", Sortable = true },
        new(){ DisplayText = "Contact", Sortable = false }];
    public IListDisplayable.Cell[] Row => [
        new(){ DisplayText = "Personal_Info.Name.GetFullName()"},
        new(){ DisplayText = Company },
        new(){ DisplayText = "Personal_Info.Contact.GetContactFormatted()" }];
}
