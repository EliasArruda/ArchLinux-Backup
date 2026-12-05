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
        "flex flex-row items-center",

        Spacing switch
        {
            ImgSpacing.Small => "gap-2 text-2xl",
            ImgSpacing.Medium => "gap-4 text-2xl",
            ImgSpacing.Large => "gap-6 text-3xl",
            _ => null
        }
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
