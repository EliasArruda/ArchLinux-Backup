using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Container;

public partial class Container
{

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? Class { get; set; }

    [Parameter]
    public ContainerPosition Position { get; set; } = ContainerPosition.Start;

    public enum ContainerPosition
    {
        Start,
        Center,
        End
    }

}
