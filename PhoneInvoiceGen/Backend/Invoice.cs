using Newtonsoft.Json;
using PhoneInvoiceGen.Backend.Components;
using PhoneInvoiceGen.Backend.Saving;
using SQLite;

namespace PhoneInvoiceGen.Backend;

public class Invoice : DBSavedItem, IListDisplayable
{
    private static List<Invoice> list = [];
    public static List<Invoice> List => [.. list];
    public static Invoice? Add(string InvoiceNumber, Client Client, List<Item.Bill> Bills, PaymentTerms Terms)
    {
        if (Profile.Curent is null) return null;

        list.Insert(0, new(InvoiceNumber, Profile.Curent, Client, Terms, Bills) { CreatedBy = Profile.Curent.Name });
        LocalStorage.Instance.database.Insert(list[0]);
        return list[0];
    }
    public static void Replace(List<Invoice> invoices) => list = invoices;


    public Invoice(string number, Profile profile, Client client, PaymentTerms terms, List<Item.Bill> bills)
    {
        Number = number;
        Profile = profile;
        Client = client;
        Terms = terms;
        Bills = bills;
    }
    public Invoice()
    {
        Profile = new();
        Client = new();
        Terms = PaymentTerms.NET30;
        Bills = [];
    }

    public string Number { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
    public PaymentTerms Terms { get; set; } = PaymentTerms.NET30;

    public string Purpose { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty; 

    [Ignore]
    public Profile Profile { get; set; } = new();
    public string ProfileJSON
    {
        get => JsonConvert.SerializeObject(Profile);
        set
        {
            if (JsonConvert.DeserializeObject<Profile>(value) is Profile good)
                Profile = good;
        }
    }

    [Ignore]
    public Client Client { get; set; } = new();
    public string ClientJSON
    {
        get => JsonConvert.SerializeObject(Client);
        set
        {
            if (JsonConvert.DeserializeObject<Client>(value) is Client good)
                Client = good;
        }
    }

    [Ignore]
    public List<Item.Bill> Bills { get; set; } = [];
    public string BillsJSON
    {
        get => JsonConvert.SerializeObject(Bills);
        set
        {
            if (JsonConvert.DeserializeObject<List<Item.Bill>>(value) is List<Item.Bill> good)
                Bills = good;
        }
    }

    public IListDisplayable.Cell[] Column => [
        new(){ DisplayText = "#", Sortable = true, InitialDirection = MudBlazor.SortDirection.Ascending },
        new(){ DisplayText = "Client", Sortable = true },
        new(){ DisplayText = "Date", Sortable = true },
        new(){ DisplayText = "Total" }];
    public IListDisplayable.Cell[] Row => [
        new(){ DisplayText = Number },
        new(){ DisplayText = Client.Name },
        new(){ DisplayText = Date.ToString("dd/MM/yyyy") },
        new(){ DisplayText = Total().ToString("C") }];

    public decimal SubTotal()
    {
        decimal running = 0M;
        Bills.ForEach(item => running += item.SubTotal);
        return running;
    }
    public decimal GST()
    {
        if (Profile.Curent?.HasGST is not true) return 0M;
        else return SubTotal() / 10;
    }
    public decimal Total() => SubTotal() + GST();

    public enum PaymentTerms
    {
        NET30
    }
}
