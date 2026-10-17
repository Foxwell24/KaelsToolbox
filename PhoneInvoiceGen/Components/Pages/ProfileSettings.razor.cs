using Microsoft.AspNetCore.Components;
using MudBlazor;
using PhoneInvoiceGen.Backend;
using PhoneInvoiceGen.Components.Layout;

namespace PhoneInvoiceGen.Components.Pages;

public partial class ProfileSettings
{
    [CascadingParameter]
    public MainLayout Layout { get; set; }
    protected override void OnInitialized()
    {
        Layout.PageTitle = "Profile Settings";
    }

    Profile profile = Profile.Curent.Clone();
    MudForm form;
    bool success = false;
    bool _readonly = true;

    void SaveClicked()
    {
        _readonly = true;
        Profile.SetCurent(profile);
    }

    void CancelClicked()
    {
        _readonly = true;
        profile = Profile.Curent.Clone();
        InvokeAsync(StateHasChanged);
    }

    void EditClicked()
    {
        _readonly = false;
    }
}