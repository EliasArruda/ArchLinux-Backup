using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Typography;

public partial class Typography
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter]
    public SpaceHeight Space { get; set; } = SpaceHeight.Small;

    [Parameter]
    public TypographyFont Font { get; set; } = TypographyFont.Sans;

    [Parameter]
    public TypographyWeight Weight { get; set; } = TypographyWeight.Minimum;

    private string Css => CnHelper.Cn(
        Space switch
        {
            SpaceHeight.Small => "lea",
            SpaceHeight.Medium => "",
            SpaceHeight.Large => "",
            _ => null,
        },

        Font switch
        {
            TypographyFont.Sans => "",
            TypographyFont.Serif => "",
            _ => null
        },

        Weight switch
        {
            TypographyWeight.Minimum => "",
            TypographyWeight.Normal => "",
            TypographyWeight.Bold => "",
            _ => null
        }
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
        Bold
    }

    public enum TypographyFont
    {
        Sans,
        Serif
    }

}
