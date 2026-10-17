using Microsoft.AspNetCore.Components;
using MudBlazor;
using PhoneInvoiceGen.Backend;
using PhoneInvoiceGen.Backend.Saving;
using PhoneInvoiceGen.Components.Layout;

namespace PhoneInvoiceGen.Components.Pages;

public partial class Home
{
    [CascadingParameter]
    public MainLayout Layout { get; set; }
    protected override void OnInitialized()
    {
        Layout.PageTitle = "Create Invoice";
    }

    private MudForm _form;
    private bool _success;

    private Client? Client { get; set; }
    private Item? Item { get; set; }
    private decimal? decimalUnit { get; set; }
    private string stringMemo { get; set; } = string.Empty;
    private string InvoiceNumber { get; set; } = string.Empty;
    private string stringPurpose { get; set; } = string.Empty;

    private List<Client> clientList = Client.List;
    private List<Item> itemList = Item.List;
    private List<Item.Bill> billList = [];


    private async void ClickSaveItem()
    {
        if (Item is null) return;
        if (decimalUnit is null) return;

        billList.Add(new()
        {
            BillNumber = billList.Count + 1,
            Item = Item,
            Units = (decimal)decimalUnit,
            Memo = stringMemo
        });

        await _form.ResetAsync();
    }

    private decimal GetInvoiceSubTotal()
    {
        decimal total = 0;
        foreach (var item in billList)
        {
            total += item.SubTotal;
        }
        return total;
    }

    private async void ClickCreateInvoice(bool print)
    {
        if (Client is null) return;
        var inv = Invoice.Add(InvoiceNumber, Client, billList, Invoice.PaymentTerms.NET30);

        if (inv is null) return;

        billList = [];
        this.Client = null;
        await _form.ResetAsync();

        if (print) CreatePDF(inv);
    }

    private async void CreatePDF(Invoice invoice)
    {
        PDFCreator.Create(invoice);
        LocalStorage.OpenPDF(invoice);
    }



    public Func<Client, string> SelectedClient_Display => (x) =>
    {
        if (x is null) return "Select Client";
        else return $"Client : {x.Name}";
    };
    public Func<Item, string> SelectedItem_Display => (x) =>
    {
        if (x is null) return "Select Item";
        else return $"Item : {x.Name}";
    };
    private bool GetItemAddDisabled => Item is null || decimalUnit is null;

    private void AddItem()
    {
        billList.Add(new()
        {
            BillNumber = billList.Count + 1,
            Item = Item!,
            Units = (decimal)decimalUnit!,
            Memo = stringMemo
        });
    }

    private void BillClicked(Item.Bill bill)
    {

    }
}