using AuryNotes.Web.Features.Auth.DTOs;
using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Features.Auth.Components.Form;

public partial class FormComponent
{
    [Parameter]
    public object? Model { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public EventCallback SubmitEvent { get; set; }

    [Parameter]
    public string? ForName { get; set; }

}
