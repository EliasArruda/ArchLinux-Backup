using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Typography;

public partial class Typography
{
    [Parameter]
    private string Css => CnHelper.Cn();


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
