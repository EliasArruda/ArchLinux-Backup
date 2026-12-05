using Blazicons;
using Microsoft.AspNetCore.Components;

namespace Flowly.Shared.Components.Alert;

public partial class Alert
{
    [Parameter]
    public string? Text
    {
        get; set;
    }

    [Parameter]
    public SvgIcon? Icon
    {
        get; set;
    }

    public enum TypeAlert
    {
        Success,
        Error,
        Warning
    }
}
