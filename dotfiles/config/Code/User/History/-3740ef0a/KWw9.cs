using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Container;

public partial class Container
{

    [Parameter]
    public string? Class { get; set; }

    [Parameter]
    public enum Position
    {
        Start,
        Center,
        End
    }

}
