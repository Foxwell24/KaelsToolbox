using Microsoft.AspNetCore.Components;
using PhoneInvoiceGen.Backend;
using PhoneInvoiceGen.Components.Layout;

namespace PhoneInvoiceGen.Components.Pages;

public partial class Invoices
{
    [CascadingParameter]
    public MainLayout Layout { get; set; }
    protected override void OnInitialized()
    {
        Layout.PageTitle = "Invoice List";
    }
    private void InvoiceClicked(Invoice invoice)
    {

    }
}