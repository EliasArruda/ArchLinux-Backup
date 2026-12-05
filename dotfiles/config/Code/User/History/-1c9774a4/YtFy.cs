using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace Flowly.Shared.Components.Input;

public partial class Input : InputBase<string?>
{
    [Parameter]
    public string? Label { get; set; }

    // restante...

    private void HandleChange(ChangeEventArgs args)
    {
        CurrentValueAsString = args.Value?.ToString();
    }

    protected override bool TryParseValueFromString(
        string? value,
        out string? result,
        out string validationErrorMessage)
    {
        result = value;
        validationErrorMessage = string.Empty;

        return true;
    }
}
