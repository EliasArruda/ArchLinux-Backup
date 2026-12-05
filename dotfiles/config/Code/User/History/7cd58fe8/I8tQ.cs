using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Stack;

public partial class Stack
{
    [Parameter]
    public int Gap { get; set; }

    [Parameter]

    private string? Css => CnHelper.Cn(
        "w-full h-full flex"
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
