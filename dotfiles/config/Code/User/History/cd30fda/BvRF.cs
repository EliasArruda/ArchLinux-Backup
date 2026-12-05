using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Typography;

public partial class Typography
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? Class { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter]
    public SpaceHeight Space { get; set; } = SpaceHeight.Small;

    [Parameter]
    public TypographyFont Font { get; set; } = TypographyFont.Sans;

    [Parameter]
    public TypographyPosition Position { get; set; } = TypographyPosition.Start;

    [Parameter]
    public TypographyWeight Weight { get; set; } = TypographyWeight.Minimum;

    private string Css => CnHelper.Cn(
        "flex",

        Space switch
        {
            SpaceHeight.Small => "leading-tight",
            SpaceHeight.Medium => "leading-normal",
            SpaceHeight.Large => "leading-loose",
            _ => null
        },

        Font switch
        {
            TypographyFont.Sans => "font-sans",
            TypographyFont.Serif => "font-serif",
            _ => null
        },

        Weight switch
        {
            TypographyWeight.Minimum => "font-light",
            TypographyWeight.Normal => "font-normal",
            TypographyWeight.SemiBold => "font-semibold",
            TypographyWeight.Bold => "font-bold",
            _ => null
        },

        Position switch
        {
            TypographyPosition.Start => "justify-start items-start text-start",
            TypographyPosition.Center => "justify-center items-center text-center",
            TypographyPosition.End => "justify-end items-end text-end",
            _ => null,
        },

        Class
    );

    public enum SpaceHeight
    {
        Small,
        Medium,
        Large
    }

    public enum TypographyWeight
    {
        Minimum,
        Normal,
        SemiBold,
        Bold
    }

    public enum TypographyFont
    {
        Sans,
        Serif
    }

    public enum TypographyPosition
    {
        Start,
        Center,
        End
    }
}
