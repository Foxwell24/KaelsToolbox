using Microsoft.AspNetCore.Components;
using MudBlazor;
using System;
using System.Collections.Generic;
using System.Text;

namespace PhoneInvoiceGen.Backend.Components;

public interface IListDisplayable
{
    Cell[] Column { get; }
    Cell[] Row { get; }

    public record Cell
    {
        public string DisplayText = string.Empty;
        public string Class = string.Empty;
        public string Style = string.Empty;

        public bool Sortable = false;
        public SortDirection InitialDirection = SortDirection.None;
    }
}