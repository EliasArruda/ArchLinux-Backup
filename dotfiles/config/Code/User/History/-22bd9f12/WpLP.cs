using Microsoft.AspNetCore.Components;

namespace Flowly.Shared.Components.Container;

public partial class Container
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public ContainerAlign Align { get; set; } = default;

    private string AlignClass => Align switch
    {
        ContainerAlign.Start => "items-start justify-start text-start",
        ContainerAlign.Center => "items-center justify-center text-center",
        ContainerAlign.CenterPage => "h-screen justify-center items-center text-center",
        ContainerAlign.End => "",
        _ => string.Empty
    };

    public enum ContainerAlign
    {
        Start,
        Center,
        CenterPage,
        End
    }

    private string BaseCss => "flex w-full";
}
