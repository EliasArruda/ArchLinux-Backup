using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Img;

public partial class Img
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public ImgSize Size { get; set; } = ImgSize.Small;


    public enum ImgSize
    {
        Small,
        Medium,
        Large
    }
}
