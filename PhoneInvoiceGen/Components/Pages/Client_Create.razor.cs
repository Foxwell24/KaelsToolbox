using Microsoft.AspNetCore.Components;
using MudBlazor;
using PhoneInvoiceGen.Backend;
using PhoneInvoiceGen.Backend.Saving;
using PhoneInvoiceGen.Components.Layout;

namespace PhoneInvoiceGen.Components.Pages;

public partial class Client_Create
{
    [CascadingParameter]
    public MainLayout Layout { get; set; }

    [Parameter]
    public int Id { get; set; }
    private Client? saved;

    protected override void OnInitialized()
    {
        Layout.PageTitle = "Client Editor";

        if (Id == -1) return;
        Client? _check = null;

        try
        {
            _check = LocalStorage.Instance.database.Get<Client>(Id);
        }
        catch (Exception)
        {
            return;
        }

        if (_check is not Client _checked) return;

        _clientName = _checked.Name;
        _clientEmail = _checked.Email;
        _clientCompany = _checked.Company;

        ButtonText = "Save";
        saved = _checked;
    }


    MudForm _form;
    bool _success;
    string ButtonText = "Create";

    string _clientName = string.Empty;
    string _clientEmail = string.Empty;
    string _clientCompany = string.Empty;

    async void ClickCreate()
    {
        
        //if (saved is null)
        //{
        //    Client.Add(personal_Info, _clientCompany);
        //}
        //else
        //{
        //    saved.Name = _clientName;
        //    saved.Company = _clientCompany;
        //    saved.Email = _clientEmail;
        //    saved.Update();
        //}

        navigationManager.NavigateTo("/clients");
    }

    void ClickDelete()
    {
        saved!.Delete();
        navigationManager.NavigateTo("/clients");
    }
}
