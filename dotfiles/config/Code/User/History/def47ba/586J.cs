using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Card;

public partial class Card
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? Class { get; set; }

    [Parameter]
    public FlexDirection? Direction { get; set; } = FlexDirection.Row;

    [Parameter]
    public CardPadding? Padding { get; set; } = null;

    [Parameter]
    public CardSpacing? Spacing { get; set; } = CardSpacing.Low;

    [Parameter]
    public CardAlign? Align { get; set; } = CardAlign.Start;

    [Parameter]
    public CardRounded? Rounded { get; set; } = CardRounded.Minimum;

    private string Css => CnHelper.Cn(
        "flex border",

        Direction switch
        {
            FlexDirection.Col => "flex-col",
            FlexDirection.Row => "flex-row",
            _ => null
        },

        Padding switch
        {
            CardPadding.Small => "p-4",
            CardPadding.Medium => "p-6",
            CardPadding.Large => "p-8",
            _ => null
        },

        Spacing switch
        {
            CardSpacing.Low => "gap-2",
            CardSpacing.Medium => "gap-4",
            CardSpacing.High => "gap-6",
            _ => null
        },

        Align switch
        {
            CardAlign.Start => "justify-start items-start",
            CardAlign.Center => "justify-center items-center",
            CardAlign.End => "justify-end items-end",
            _ => null
        },

        Rounded switch
        {
            CardRounded.Minimum => "rounded-2xl",
            CardRounded.Medium => "rounded-3xl",
            CardRounded.High => "rounded-4xl",
            CardRounded.Full => "rounded-full",
            _ => null
        },

        Class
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

    public enum CardRounded
    {
        Minimum,
        Medium,
        High,
        Full
    }
}
