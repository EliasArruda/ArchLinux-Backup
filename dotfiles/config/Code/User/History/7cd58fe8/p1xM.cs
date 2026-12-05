using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Stack;

public partial class Stack
{
    [Parameter]
    public int Gap { get; set; }

    [Parameter]
    public FlexDirection Direction { get; set; } = FlexDirection.Column;

    [Parameter]
    public StackDirection Position { get; set; } = StackDirection.Start;

    private string? Css => CnHelper.Cn(
        "w-full h-full flex",
        "gap-" + Gap,

        Direction switch
        {
            FlexDirection.Column => "flex-col",
            FlexDirection.Row => "flex-row",
            _ => null
        },

        Position switch
        {
            StackDirection.Start => "",
            StackDirection.Center => "",
            StackDirection.CenterPage => "",
            StackDirection.End => "",
            _ => null
        }
    );

    public enum FlexDirection
    {
        Column,
        Row
    }

    public enum StackDirection
    {
        Start,
        Center,
        CenterPage,
        End
    }
}
