using Blazicons;
using Microsoft.AspNetCore.Components;

namespace Flowly.Shared.Components.Button;

public partial class Button
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? Href { get; set; }

    [Parameter]
    public SvgIcon? Icon { get; set; }

    [Parameter]
    public ButtonIconPosition IconPosition { get; set; } = default;

    [Parameter]
    public ButtonSize Size { get; set; } = default;

    [Parameter]
    public ButtonTextWeight TextWeight { get; set; } = default;

    [Parameter]
    public ButtonFontSize FontSize { get; set; } = default;

    [Parameter]
    public ButtonPositionBorder PositionBorder { get; set; } = default;

    [Parameter]
    public ButtonVariant Variant { get; set; } = default;

    private string VariantClass => Variant switch
    {
        ButtonVariant.Primary => "bg-primary hover:bg-primary-hover text-accent-foreground",
        ButtonVariant.Secondary => "bg-secondary hover:bg-secondary-hover text-muted-foreground",
        ButtonVariant.Outline => "border border-border text-foreground/70",
        ButtonVariant.Ghost => "text-muted-foreground hover:bg-surface-hover hover:text-primary/55",
        _ => string.Empty
    };

    private string PositionBorderClass => PositionBorder switch
    {
        ButtonPositionBorder.Top => "border-t border-border",
        ButtonPositionBorder.Left => "border-l border-border",
        ButtonPositionBorder.Right => "border-r border-border",
        ButtonPositionBorder.Bottom => "border-b border-border",
        ButtonPositionBorder.FullBorder => "border border-border",
        _ => string.Empty
    };

    private string TextWeightClass => TextWeight switch
    {
        ButtonTextWeight.Light => "font-light",
        ButtonTextWeight.Medium => "font-medium",
        ButtonTextWeight.Bold => "font-bold",
        _ => string.Empty
    };

    private string ButtonSizeClass => Size switch
    {
        ButtonSize.Small => "h-8 px-3 text-xs",
        ButtonSize.Medium => "h-10 px-4 text-sm",
        ButtonSize.Large => "h-12 px-6 text-base",
        _ => string.Empty
    };

    private string ButtonFontSizeClass => FontSize switch
    {
        ButtonFontSize.Small => "text-sm",
        ButtonFontSize.Medium => "text-md",
        ButtonFontSize.Large => "text-lg",
        _ => string.Empty
    };


    public enum ButtonVariant
    {
        Primary,
        Secondary,
        Outline,
        Ghost
    }

    public enum ButtonPositionBorder
    {
        Top,
        Left,
        Right,
        Bottom,
        FullBorder
    }

    public enum ButtonTextWeight
    {
        Light,
        Medium,
        Bold
    }

    public enum ButtonFontSize
    {
        Small,
        Medium,
        Large
    }

    public enum ButtonSize
    {
        Small,
        Medium,
        Large
    }

    public enum ButtonIconPosition
    {
        Left,
        Right
    }

    private const string BaseCss = "flex items-center px-3 py-2 rounded-sm font-serif";
    private string Css => $"{BaseCss} {VariantClass} {ButtonSizeClass} {PositionBorderClass} {TextWeightClass} {ButtonFontSizeClass}";
}
