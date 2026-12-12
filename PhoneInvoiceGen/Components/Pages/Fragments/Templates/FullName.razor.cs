using Microsoft.AspNetCore.Components;
using MudBlazor;
using Color = MudBlazor.Color;

namespace PhoneInvoiceGen.Components.Pages.Fragments.Templates;

public partial class FullName
{
    private bool open = false;

    [Parameter, EditorRequired] public string ButtonText { get; set; }
    [Parameter, EditorRequired] public string Header { get; set; }

    [Parameter] public Variant Variant { get; set; }
    [Parameter] public Color Color { get; set; }
    [Parameter] public string? StartIcon { get; set; } = null;
    [Parameter] public string? EndIcon { get; set; } = null;

    [Parameter]
    public RenderFragment<Client_List>? ChildContent { get; set; }

    private void TriggerClick()
    {
        open = true;
        StateHasChanged();
    }

    private void SaveClick()
    {
        open = false;
    }

    private void CloseClick()
    {
        open = false;
    }
}