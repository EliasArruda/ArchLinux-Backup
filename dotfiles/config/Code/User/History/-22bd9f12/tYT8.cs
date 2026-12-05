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
        ContainerAlign.Start => "",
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
