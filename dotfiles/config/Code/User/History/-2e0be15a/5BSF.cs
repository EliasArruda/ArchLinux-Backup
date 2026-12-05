using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Features.Auth.Components.Form;

public partial class FormComponent
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? Title { get; set; }

    [Parameter]
    public string? Subtitle { get; set; }
}
