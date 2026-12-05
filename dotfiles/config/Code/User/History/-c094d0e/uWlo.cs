using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Img;

public partial class Img
{
    [Parameter]
    public string Src { get; set; } = string.Empty;

    [Parameter]
    public string? AltError { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public ImgSize Size { get; set; } = ImgSize.Small;

    [Parameter]
    public ImgSpacing Spacing { get; set; } = ImgSpacing.Small;

    private string ContainerCss => CnHelper.Cn(
        "flex"
    );

    private string Css => CnHelper.Cn(
        "flex object-cover",

        Size switch
        {
            ImgSize.Small => "size-6",
            ImgSize.Medium => "size-8",
            ImgSize.Large => "size-12",
            _ => null
        }
    );


    public enum ImgSize
    {
        Small,
        Medium,
        Large
    }

    public enum ImgSpacing
    {
        Small,
        Medium,
        Large
    }
}
