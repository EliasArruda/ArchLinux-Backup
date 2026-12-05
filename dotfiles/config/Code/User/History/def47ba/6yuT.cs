using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Card;

public partial class Card
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public FlexDirection Direction { get; set; } = FlexDirection.Row;

    [Parameter]
    public CardPadding Padding { get; set; } = CardPadding.Small;

    [Parameter]
    public CardSpacing Spacing { get; set; } = CardSpacing.Low;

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

    public enum CardSpacing
    {
        Low,
        Medium,
        High
    }

    public enum CardAlign
    {
        Start,
        Center,
        End
    }
}
