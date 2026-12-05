using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Features.Auth.Components.Form.Shared;

public partial class Input
{
    [Parameter]
    public string? BindValue { get; set; }
}
