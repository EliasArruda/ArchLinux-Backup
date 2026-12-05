using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Img;

public partial class Img
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
