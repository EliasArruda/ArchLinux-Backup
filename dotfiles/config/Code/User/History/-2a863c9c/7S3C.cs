using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Input;

public partial class Input
{
    private readonly string _generatedId = $"input-{Guid.NewGuid():N}";
    private bool IsPasswordVisible;

    [Parameter] public string? BindValue { get; set; }
    [Parameter] public EventCallback<string?> BindValueChanged { get; set; }
    [Parameter] public Expression<Func<string?>>? BindValueExpression { get; set; }
    [Parameter] public string? Id { get; set; }
    [Parameter] public string? Label { get; set; }
    [Parameter] public string Type { get; set; } = "text";
    [Parameter] public bool ShowPasswordToggle { get; set; } = true;

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string FieldId => Id ?? _generatedId;
    private bool HasPasswordToggle => ShowPasswordToggle && Type.Equals("password", StringComparison.OrdinalIgnoreCase);
    private string CurrentType => HasPasswordToggle && IsPasswordVisible ? "text" : Type;
    private string PasswordToggleLabel => IsPasswordVisible ? "Ocultar senha" : "Mostrar senha";

    private void TogglePasswordVisibility() => IsPasswordVisible = !IsPasswordVisible;
}
