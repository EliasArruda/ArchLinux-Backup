using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flowly.Shared.Components.Text;

public class Text : ComponentBase
{

    [Parameter]
    public string As { get; set; } = "span";

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public TextFont Font { get; set; }

    private string FontClass => Font switch
    {
        TextFont.Sans => "font-sans",
        TextFont.Serif => "font-serif",
        TextFont.Mono => "font-mono",
        _ => string.Empty
    };

    public enum TextFont
    {
        Sans,
        Serif,
        Mono
    }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, As);
        builder.AddAttribute(1, "class", Css);
        builder.AddContent(2, ChildContent);
        builder.CloseComponent();
    }


    private string Css => $"{FontClass}";
}
