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
