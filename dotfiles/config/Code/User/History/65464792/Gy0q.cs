using Microsoft.AspNetCore.Components;

namespace Flowly.Shared.Components.Text;

public partial class Text
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
