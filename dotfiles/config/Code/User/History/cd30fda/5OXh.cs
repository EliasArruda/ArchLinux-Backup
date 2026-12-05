using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Typography;

public partial class Typography
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? Class { get; set; }

    [Parameter]
    public TypographyVariant Variant { get; set; } = TypographyVariant.Body;

    [Parameter]
    public SpaceHeight Space { get; set; } = SpaceHeight.Medium;

    [Parameter]
    public TypographyFont Font { get; set; } = TypographyFont.Sans;

    [Parameter]
    public TypographyPosition Position { get; set; } = TypographyPosition.Start;

    [Parameter]
    public TypographyWeight Weight { get; set; } = TypographyWeight.Normal;

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string Css => CnHelper.Cn(
        Variant switch
        {
            TypographyVariant.Display =>
                "text-5xl tracking-tight md:text-6xl lg:text-7xl",

            TypographyVariant.Title =>
                "text-2xl tracking-tight lg:text-2xl",

            TypographyVariant.Subtitle =>
                "text-2xl tracking-tight",

            TypographyVariant.Heading =>
                "text-xl tracking-tight",

            TypographyVariant.Lead =>
                "text-xl text-muted-foreground",

            TypographyVariant.Body =>
                "text-base",

            TypographyVariant.Small =>
                "text-sm",

            TypographyVariant.Caption =>
                "text-xs uppercase tracking-wider text-muted-foreground",

            TypographyVariant.Muted =>
                "text-sm text-muted-foreground",

            _ => null
        },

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
            TypographyFont.Mono => "font-mono",
            _ => null
        },

        Weight switch
        {
            TypographyWeight.Light => "font-light",
            TypographyWeight.Normal => "font-normal",
            TypographyWeight.Medium => "font-medium",
            TypographyWeight.SemiBold => "font-semibold",
            TypographyWeight.Bold => "font-bold",
            _ => null
        },

        Position switch
        {
            TypographyPosition.Start => "text-left",
            TypographyPosition.Center => "text-center",
            TypographyPosition.End => "text-right",
            _ => null
        },

        Class
    );

    public enum TypographyVariant
    {
        Display,
        Title,
        Subtitle,
        Heading,
        Lead,
        Body,
        Small,
        Caption,
        Muted
    }

    public enum SpaceHeight
    {
        Small,
        Medium,
        Large
    }

    public enum TypographyWeight
    {
        Light,
        Normal,
        Medium,
        SemiBold,
        Bold
    }

    public enum TypographyFont
    {
        Sans,
        Serif,
        Mono
    }

    public enum TypographyPosition
    {
        Start,
        Center,
        End
    }
}
