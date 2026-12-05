using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Container;

public partial class Container
{

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? Class { get; set; }

    [Parameter]
    public Position ContainerPosition { get; set; } = Position.Start;

    [Parameter]
    public Direction FlexDirection { get; set; } = Direction.Row;

    [Parameter]
    public int Gap { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string Css => CnHelper.Cn(
        "w-full h-full flex",
        "gap-" + Gap,
        Class,

        ContainerPosition switch
        {
            Position.Start => "justify-start items-start",
            Position.Center => "justify-center items-center",
            Position.CenterPage => "h-screen justify-center items-center",
            Position.End => "justify-end items-end",
            _ => null,
        }
    );


    public enum Position
    {
        Start,
        Center,
        CenterPage,
        End
    }

    public enum Direction
    {
        Col,
        Row
    }

}
