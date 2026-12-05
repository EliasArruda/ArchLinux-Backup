using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Stack;

public partial class Stack
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter]
    public string? Class { get; set; }

    [Parameter]
    public StackSpacing Spacing { get; set; } = StackSpacing.Low;

    [Parameter]
    public FlexDirection Direction { get; set; } = FlexDirection.Column;

    [Parameter]
    public StackDirection Position { get; set; } = StackDirection.Start;


    private string? Css => CnHelper.Cn(
        "w-full h-full flex",
        Class,

        Direction switch
        {
            FlexDirection.Column => "flex-col",
            FlexDirection.Row => "flex-row",
            _ => null
        },

        Position switch
        {
            StackDirection.Start => "justify-start items-start",
            StackDirection.Center => "justify-center items-center",
            StackDirection.End => "justify-end items-end",
            _ => null
        },

        Spacing switch
        {
            StackSpacing.Low => "gap-8",
            StackSpacing.Medium => "gap-12",
            StackSpacing.High => "gap-16",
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
        End
    }

    public enum StackSpacing
    {
        Low,
        Medium,
        High
    }
}
