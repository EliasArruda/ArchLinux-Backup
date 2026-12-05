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

}
