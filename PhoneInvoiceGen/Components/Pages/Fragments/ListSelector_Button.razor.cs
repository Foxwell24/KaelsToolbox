using Microsoft.AspNetCore.Components;
using MudBlazor;
using PhoneInvoiceGen.Backend.Components;

namespace PhoneInvoiceGen.Components.Pages.Fragments;

public partial class ListSelector_Button<T> where T : IListDisplayable
{
    [Parameter, EditorRequired] public string Header { get; set; } = "HEADER";
    [Parameter, EditorRequired] public List<T> List { get; set; } = [];

    /// <summary>
    /// -- Use @bind-Selected --
    /// </summary>
    [Parameter, EditorRequired] public T Selected { get; set; }
    /// <summary>
    /// -- Use @bind-Selected --
    /// </summary>
    [Parameter] public EventCallback<T> SelectedChanged { get; set; }

    [Parameter, EditorRequired] public Func<T, string> DisplayName { get; set; }
    [Parameter, EditorRequired] public string Placeholder { get; set; }

    [Parameter] public Variant Variant { get; set; } = Variant.Filled;
    [Parameter] public bool FullWidth { get; set; } = true;
    [Parameter] public MudBlazor.Color Color { get; set; } = MudBlazor.Color.Primary;

    private bool Open { get; set; }


    private void PopupClick(T item)
    {
        Selected = item;
        SelectedChanged.InvokeAsync(Selected);
        Placeholder = DisplayName.Invoke(Selected);
        Open = false;

        InvokeAsync(StateHasChanged);
    }

    private void Click()
    {
        Open = true;
    }
}