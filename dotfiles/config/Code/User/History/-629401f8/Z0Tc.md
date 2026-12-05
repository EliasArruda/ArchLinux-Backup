## Prerenderização

Na `Prerenderização`, o servidor consegue **gerar o HTML antes de o `Blazor` ficar interativo**

```txt
Prerenderização
      ↓
busca Produto 20
      ↓
Produto = resultado
      ↓
começa modo interativo
      ↓
estado anterior não é reaproveitado
      ↓
busca Produto 20 novamente ❌
```

---

## [StreamRendering]

Uma forma de não precisar esperar tudo ficar pronto para começar a renderizar a pagina. Utilizando esse atributo podemos seguir o progresso de carregamento da pagina

```txt
Usuário abre /produtos
        ↓
Produtos ainda é null
        ↓
mostra imediatamente:
"Carregando..."
        ↓
BuscarProdutos() demora 2 segundos
        ↓
dados ficam prontos
        ↓
atualiza a página:
Mouse
Teclado
Monitor
```

## [PersistentState]

Preserva o **estado** na transição da **prerenderização** para o **componente interativo**. Para sendo assim após o site se torna **interativo** os dados não precisem ser recalculados novamente

```txt
Prerenderização
      ↓
busca Produto 20 UMA VEZ
      ↓
[PersistentState] preserva o resultado
      ↓
começa modo interativo
      ↓
Produto já existe ✅
```

- **Exemplo**:

```razor
@page "/stream"
@attribute [StreamRendering]

@if (Produtos is null)
{
    <p>Carregando...</p>
}
else
{
    @foreach (var product in Produtos)
    {
        <span>@product</span>
    }
}

@code
{
    [PersistentState]
    public List<string>? Produtos { get; set; }


    protected override async Task OnInitializedAsync()
    {
        Produtos ??= await BuscarProduto();
    }

    private async Task<List<string>> BuscarProduto()
    {
        await Task.Delay(2000);

        return ["Mouse", "Teclado", "Monitor"];
    }
}
```

---

- **Resumo**

```txt
[StreamRendering]
→ MOSTRAR enquanto carrega

[PersistentState]
→ PRESERVAR o que carregou

??=
→ NÃO BUSCAR se já existe
```
