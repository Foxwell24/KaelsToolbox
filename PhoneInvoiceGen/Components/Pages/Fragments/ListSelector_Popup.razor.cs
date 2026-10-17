using Microsoft.AspNetCore.Components;
using PhoneInvoiceGen.Backend.Components;

namespace PhoneInvoiceGen.Components.Pages.Fragments;

public partial class ListSelector_Popup<T> where T : IListDisplayable
{
    [Parameter, EditorRequired] public string Header { get; set; } = "HEADER";
    [Parameter, EditorRequired] public List<T> List { get; set; } = [];
    [Parameter] public EventCallback<T> Clicked { get; set; }

    /// <summary>
    /// -- Use @bind-Open --
    /// </summary>
    [Parameter] public bool Open { get; set; } = false;
    /// <summary>
    /// -- Use @bind-Open --
    /// </summary>
    [Parameter] public EventCallback<bool> OpenChanged { get; set; }

    private void Click(T Item)
    {
        Open = false;
        Clicked.InvokeAsync(Item);
        OpenChanged.InvokeAsync(Open);
    }

    private void CancelClicked()
    {
        Open = false;
        OpenChanged.InvokeAsync(Open);
    }
}