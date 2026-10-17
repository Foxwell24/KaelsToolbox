using Microsoft.AspNetCore.Components;
using MudBlazor;
using PhoneInvoiceGen.Backend;
using PhoneInvoiceGen.Components.Layout;

namespace PhoneInvoiceGen.Components.Pages;

public partial class Item_List
{
    [CascadingParameter]
    public MainLayout Layout { get; set; }
    protected override void OnInitialized()
    {
        Layout.PageTitle = "Item List";
    }

    private void ItemClicked(Item item)
    {
        string uri = $"/item/{item.ID}";
        NavManager.NavigateTo(uri);
    }
}