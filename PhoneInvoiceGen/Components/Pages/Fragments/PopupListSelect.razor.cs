using Microsoft.AspNetCore.Components;
using MudBlazor;
using PhoneInvoiceGen.Backend.Components;

namespace PhoneInvoiceGen.Components.Pages.Fragments;

public partial class PopupListSelect<T> where T : IListDisplayable
{
    [Parameter, EditorRequired] public string Header { get; set; } = "HEADER";
    [Parameter, EditorRequired] public List<T> List { get; set; } = [];
    [Parameter] public EventCallback<T> SaveClickedEvent { get; set; }
    [Parameter] public EventCallback CloseClickedEvent { get; set; }
    [Parameter] public bool Open { get; set; } = false;

    [Parameter] public EventCallback<bool> OpenChanged { get; set; }

    private async Task ClosePopover()
    {
        Open = false;
        await OpenChanged.InvokeAsync(Open);
    }

    private T? Selected;
    private int SelectedRowNumber = -1;
    private string SearchString = string.Empty;


    private void SaveClicked()
    {
        if (Selected is not T _selected) return;

        SaveClickedEvent.InvokeAsync(_selected);
        ClosePopover();
    }

    private void CancelClicked()
    {
        CloseClickedEvent.InvokeAsync();
        ClosePopover();
    }

    private string RowClicked(T? Item, int Index)
    {
        if (Selected is not null && Selected.Equals(Item))
        {
            return "popup_selected";
        }
        return string.Empty;
    }

    private bool FilterFunc(T? element) => PopupListSelect<T>._FilterFunc(element, SearchString);
    private static bool _FilterFunc(T? element, string searchString)
    {
        if (element is null) return true;
        if (string.IsNullOrWhiteSpace(searchString))
            return true;

        foreach (var Item in element.Row)
        {
            if (Item.DisplayText.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}