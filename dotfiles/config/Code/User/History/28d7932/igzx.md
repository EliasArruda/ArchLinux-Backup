## OnInitializedAsync

Executa quando a instancia do componente é inicializado

- **Motivos para uso**:

```txt
Carregar configurações
Carregar dados iniciais
Preparar o estado da página
```

- **Exemplo**:

```razor
@page "/initial"
@rendermode InteractiveServer

@if (IsLoading)
{
    <p>Carregando...</p>
}
else
{
    <p>@Message</p>
}

@code
{
    private bool IsLoading = true;
    private string Message { get; set; } = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        // simulando uma consulta
        await Task.Delay(1000);

        Message = "Carregado com sucesso a consulta";
        IsLoading = false;
    }
}
```

---

## OnParametersSetAsync & [Parameter]

Permite reagir aos parâmetros recebidos pelo _componente_, inclusive valores vindos da _URL_, como `/product/20`. Permitindo em `Blazor` o **Route Parameter**

```txt
[Parameter]
  -> recebe o valor

OnParametersSetAsync()
  -> executa quando esse valor é *recebido/atualizado*

URL EXEMPLO:
http://localhost:5198/produtos/20
```

- **Exemplo Codigo**:

```razor
@page "/produtos/{Id:int}"

<span>ProductID: @Message</span>

@code
{
    [Parameter]
    public int Id { get; set; }

    private string Message { get; set; } = string.Empty;

    protected override async Task OnParametersSetAsync()
    {
        Message = Id.ToString();
    }
}
```

---

## OnAfterRenderAsync

Executa depois que o componente foi renderizado interativamente e o elemento ja existe no `DOM`

- **Quando usar?**: Use quando voce precisa fazer algo que depende da tela já ter sido renderizada

```txt
Preciso que o HTML exista primeiro?
          ↓
        SIM
          ↓
OnAfterRenderAsync
```

- **Exemplo**: Use sempre `firstRender` para impedir repetições desnecessárias

```razor
@page "/onafter"
@rendermode InteractiveServer

<input @ref="focus" placeholder="Pesquisar....">

@code
{
    private ElementReference focus { get; set; }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // firstRender e true somente na primeira
        // renderizacao desta instancia
        if (firstRender)
        {
            await focus.FocusAsync();
        }
    }
}
```

---

## ShouldRender()

Permite impedir renderizações desnecessárias. Sendo assim a variável pode ter recebido uma mudança, porem a tela continua igual.

```razor
@page "/should"
@rendermode InteractiveServer

<span>@Number</span>

<br>
<button @onclick="IncrementWithoutRendering">Update Sem Renderizar</button>
<br><br>
<button @onclick="Render">Update Renderizando</button>

@code
{
    private int Number { get; set; } = default;
    private bool allowedRender = true;

    private void IncrementWithoutRendering()
    {
        Number++;
        allowedRender = false;
        Console.WriteLine(Number);
    }

    private void Render()
    {
        Number++;
        allowedRender = true;
    }

    protected override bool ShouldRender()
    {
        return allowedRender;
    }
}
```

- **Quando usar?**: Use somente quando existir um problema real de **desempenho**

---
