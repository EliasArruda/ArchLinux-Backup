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

- **Atualização enquanto digita**: Por padrão o `@bind` normalmente em `onchange` quando se perde o `focus` do `input`. Mudando para `oniput` isso se torna recorrente suas atualização enquanto digita

```razor
<input
    @bind="description"
    @bind:event="oninput" />
```

---

## EditForm

Controla o **formulario** e seu estado
