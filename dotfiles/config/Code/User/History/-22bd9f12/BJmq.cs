using Microsoft.AspNetCore.Components;

namespace Flowly.Shared.Components.Container;

public partial class Container
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    public enum AlignItems
    {
        Start,
        Center,
        End
    }

    private string BaseCss => "flex";
}
