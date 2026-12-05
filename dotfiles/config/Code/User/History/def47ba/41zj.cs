using Microsoft.AspNetCore.Components;

namespace AuryNotes.Web.Components.Shared.Card;

public partial class Card
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
