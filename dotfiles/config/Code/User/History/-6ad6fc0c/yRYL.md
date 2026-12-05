## @bind

O `@bind` conecta um campo da `interface` a uma `variável`

```razor
@page "/form"
@rendermode InteractiveServer

<input @bind="Text">
<span>Texto: @Text</span>

@code
{
    public string Text { get; set; } = string.Empty;
}
```
