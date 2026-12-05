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

    [Parameter]
    public int Gap { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string Css => CnHelper.Cn(
        "flex",
        Position switch
        {
            ContainerPosition.Start => "",
            ContainerPosition.Center => "",
            ContainerPosition.CenterPage => "",
            ContainerPosition.End => "",
            _ => null,
        },
        "gap-" + Gap
    );


    public enum ContainerPosition
    {
        Start,
        Center,
        CenterPage,
        End
    }

}
