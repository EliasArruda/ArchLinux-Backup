using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Stack;

public partial class Stack
{
    [Parameter]
    public int Gap { get; set; }

    [Parameter]
    public string? Css => CnHelper.Cn();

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
