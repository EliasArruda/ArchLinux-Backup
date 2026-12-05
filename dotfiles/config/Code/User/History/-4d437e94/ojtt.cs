using Microsoft.AspNetCore.Components;
using Subscrify.Application.DTOs.Auth;
using Subscrify.Web.Components.UI.Primitives.Enums;
using Subscrify.Web.Components.UI.Primitives.Template.FormTemplate.Interfaces;

namespace Subscrify.Web.Components.UI.Primitives.Template.FormTemplate;

public partial class FormTemplate<T> : ComponentBase where T : class, IAuthForm, new()
{
    [SupplyParameterFromForm]
    public T FormModel { get; set; } = new();

    [Parameter]
    public EventCallback<T> OnGetValueInput { get; set; }

    [Parameter]
    public EventCallback OnValidSubmit { get; set; }

    [Parameter]
    public EventCallback OnInvalidSubmit { get; set; }

    [Parameter]
    public FormType CurrentForm { get; set; } = FormType.Register;

    public string FormName
        => CurrentForm == FormType.Register ? "form_register" : "form_login";

    protected override async Task OnInitializedAsync()
    {
        await OnValidSubmit.InvokeAsync(FormModel);
        Console.WriteLine(FormModel.Email);
    }
}