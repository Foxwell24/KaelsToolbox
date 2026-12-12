using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace InvoiceVisualGen.Components.Pages;

public partial class InvoiceNew
{
    const int A4_Width = 210, A4_Height = 297, Margin = 10;

    private string Width => $"{A4_Width - 1}mm";
    private string Height => $"{A4_Height - 1}mm";


    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await JSRuntimeExtensions.InvokeVoidAsync(JS, "dragAndDrop", ".draggable");
    }
}