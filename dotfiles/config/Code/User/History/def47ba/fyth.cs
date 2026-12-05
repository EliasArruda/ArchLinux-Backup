using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Card;

public partial class Card
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    private string Css => CnHelper.Cn(
        "flex"
    );

    public enum FlexDirection
    {
        Col,
        Row
    }

    public enum CardPadding
    {
        Small,
        Medium,
        Large
    }
}
