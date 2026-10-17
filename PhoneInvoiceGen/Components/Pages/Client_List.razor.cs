using Microsoft.AspNetCore.Components;
using MudBlazor;
using PhoneInvoiceGen.Backend;
using PhoneInvoiceGen.Components.Layout;

namespace PhoneInvoiceGen.Components.Pages;

public partial class Client_List
{
    [CascadingParameter]
    public MainLayout Layout { get; set; }
    protected override void OnInitialized()
    {
        Layout.PageTitle = "Client List";
    }
    private void ClientClicked(Client client)
    {
        NavManager.NavigateTo($"/client/{client.ID}");
    }
}