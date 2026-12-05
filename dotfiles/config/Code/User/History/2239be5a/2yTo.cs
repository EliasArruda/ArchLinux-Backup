using Microsoft.AspNetCore.Components;

namespace VeyraScreen.Components.UI.Card;

public partial class Card
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
