using Microsoft.AspNetCore.Components;

namespace Flowly.Shared.Components.Container;

public partial class Container
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]

    private enum ContainerAlign
    {
        Start,
        Center,
        CenterPage,
        End
    }

    private string BaseCss => "flex";
}
