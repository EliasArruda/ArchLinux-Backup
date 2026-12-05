using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Typography;

public partial class Typography
{
    private string Css => CnHelper.Cn();


    public enum Spaceheight { }
    public enum TypographyWeight { }
    public enum TypographyFont
    {
        Sans,
        Serif
    }

}
