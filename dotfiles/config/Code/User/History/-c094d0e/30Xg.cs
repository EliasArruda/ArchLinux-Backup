using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Img;

public partial class Img
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    public enum ImgSize
    {
        Small,
        Medium,
        Large
    }
}
