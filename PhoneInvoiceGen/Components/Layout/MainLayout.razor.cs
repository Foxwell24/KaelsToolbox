using Microsoft.AspNetCore.Components.Routing;

namespace PhoneInvoiceGen.Components.Layout;

public partial class MainLayout
{
    public string PageTitle
    {
        get
        {
            return pageTitle;
        }

        set
        {
            pageTitle = value;
            InvokeAsync(StateHasChanged);
        }
    }
    private string pageTitle = "Create Invoice";
    bool _drawerOpen = true;

    void DrawerToggle()
    {
        _drawerOpen = !_drawerOpen;
    }
}