using Microsoft.AspNetCore.Components;
using MudBlazor;
using PhoneInvoiceGen.Backend;
using PhoneInvoiceGen.Backend.Saving;
using PhoneInvoiceGen.Components.Layout;
using System.Net.ServerSentEvents;

namespace PhoneInvoiceGen.Components.Pages;

public partial class Item_Create
{
    [CascadingParameter]
    public MainLayout Layout { get; set; }

    [Parameter]
    public int Id { get; set; }
    private Item? saved;

    protected override void OnInitialized()
    {
        Layout.PageTitle = "Item Editor";

        if (Id == -1) return;
        Item? item_check = null;

        try
        {
            item_check = LocalStorage.Instance.database.Get<Item>(Id);
        }
        catch (Exception)
        {
            return;
        }

        if (item_check is not Item item) return;

        _Name = item.Name;
        _Rate = item.Rate;
        ButtonText = "Save";
        saved = item;
    }

    MudForm _form;
    bool _success;
    string ButtonText = "Create";

    string _Name = string.Empty;
    decimal? _Rate = null;

    async void ClickCreate()
    {
        if (_Rate is not decimal _rate) return;

        if (saved is not Item item) Item.Add(_Name, _rate); // we are making a new item, and so can just add new and get out
        else
        {
            saved.Name = _Name;
            saved.Rate = _rate;
            item.Update(); // we are updating
        }

        navigationManager.NavigateTo("/items");

    }

    void ClickDelete()
    {
        if (saved is null) return;        
        saved.Delete();
        navigationManager.NavigateTo("/items");
    }
}
