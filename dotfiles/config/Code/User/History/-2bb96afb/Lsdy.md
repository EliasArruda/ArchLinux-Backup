## [Parameter]

Envia dados ao componente, como se fosse uma `prop`

```razor
<article class="rounded-lg border p-4">
    <h2>@Transaction.Description</h2>

    <p>R$ @Transaction.Amount.ToString("N2")</p>

    <p>
        @(Transaction.Type == TransactionType.Income
            ? "Receita"
            : "Despesa")
    </p>
</article>

@code {
    // Parameter permite que o componente pai
    // envie uma Transaction para este componente.
    // EditorRequired Informa que o parametro é obrigatorio
    [Parameter, EditorRequired]
    public required Transaction Transaction { get; set; }
}
```

---

## EventCallback

É uma forma de o componente `filho` enviar dados para o componente `pai`, sendo da seguinte forma

```txt
Filho -> Pai
```

---

- **Filho**:

```razor
<button @onclick="EnviarDados">Enviar dados</button>

@code
{
    [Parameter, EditorRequired]
    public EventCallback<string> OnClick { get; set; }

    private Task EnviarDados()
    {
        return OnClick.InvokeAsync("Ola Pai");
    }

}
```

---

- **Pai**:

```razor
@page "/pai"
@rendermode InteractiveServer

<Filho OnClick="Receber" />
<br>
<span>@Message</span>

@code
{
    private string Message { get; set; } = string.Empty;

    private void Receber(string text)
    {
        Message = text;
    }
}
```

---

## @Ref

Permite obter diretamente a referencia de um _componente_ e acessa diretamente seus membros: `public`, como métodos

- **Elemento a ser acessado**: Componente filho

```razor
<p>@numero</p>

@code
{
    private int numero = 10;

    public void Zerar()
    {
        numero = 0;

        // Uma forma de perdir ao blazor para atualizar na tela
        // O elemento que recebeu modificação
        StateHasChanged();
    }
}
```

---

- **Elemento que irá acessar**:

```razor
@page "/contador"
@rendermode InteractiveServer

<Contador @ref="contador" />

<button @onclick="Zerar">Zerar</button>

@code
{
    private Contador? contador;

    public void Zerar()
    {
        contador?.Zerar();
    }
}
```
