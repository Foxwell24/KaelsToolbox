using PhoneInvoiceGen.Backend.Components;
using PhoneInvoiceGen.Backend.Saving;
using SQLite;

namespace PhoneInvoiceGen.Backend;

public class Item : DBSavedItem, IListDisplayable
{
    private static List<Item> list = [];
    public static List<Item> List => [.. list];

    public static bool Add(string Name, decimal Rate)
    {
        if (list.Find(x => x.Name == Name && x.Rate == Rate) is not null) return false;

        list.Insert(0, new Item { Name = Name, Rate = Rate });
        LocalStorage.Instance.database.Insert(list[0]);
        return true;
    }

    public static void Replace(List<Item> items) => list = items;

    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// This is Excl GST
    /// </summary>
    public decimal Rate { get; set; } = 0M;

    public IListDisplayable.Cell[] Column => [
        new(){ DisplayText = "Name", Sortable = true, InitialDirection = MudBlazor.SortDirection.Ascending },
        new(){ DisplayText = "Rate" }];
    public IListDisplayable.Cell[] Row => [
        new(){ DisplayText = Name },
        new(){ DisplayText = Rate.ToString("C") }];

    public class Bill
    {
        public required int BillNumber;

        public required Item Item;
        public required decimal Units;
        public string Memo = string.Empty;

        public decimal SubTotal => Item.Rate * Units;
    }
}
