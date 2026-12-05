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

    [Parameter]
    public TextWeight Weight { get; set; }

    private string WeightClass => Weight switch
    {
        _ => string.Empty
    };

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

    public enum TextWeight
    {
        Light,
        Normal,
        Medium,
        SemiBold,
        Bold,
        Black
    }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, As);
        builder.AddAttribute(1, "class", Css);
        builder.AddContent(2, ChildContent);
        builder.CloseElement();
    }


    private string Css => $"{FontClass} {WeightClass}";
}
