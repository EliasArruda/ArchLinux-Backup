using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Features.Auth.Components.Form.Shared;

public partial class Input
{
    [Parameter]
    public string? BindValue { get; set; }

    [Parameter]
    public EventCallback<string?> BindValueChanged { get; set; }

    [Parameter]
    public Expression<Func<string>>? BindValueExpression { get; set; }

    [Parameter]
    public string? Label { get; set; }

    [Parameter]
    public string? Type { get; set; }
}
