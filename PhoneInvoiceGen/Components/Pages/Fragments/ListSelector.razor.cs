using Microsoft.AspNetCore.Components;
using PhoneInvoiceGen.Backend.Components;

namespace PhoneInvoiceGen.Components.Pages.Fragments;


public partial class ListSelector<T> where T : IListDisplayable
{
    [Parameter, EditorRequired] public string Header { get; set; } = "HEADER";
    [Parameter, EditorRequired] public List<T> List { get; set; } = [];
    [Parameter] public EventCallback<T> Clicked { get; set; }

    private string SearchString = string.Empty;

    private bool FilterFunc(T? element) => _FilterFunc(element, SearchString);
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