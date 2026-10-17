using PhoneInvoiceGen.Backend.Components;
using PhoneInvoiceGen.Backend.Saving;

namespace PhoneInvoiceGen.Backend;

public class Item : DBSavedItem, IListDisplayable
{
    private static List<Item> list = [];
    public static List<Item> List => [.. list];

    public static bool Add(string Name, decimal Rate)
    {
        if (list.Find(x => x.Name == Name && x.Rate == Rate) is not null) return false;

        Item item = new() { Name = Name, Rate = Rate, CreatedBy = Profile.Curent.Name };
        list.Add(item);
        LocalStorage.Instance.database.Insert(item);
        return true;
    }

    public void Delete() => LocalStorage.Delete(this, list);
    public void Update() => LocalStorage.Update(this, list);

    public static void ReplaceList(List<Item> items) => list = items;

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

    public class Bill : IListDisplayable
    {
        public required int BillNumber;

        public required Item Item;
        public required decimal Units;
        public string Memo = string.Empty;

        public decimal SubTotal => Item.Rate * Units;

        public IListDisplayable.Cell[] Column => [
            new(){ DisplayText = "Name", Sortable = true, InitialDirection = MudBlazor.SortDirection.Ascending },
            new(){ DisplayText = "Rate" },
            new(){ DisplayText = "Units" },
            new(){ DisplayText = "SubTotal" }];
        public IListDisplayable.Cell[] Row => [
            new(){ DisplayText = Item.Name },
            new(){ DisplayText = Item.Rate.ToString("C") },
            new(){ DisplayText = Units.ToString("N") },
            new(){ DisplayText = SubTotal.ToString("C") }];
    }
}
