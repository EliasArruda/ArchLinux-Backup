# Guia prático de Blazor WebAssembly para o Velyn

> Referência de consulta para retomar Blazor e construir o front-end do Velyn.
> O projeto atual é um Blazor WebAssembly standalone em .NET 10 que consome uma API Go/Echo.
> O guia privilegia recursos nativos antes de adicionar bibliotecas. A otimização de desempenho
> aparece perto do final, depois dos fundamentos necessários para aplicá-la corretamente.

## Como usar este guia

Não tente memorizar tudo. Procure o assunto quando precisar:

```bash
rg "ciclo de vida" GUIA_BLAZOR.md
rg "EditForm" GUIA_BLAZOR.md
rg "HttpClient" GUIA_BLAZOR.md
rg "desempenho" GUIA_BLAZOR.md
```

Convenções usadas:

- .NET 10 e nullable reference types;
- Blazor WebAssembly standalone;
- API Go/Echo separada;
- JSON em `camelCase`;
- dinheiro enviado pela API em centavos inteiros;
- datas civis em `yyyy-MM-dd` e instantes em UTC;
- componentes pequenos e organizados por funcionalidade;
- `HttpClient` nativo antes de bibliotecas HTTP adicionais;
- validação no cliente para UX e validação obrigatória no servidor;
- exemplos reduzidos para destacar um conceito por vez.

Links ao final apontam para a documentação oficial do .NET 10. Versões futuras podem alterar APIs.

---

## 1. O modelo mental do Blazor WebAssembly

Blazor é um framework de componentes. Um arquivo `.razor` combina marcação HTML e C#:

```razor
<button @onclick="Incrementar">Cliques: @contador</button>

@code {
    private int contador;

    private void Incrementar()
    {
        contador++;
    }
}
```

Quando o evento modifica `contador`, Blazor renderiza novamente o componente, compara a nova árvore
de renderização com a anterior e aplica ao DOM apenas as alterações necessárias.

No WebAssembly standalone:

1. o servidor entrega `index.html` e arquivos estáticos;
2. o navegador baixa o runtime .NET e os assemblies;
3. o runtime inicia dentro do sandbox do navegador;
4. componentes Razor passam a executar no cliente;
5. dados privados continuam vindo da API por HTTP.

Consequências importantes:

- o código do cliente pode ser inspecionado pelo usuário;
- nenhum segredo pode estar no front-end;
- `[Authorize]` no cliente melhora navegação, mas não protege a API;
- acesso ao banco ocorre somente pela API;
- o primeiro carregamento é maior que o de uma SPA JavaScript pequena;
- depois do download, assemblies com fingerprint podem permanecer no cache.

### Blazor WASM, Server e Web App

| Modelo                  | Onde executa                         | Principal vantagem                         | Principal custo                   |
| ----------------------- | ------------------------------------ | ------------------------------------------ | --------------------------------- |
| WebAssembly standalone  | navegador                            | arquivos estáticos e operação independente | download e inicialização iniciais |
| Interactive Server      | servidor                             | carregamento inicial pequeno               | conexão SignalR constante         |
| Interactive WebAssembly | navegador, com host ASP.NET          | prerenderização e execução local           | arquitetura com host .NET         |
| Interactive Auto        | começa no servidor e migra para WASM | boa percepção inicial                      | maior complexidade operacional    |

O Velyn usa o primeiro modelo. Ele combina naturalmente com uma API Go e hospedagem estática.

---

## 2. Estrutura atual e estrutura recomendada

Estrutura inicial do cliente:

```text
client/
├── Layout/
│   ├── MainLayout.razor
│   └── MainLayout.razor.css
├── Pages/
│   ├── Home.razor
│   └── NotFound.razor
├── wwwroot/
│   ├── css/app.css
│   └── index.html
├── App.razor
├── Program.cs
├── _Imports.razor
└── client.csproj
```

Estrutura que pode crescer com o produto:

```text
client/
├── Components/                  # componentes realmente compartilhados
│   ├── Feedback/
│   ├── Forms/
│   └── Navigation/
├── Features/                    # organização vertical por funcionalidade
│   ├── Auth/
│   ├── Dashboard/
│   ├── Statements/
│   ├── Transactions/
│   └── Trips/
├── Layout/
├── Models/                      # contratos compartilhados entre features
├── Pages/                       # pontos de entrada das rotas
├── Services/                    # infraestrutura HTTP, sessão e navegador
├── wwwroot/
├── App.razor
├── Program.cs
└── _Imports.razor
```

Regras práticas:

- tem URL própria: `Pages`;
- pertence apenas a transações: `Features/Transactions`;
- aparece em várias features: `Components`;
- conversa com a API: serviço da feature ou `Services`;
- representa request/response: `Models` ou pasta `Contracts` da feature;
- não crie uma camada apenas para deixar a árvore simétrica.

### Arquivos fundamentais

`Program.cs` configura a aplicação e a injeção de dependências:

```csharp
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

await builder.Build().RunAsync();
```

`App.razor` contém o roteador principal. `_Imports.razor` disponibiliza `@using` e diretivas para a
árvore abaixo dele. `wwwroot/index.html` é o documento que carrega o runtime e contém o elemento
`#app` onde o componente raiz será montado.

---

## 3. Sintaxe Razor essencial

Use `@` para transicionar de HTML para C#:

```razor
<h1>@titulo</h1>

@if (carregando)
{
    <p>Carregando...</p>
}
else if (itens.Count == 0)
{
    <p>Nenhum item encontrado.</p>
}
else
{
    <ul>
        @foreach (var item in itens)
        {
            <li @key="item.Id">@item.Nome</li>
        }
    </ul>
}

@code {
    private string titulo = "Transações";
    private bool carregando = true;
    private List<Item> itens = [];
}
```

Use `@key` em listas cujos elementos possam ser inseridos, removidos ou reordenados. A chave ajuda
Blazor a preservar corretamente elementos, foco e componentes filhos.

### Atributos e classes condicionais

```razor
<button disabled="@salvando" class="btn @(ativo ? "btn-primary" : "btn-secondary")">
    @(salvando ? "Salvando..." : "Salvar")
</button>
```

Para lógica de classe recorrente, extraia uma propriedade:

```razor
<span class="@ClasseDoValor">@ValorEmReais</span>

@code {
    [Parameter] public long ValorEmCentavos { get; set; }

    private string ClasseDoValor => ValorEmCentavos < 0 ? "valor-negativo" : "valor-positivo";
    private string ValorEmReais => (ValorEmCentavos / 100m).ToString("C");
}
```

---

## 4. Componentes, parâmetros e conteúdo filho

Um componente deve ter responsabilidade clara e API pequena.

`Components/Feedback/EmptyState.razor`:

```razor
<section class="empty-state" role="status">
    <h2>@Title</h2>
    <p>@Description</p>
    @if (Action is not null)
    {
        <div class="empty-state__action">@Action</div>
    }
</section>

@code {
    [Parameter, EditorRequired] public string Title { get; set; } = string.Empty;
    [Parameter, EditorRequired] public string Description { get; set; } = string.Empty;
    [Parameter] public RenderFragment? Action { get; set; }
}
```

Uso:

```razor
<EmptyState Title="Nenhuma viagem"
            Description="Crie a primeira viagem para organizar os gastos.">
    <Action>
        <button @onclick="CriarViagem">Criar viagem</button>
    </Action>
</EmptyState>
```

### Comunicação do filho para o pai

Use `EventCallback<T>`:

```razor
<button @onclick="Remover">Remover</button>

@code {
    [Parameter, EditorRequired] public Guid Id { get; set; }
    [Parameter] public EventCallback<Guid> OnRemove { get; set; }

    private Task Remover() => OnRemove.InvokeAsync(Id);
}
```

No pai:

```razor
<TransactionRow Id="item.Id" OnRemove="RemoverAsync" />
```

Evite fazer um componente filho modificar diretamente objetos pertencentes ao pai sem um contrato
explícito. Parâmetros entram; eventos saem.

### Bind em componentes próprios

O padrão para `@bind-Value` é um parâmetro e seu callback correspondente:

```razor
<input value="@Value" @oninput="OnInput" />

@code {
    [Parameter] public string Value { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> ValueChanged { get; set; }

    private Task OnInput(ChangeEventArgs args) =>
        ValueChanged.InvokeAsync(args.Value?.ToString() ?? string.Empty);
}
```

Uso:

```razor
<SearchInput @bind-Value="filtro" />
```

### Referência ao componente

`@ref` permite chamar uma API imperativa, mas deve ser exceção:

```razor
<ConfirmDialog @ref="dialog" />

@code {
    private ConfirmDialog? dialog;

    private async Task ConfirmarAsync()
    {
        if (dialog is not null)
            await dialog.OpenAsync();
    }
}
```

Prefira parâmetros e eventos quando o fluxo puder ser declarativo.

---

## 5. Rotas, parâmetros e navegação

Uma página declara a rota com `@page`:

```razor
@page "/transactions"
@page "/transactions/{Id:guid}"

<PageTitle>Transação</PageTitle>

@code {
    [Parameter] public Guid? Id { get; set; }
}
```

Restrições como `:guid`, `:int` e `:datetime` impedem correspondências inválidas.

### Query string

```razor
@page "/transactions"

@code {
    [SupplyParameterFromQuery(Name = "search")]
    public string? Search { get; set; }

    [SupplyParameterFromQuery(Name = "page")]
    public int Page { get; set; } = 1;
}
```

Uma URL como `/transactions?search=mercado&page=2` preencherá as propriedades.

### Links e navegação por código

```razor
<NavLink href="/transactions" Match="NavLinkMatch.Prefix">
    Transações
</NavLink>
```

```razor
@inject NavigationManager Navigation

@code {
    private void Abrir(Guid id)
    {
        Navigation.NavigateTo($"/transactions/{id}");
    }
}
```

Use links reais para navegação sempre que possível. Eles preservam acessibilidade, abertura em nova
aba e comportamento esperado do navegador.

### Mudança de parâmetro na mesma instância

Ao navegar de `/transactions/1` para `/transactions/2`, o componente pode ser reutilizado. Carregue
dados dependentes de parâmetros em `OnParametersSetAsync`, não somente em `OnInitializedAsync`.

---

## 6. Layouts, título e metadados

Um layout herda `LayoutComponentBase` e renderiza `@Body`:

```razor
@inherits LayoutComponentBase

<div class="app-shell">
    <aside>
        <NavMenu />
    </aside>
    <main id="main-content">
        @Body
    </main>
</div>
```

Escolha o layout numa página:

```razor
@layout AuthLayout
```

Defina título e metadados:

```razor
<PageTitle>Dashboard — Velyn</PageTitle>

<HeadContent>
    <meta name="description" content="Resumo financeiro da viagem." />
</HeadContent>
```

O `HeadOutlet` já registrado em `Program.cs` aplica esses elementos ao documento.

---

## 7. Estado, renderização e eventos

Estado local simples deve permanecer no componente:

```razor
<button @onclick="Alternar">Filtros</button>

@if (mostrarFiltros)
{
    <TransactionFilters />
}

@code {
    private bool mostrarFiltros;
    private void Alternar() => mostrarFiltros = !mostrarFiltros;
}
```

### Eventos assíncronos

Blazor renderiza ao término de um manipulador `Task`:

```razor
<button disabled="@salvando" @onclick="SalvarAsync">Salvar</button>

@code {
    private bool salvando;

    private async Task SalvarAsync()
    {
        salvando = true;
        try
        {
            await service.SaveAsync();
        }
        finally
        {
            salvando = false;
        }
    }
}
```

Evite `async void`, exceto manipuladores que obrigatoriamente tenham essa assinatura. Com `Task`,
exceções e renderização permanecem observáveis.

### `StateHasChanged`

Normalmente não chame `StateHasChanged`: Blazor chama após eventos e métodos de ciclo de vida. Ele é
útil quando uma mudança vem de timer, evento externo ou callback não acompanhado pelo renderer.

Se a origem puder executar fora do contexto do renderer:

```csharp
await InvokeAsync(StateHasChanged);
```

### Estado compartilhado

Comece com um serviço scoped simples:

```csharp
public sealed class SessionState
{
    public string? UserName { get; private set; }
    public event Action? Changed;

    public void SetUser(string? userName)
    {
        UserName = userName;
        Changed?.Invoke();
    }
}
```

Registro:

```csharp
builder.Services.AddScoped<SessionState>();
```

No WebAssembly standalone, serviços scoped normalmente vivem durante a execução da aplicação na aba.
Não confunda isso com o escopo por requisição de um backend ASP.NET.

Use URL para filtros compartilháveis, estado local para UI efêmera e armazenamento do navegador
somente para dados que precisam sobreviver a recarregamentos.

---

## 8. Ciclo de vida dos componentes

Ordem mais relevante:

1. parâmetros são atribuídos;
2. `OnInitialized{Async}` executa na inicialização;
3. `OnParametersSet{Async}` executa após receber parâmetros;
4. o componente renderiza;
5. `OnAfterRender{Async}` executa após o DOM existir;
6. mudanças posteriores podem repetir parâmetros, renderização e pós-renderização;
7. `Dispose`/`DisposeAsync` executa ao remover o componente.

### Quando usar cada método

```csharp
protected override async Task OnInitializedAsync()
{
    // Carregamento que independe de parâmetros mutáveis.
    categorias = await service.GetCategoriesAsync();
}

protected override async Task OnParametersSetAsync()
{
    // Recarrega quando Id mudar na mesma instância.
    transaction = await service.GetAsync(Id);
}

protected override async Task OnAfterRenderAsync(bool firstRender)
{
    if (firstRender)
    {
        // DOM e @ref existem; adequado para JS interop.
        module = await JS.InvokeAsync<IJSObjectReference>("import", "./js/chart.js");
    }
}
```

Cuidados:

- não faça trabalho caro em `OnAfterRenderAsync` a cada render;
- `OnAfterRenderAsync` não agenda outra renderização automaticamente;
- cancele requisições quando parâmetros mudarem rapidamente;
- descarte timers, assinaturas e módulos JavaScript.

### Cancelamento e descarte

```razor
@implements IAsyncDisposable

@code {
    private readonly CancellationTokenSource cts = new();
    private IJSObjectReference? module;

    public async ValueTask DisposeAsync()
    {
        cts.Cancel();
        cts.Dispose();

        if (module is not null)
        {
            try
            {
                await module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // Relevante principalmente a cenários conectados ao servidor.
            }
        }
    }
}
```

---

## 9. Injeção de dependências e configuração

Registre serviços em `Program.cs`:

```csharp
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddSingleton<Clock>();
```

Injete num componente:

```razor
@inject ITransactionService Transactions
```

Ou num code-behind:

```csharp
public partial class TransactionsPage
{
    [Inject] private ITransactionService Transactions { get; set; } = default!;
}
```

Use interfaces onde houver uma fronteira útil — API, armazenamento, relógio ou implementação que
precisa ser substituída em testes. Não crie interface para toda classe por hábito.

### Configuração por ambiente

`wwwroot/appsettings.json`:

```json
{
    "Api": {
        "BaseUrl": "https://api.velyn.example"
    }
}
```

Leitura:

```csharp
var apiBaseUrl = builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("Api:BaseUrl não configurada.");
```

Tudo em `wwwroot` é público. Nunca coloque senha, chave privada, segredo JWT ou credencial de banco
em `appsettings.json` do cliente.

---

## 10. Comunicação com a API Go

Prefira um cliente tipado por feature em vez de espalhar `HttpClient` pelas páginas.

Contrato:

```csharp
public sealed record TransactionResponse(
    Guid Id,
    string Description,
    long AmountInCents,
    DateOnly Date);

public sealed record CreateTransactionRequest(
    string Description,
    long AmountInCents,
    DateOnly Date);
```

Serviço:

```csharp
public sealed class TransactionService(HttpClient http) : ITransactionService
{
    public async Task<IReadOnlyList<TransactionResponse>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        return await http.GetFromJsonAsync<List<TransactionResponse>>(
            "api/transactions", cancellationToken) ?? [];
    }

    public async Task<TransactionResponse> CreateAsync(
        CreateTransactionRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsJsonAsync(
            "api/transactions", request, cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<TransactionResponse>(
            cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("A API retornou uma resposta vazia.");
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
            return;

        var problem = await response.Content.ReadFromJsonAsync<ApiProblem>(
            cancellationToken: cancellationToken);

        throw new ApiException(
            response.StatusCode,
            problem?.Message ?? "Não foi possível concluir a operação.",
            problem?.Errors);
    }
}
```

Registro:

```csharp
builder.Services.AddScoped<ITransactionService, TransactionService>();
```

### Contrato de erro recomendado

Faça a API Go retornar um formato estável:

```json
{
    "code": "validation_error",
    "message": "Revise os campos informados.",
    "errors": {
        "description": ["A descrição é obrigatória."]
    },
    "traceId": "01J..."
}
```

Não mostre diretamente ao usuário mensagens internas do PostgreSQL ou stack traces.

### Estados obrigatórios de uma página remota

Toda tela que consulta a API deve considerar:

- carregando;
- sucesso com dados;
- sucesso sem dados;
- erro recuperável;
- sem autorização;
- cancelamento por navegação;
- tentativa novamente.

Exemplo:

```razor
@if (loading)
{
    <p aria-live="polite">Carregando transações...</p>
}
else if (error is not null)
{
    <ErrorState Message="@error" OnRetry="LoadAsync" />
}
else if (transactions.Count == 0)
{
    <EmptyState Title="Nenhuma transação" Description="Adicione seu primeiro lançamento." />
}
else
{
    <TransactionList Items="transactions" />
}
```

### Concorrência e cancelamento

Não bloqueie chamadas assíncronas com `.Result` ou `.Wait()`. Cancele pesquisas anteriores:

```csharp
private CancellationTokenSource? searchCts;

private async Task SearchAsync(string term)
{
    if (searchCts is not null)
    {
        await searchCts.CancelAsync();
        searchCts.Dispose();
    }

    searchCts = new CancellationTokenSource();

    try
    {
        results = await service.SearchAsync(term, searchCts.Token);
    }
    catch (OperationCanceledException) when (searchCts.IsCancellationRequested)
    {
    }
}
```

Para busca enquanto digita, adicione debounce; não envie uma requisição por tecla sem necessidade.

### CORS

Se frontend e API estiverem em origens diferentes, a API Go deve permitir explicitamente:

- a origem exata do front-end, não `*` em produção;
- métodos necessários;
- headers necessários;
- credenciais, somente se autenticação usar cookies.

Sempre que possível, publique como `app.velyn.com` e `api.velyn.com`, com TLS, política explícita e
um único domínio organizacional.

---

## 11. Formulários e validação

Modelo de formulário:

```csharp
public sealed class TransactionFormModel
{
    [Required(ErrorMessage = "Informe a descrição.")]
    [StringLength(120, ErrorMessage = "Use no máximo 120 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [Range(1, long.MaxValue, ErrorMessage = "Informe um valor maior que zero.")]
    public long AmountInCents { get; set; }

    [Required(ErrorMessage = "Informe a data.")]
    public DateOnly? Date { get; set; }
}
```

Componente:

```razor
<EditForm Model="model" OnValidSubmit="SubmitAsync" FormName="transaction-create">
    <DataAnnotationsValidator />
    <ValidationSummary />

    <div>
        <label for="description">Descrição</label>
        <InputText id="description" @bind-Value="model.Description" />
        <ValidationMessage For="() => model.Description" />
    </div>

    <div>
        <label for="date">Data</label>
        <InputDate id="date" @bind-Value="model.Date" />
        <ValidationMessage For="() => model.Date" />
    </div>

    <button type="submit" disabled="@submitting">
        @(submitting ? "Salvando..." : "Salvar")
    </button>
</EditForm>
```

Boas regras:

- `OnValidSubmit` para submeter somente quando a validação local passar;
- desabilite envio repetido durante a requisição;
- mantenha o valor digitado quando a API falhar;
- associe erros da API aos campos quando possível;
- coloque foco no resumo ou primeiro campo inválido;
- não dependa apenas de cor para indicar erro;
- a API sempre valida novamente.

No .NET 10, `DataAnnotationsValidator` possui suporte integrado mais amplo para grafos de objetos.
Não adote o antigo pacote experimental de validação de objetos complexos.

### Valores monetários

Não use `double` para dinheiro. No contrato da API, centavos inteiros são simples e previsíveis:

```csharp
long cents = 12345; // R$ 123,45
decimal reais = cents / 100m;
```

No campo visual, aceite a representação localizada, converta de modo explícito e teste `pt-BR`.

---

## 12. Autenticação e autorização com a API Go

Autenticação responde “quem é o usuário”; autorização responde “ele pode fazer isto?”. A decisão
definitiva sempre pertence à API Go.

Para uma aplicação web do mesmo produto, prefira sessão em cookie:

- `HttpOnly`, impedindo leitura pelo JavaScript;
- `Secure`, transmitido apenas por HTTPS;
- `SameSite=Lax` ou política deliberada para a topologia usada;
- expiração e revogação no servidor;
- proteção CSRF em operações que modificam dados.

Evite guardar token de longa duração em `localStorage`: qualquer XSS executado na origem consegue
ler esse valor. Se OAuth/OIDC for necessário, prefira fluxo Authorization Code com PKCE ou um BFF.

### Enviar cookies para uma API em outra origem

```csharp
var request = new HttpRequestMessage(HttpMethod.Get, "api/session");
request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
using var response = await http.SendAsync(request);
```

Isso exige CORS com origem explícita e credenciais habilitadas na API. `Access-Control-Allow-Origin: *`
não pode ser combinado com credenciais.

### Estado de autenticação no Blazor

Implemente `AuthenticationStateProvider` para refletir no cliente a sessão confirmada pela API e
registre:

```csharp
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, ApiAuthenticationStateProvider>();
```

No roteador, use `AuthorizeRouteView` quando a estrutura de autenticação estiver pronta:

```razor
<AuthorizeRouteView RouteData="routeData" DefaultLayout="@typeof(MainLayout)">
    <NotAuthorized>
        <p>Você não tem acesso a esta página.</p>
    </NotAuthorized>
</AuthorizeRouteView>
```

Proteja uma página:

```razor
@attribute [Authorize]
```

Ou uma parte da interface:

```razor
<AuthorizeView Policy="CanManageTrip">
    <Authorized>
        <button>Excluir viagem</button>
    </Authorized>
</AuthorizeView>
```

Isso não é uma barreira de segurança. Um usuário pode modificar o cliente ou chamar a API sem ele.
Cada endpoint Go deve autenticar, autorizar e filtrar recursos pelo usuário/tenant.

---

## 13. JavaScript interop

Use JavaScript somente para APIs do navegador ou bibliotecas sem equivalente adequado em Blazor:

- clipboard;
- foco e medição do DOM;
- gráficos especializados;
- mapas;
- observers;
- download iniciado pelo navegador.

Prefira módulos ES isolados.

`wwwroot/js/clipboard.js`:

```javascript
export async function copy(text) {
    await navigator.clipboard.writeText(text);
}
```

Componente:

```razor
@inject IJSRuntime JS
@implements IAsyncDisposable

@code {
    private IJSObjectReference? module;

    private async Task CopyAsync(string text)
    {
        module ??= await JS.InvokeAsync<IJSObjectReference>(
            "import", "./js/clipboard.js");

        await module.InvokeVoidAsync("copy", text);
    }

    public async ValueTask DisposeAsync()
    {
        if (module is not null)
            await module.DisposeAsync();
    }
}
```

Evite muitas chamadas pequenas entre .NET e JavaScript em loops. Quando necessário, envie os dados
em lote e realize uma única chamada.

Não modifique com JavaScript elementos que Blazor também controla sem um contrato claro: os dois
modelos podem discordar sobre o estado do DOM.

---

## 14. CSS, arquivos estáticos e imagens

CSS global fica em `wwwroot/css/app.css`. CSS pertencente a um componente pode usar isolamento:

```text
TransactionCard.razor
TransactionCard.razor.css
```

O build reescreve os seletores isolados para atingir somente o componente.

Recomendações:

- use propriedades customizadas CSS para tokens de cor, espaço e tipografia;
- prefira layout com Grid/Flexbox a medições via JavaScript;
- defina largura e altura de imagens para evitar layout shift;
- use SVG para ícones simples e WebP/AVIF para fotografias;
- não coloque imagens grandes inline em base64;
- carregue fontes com parcimônia e use `font-display: swap`;
- remova Bootstrap se o projeto deixar de usá-lo; não carregue dois sistemas de UI completos.

### Arquivos em `wwwroot`

São servidos publicamente e preservam caminhos relativos à raiz. Exemplo:

```razor
<img src="images/logo.svg" alt="Velyn" width="128" height="40" />
```

---

## 15. Erros, logging e observabilidade

Use `ErrorBoundary` para impedir que uma falha de renderização destrua uma área inteira:

```razor
<ErrorBoundary @ref="boundary">
    <ChildContent>
        <TransactionPanel />
    </ChildContent>
    <ErrorContent Context="exception">
        <ErrorState Message="Não foi possível exibir as transações." />
    </ErrorContent>
</ErrorBoundary>
```

Não mostre `exception.Message` diretamente em produção. Ela pode conter informação técnica ou
sensível.

Injete logging:

```razor
@inject ILogger<TransactionsPage> Logger

@code {
    private async Task LoadAsync()
    {
        try
        {
            transactions = await service.ListAsync();
        }
        catch (Exception exception)
        {
            Logger.LogError(exception, "Falha ao carregar transações");
            error = "Não foi possível carregar os dados.";
        }
    }
}
```

Logs do navegador não substituem observabilidade do backend. A API deve gerar `traceId`, registrar
latência, status e erros sem registrar senha, cookie, token ou dados pessoais desnecessários.

---

## 16. Acessibilidade e experiência do usuário

O HTML correto resolve grande parte da acessibilidade:

- use `button` para ação e `a`/`NavLink` para navegação;
- todo campo precisa de `label`;
- mantenha ordem lógica de títulos;
- use landmarks como `header`, `nav`, `main` e `footer`;
- preserve foco visível;
- suporte teclado;
- mensagens assíncronas podem usar `aria-live="polite"`;
- modais devem prender foco e devolvê-lo ao elemento que os abriu;
- respeite `prefers-reduced-motion`;
- contraste não pode depender da qualidade do monitor.

O componente `FocusOnNavigate` presente no roteador ajuda leitores de tela a perceber navegações.
Garanta que cada página tenha um `h1` coerente com seu `PageTitle`.

### UX para operações remotas

- mostre feedback imediato;
- evite spinner em toda a tela quando apenas uma parte está atualizando;
- mantenha botões estáveis para evitar mudança de layout;
- confirme ações destrutivas com contexto;
- em erro, diga o que aconteceu e o que o usuário pode fazer;
- não apague um formulário preenchido após falha do servidor.

---

## 17. Testes

Divida a estratégia:

1. testes de unidade para regras e conversões;
2. testes de componente para marcação, eventos e estados;
3. testes de contrato entre cliente C# e API Go;
4. poucos testes end-to-end para fluxos críticos.

### Unidade com xUnit

```csharp
[Theory]
[InlineData(12345, "R$ 123,45")]
public void FormatCurrency_FormatsBrazilianCents(long cents, string expected)
{
    var result = MoneyFormatter.FormatBrl(cents);
    Assert.Equal(expected, result);
}
```

### Componentes com bUnit

O bUnit é uma biblioteca externa amplamente usada para testar componentes Razor:

```csharp
[Fact]
public void EmptyState_RendersTitleAndDescription()
{
    using var context = new TestContext();

    var component = context.RenderComponent<EmptyState>(parameters => parameters
        .Add(p => p.Title, "Nenhuma viagem")
        .Add(p => p.Description, "Crie a primeira viagem."));

    component.Find("h2").TextContent.ShouldBe("Nenhuma viagem");
}
```

Não teste detalhes internos. Teste o que o usuário observa: texto, estado, acessibilidade, eventos e
efeitos externos.

### Contrato com a API Go

Teste pelo menos:

- nomes JSON em `camelCase`;
- campos opcionais e `null`;
- `DateOnly` como `yyyy-MM-dd`;
- instantes com timezone/UTC;
- dinheiro em centavos;
- paginação;
- erros 400, 401, 403, 404, 409 e 500;
- compatibilidade durante deploy gradual de cliente e API.

---

## 18. Desenvolvimento, build e publicação

Comandos habituais:

```bash
dotnet restore client/client.csproj
dotnet watch --project client/client.csproj
dotnet build client/client.csproj
dotnet test
dotnet publish client/client.csproj -c Release -o ./artifacts/client
```

Os arquivos estáticos publicáveis ficam em:

```text
artifacts/client/wwwroot/
```

Nunca avalie tamanho ou desempenho usando Debug. A publicação Release ativa trimming e gera arquivos
Brotli/Gzip previamente comprimidos.

### Reescrita de SPA

Ao acessar diretamente `/transactions`, o servidor estático procura um arquivo físico nesse caminho.
Configure fallback para `index.html` quando o recurso não existir; depois o Router do Blazor assume.

Não aplique o fallback sobre arquivos reais de `_framework`, CSS, imagens ou respostas da API.

### Cache e atualizações

Arquivos com fingerprint podem receber cache longo e imutável. `index.html` precisa ser revalidado
para descobrir uma nova versão. Uma política conceitual:

```text
index.html                   Cache-Control: no-cache
_framework/* com hash       Cache-Control: public,max-age=31536000,immutable
assets com hash              Cache-Control: public,max-age=31536000,immutable
```

Faça deploy atômico ou preserve assets antigos por um período. Misturar `index.html` novo com arquivos
antigos pode causar falhas de integridade durante uma atualização.

### Verificação antes do deploy

```bash
dotnet publish client/client.csproj -c Release
```

No DevTools do navegador, confirme:

- status 200 para todos os recursos de `_framework`;
- `Content-Encoding: br` ou `gzip`;
- tipo MIME correto para `.wasm`;
- fallback de rotas funcionando;
- cache correto;
- nenhuma source map ou configuração sensível inesperada;
- API com HTTPS e CORS restrito.

---

## 19. PWA e funcionamento offline

PWA pode instalar o Velyn e guardar o shell da aplicação, mas adiciona complexidade de atualização e
cache. Só adote quando houver requisito claro de instalação ou uso offline.

Perguntas antes de habilitar:

- quais telas funcionam sem rede?
- operações offline entram em fila?
- como conflitos serão resolvidos?
- como o usuário sabe se está vendo dado desatualizado?
- logout remove dados sensíveis do cache local?
- como uma versão obrigatória será aplicada?

Um service worker não torna automaticamente a API offline. Ele apenas fornece mecanismos de cache e
interceptação; a estratégia de dados precisa ser projetada.

---

## 20. Desempenho próximo de Vue e frameworks JavaScript

### Expectativa honesta

Um Blazor WebAssembly standalone não terá o mesmo payload mínimo de uma aplicação Vue pequena. O
navegador já possui um runtime JavaScript, enquanto o Blazor precisa baixar e inicializar o runtime
.NET e assemblies.

Na medição feita em 28 de julho de 2026, uma publicação Release mínima equivalente ao cliente atual
do Velyn produziu aproximadamente:

```text
Arquivos publicados sem compressão: ~15 MiB
Soma dos arquivos Brotli:           ~2,52 MiB
Maior recurso Brotli (runtime):      ~931 KiB
System.Private.CoreLib Brotli:       ~485 KiB
```

Nem todo arquivo de cultura listado é baixado pelo mesmo navegador, mas o custo-base continua sendo
relevante. Assim, “igual ao Vue” deve significar experiência percebida, fluidez depois de iniciado e
boas métricas na população-alvo — não igualdade literal de bytes.

Metas realistas para o Velyn:

| Métrica                                |                     Meta inicial |
| -------------------------------------- | -------------------------------: |
| conteúdo visível em conexão boa        |                    abaixo de 2 s |
| interatividade na primeira visita, P75 |                    abaixo de 3 s |
| visita com cache aquecido              |                    abaixo de 1 s |
| interação comum depois de iniciado     | resposta visual abaixo de 100 ms |

Meça por percentis e dispositivo real. Uma média esconde usuários em celulares lentos.

### 20.1 Publique sempre em Release

```bash
dotnet publish client/client.csproj -c Release -o ./artifacts/client
```

Release ativa trimming de IL. Debug inclui recursos de desenvolvimento e não representa produção.
Teste cuidadosamente caminhos que dependam de reflexão, porque trimming pode remover código que não
parece usado estaticamente.

### 20.2 Sirva Brotli corretamente

O publish já cria `.br` e `.gz`; o host precisa negociar e responder com `Content-Encoding: br` ou
`gzip`. Não basta os arquivos comprimidos existirem no disco.

Teste no navegador:

1. abra DevTools → Network;
2. recarregue com cache desabilitado;
3. selecione `dotnet.native...wasm`;
4. confira `Content-Encoding: br`;
5. compare “Transferred” com “Resource size”.

Sem Brotli, a meta de carregamento inicial degrada severamente.

### 20.3 Use CDN para o cliente estático

Hospede `index.html`, `_framework`, CSS, fontes e imagens num CDN próximo do usuário. A localização da
API continua importante para requisições, mas o download inicial do Blazor deve vir da borda.

Use:

- HTTP/2 ou HTTP/3;
- TLS moderno;
- cache imutável para arquivos com fingerprint;
- `index.html` revalidado;
- deploy sem quebrar assets ainda usados por clientes abertos.

### 20.4 Preserve o preload do .NET 10

O projeto já possui:

```xml
<OverrideHtmlAssetPlaceholders>true</OverrideHtmlAssetPlaceholders>
```

E em `index.html`:

```html
<link rel="preload" id="webassembly" />
```

No .NET 10, essa combinação permite priorizar e armazenar cedo os assets de framework. Não remova sem
medir o efeito.

### 20.5 Controle bibliotecas e payload a cada mudança

Antes de adicionar pacote de UI, gráficos, Excel, PDF ou JSON alternativo:

- ele executará no primeiro carregamento?
- existe API nativa suficiente?
- pode ficar numa feature lazy-loaded?
- quanto acrescenta comprimido?
- é compatível com trimming?

Registre uma linha de base no CI:

```bash
find artifacts/client/wwwroot/_framework -name '*.br' -printf '%s\n' \
  | awk '{ total += $1 } END { printf "%.2f MiB\n", total / 1048576 }'
```

Esse total é um indicador, não o payload exato de um navegador, mas detecta regressões grandes.

### 20.6 Separe features para lazy loading

Lazy loading funciona por assembly. Para adiar relatórios ou importação de extratos, eles precisam
estar em projetos/assemblies separados. Não crie dezenas de assemblies minúsculos; separe áreas
grandes que não são necessárias para login ou dashboard inicial.

No projeto cliente:

```xml
<ItemGroup>
  <BlazorWebAssemblyLazyLoad Include="Velyn.Reports.wasm" />
</ItemGroup>
```

Carregue o assembly durante a navegação conforme a documentação oficial. Inclua também dependências
exclusivas da feature. Teste navegação direta, erros de rede e atualização entre versões.

### 20.7 Reduza dados de globalização com segurança

O Velyn precisa de `pt-BR` para moedas, datas e números. Portanto, não habilite
`InvariantGlobalization` apenas para ganhar bytes: isso pode introduzir comportamento incorreto.

Prefira gerar ou selecionar dados ICU adequados apenas às culturas suportadas. Teste:

- `R$ 1.234,56`;
- datas e calendários;
- comparação e ordenação de texto;
- parsing de entrada;
- timezone e horário de verão.

`InvariantTimezone` também só deve ser usado se o produto não precisar de conversões e nomes locais
de timezone.

### 20.8 Não use AOT para melhorar o primeiro carregamento

AOT compila IL para WebAssembly nativo e pode melhorar tarefas intensivas de CPU, mas normalmente
aumenta muito o download. Para um sistema administrativo dominado por formulários e HTTP, interpreter
ou JIT parcial tende a ser a troca mais equilibrada.

Considere AOT somente se profiling mostrar gargalo real em cálculo local pesado. Compare:

- payload Brotli;
- tempo até interatividade;
- execução da tarefa pesada;
- memória;
- aparelhos intermediários.

### 20.9 Renderize listas e tabelas com disciplina

Para listas grandes:

```razor
<Virtualize Items="transactions" Context="transaction" ItemSize="48">
    <TransactionRow Item="transaction" @key="transaction.Id" />
</Virtualize>
```

Virtualização renderiza apenas a região visível. Se a lista vem da API, paginação no servidor ainda é
necessária; não baixe cem mil registros para virtualizá-los no cliente.

Evite:

- componentes profundos por célula sem necessidade;
- lambdas e objetos novos em loops muito quentes;
- recalcular ordenação e formatação cara em toda renderização;
- atualizar a tabela inteira a cada tecla;
- usar reflexão para mapear cada célula.

### 20.10 Reduza renderizações desnecessárias depois do startup

- mantenha estado perto de onde é usado;
- não transforme toda a aplicação num único estado global notificável;
- passe tipos primitivos ou objetos imutáveis quando isso simplificar detecção de mudança;
- use `@key` corretamente;
- agrupe mudanças relacionadas;
- não chame `StateHasChanged` sem motivo;
- avalie `ShouldRender` apenas após profiling, pois ele aumenta complexidade.

O objetivo não é eliminar renderizações, mas impedir trabalho caro sem mudança visual útil.

### 20.11 Otimize rede e API, não somente WebAssembly

Depois do startup, a sensação de velocidade depende principalmente da API:

- evite cascatas de chamadas sequenciais;
- crie endpoints voltados à tela quando isso reduzir round trips;
- pagine listas;
- comprima JSON;
- retorne somente campos necessários;
- execute buscas com debounce e cancelamento;
- use optimistic UI apenas quando reversão for clara;
- mantenha API e PostgreSQL próximos;
- meça P50, P75, P95 e erros.

Uma tela que faz cinco requisições sequenciais a uma API com 120 ms de RTT já perde pelo menos 600 ms
somente em latência. Paralelize requisições independentes ou redesenhe o endpoint.

### 20.12 Otimize imagens, CSS, fontes e JavaScript

O runtime não deve virar desculpa para ignorar o restante:

- remova CSS de frameworks não utilizados;
- evite bibliotecas duplicadas;
- faça lazy load de imagens abaixo da dobra;
- defina dimensões para evitar CLS;
- limite pesos e variantes de fonte;
- carregue gráficos/mapas apenas quando visíveis;
- agrupe chamadas JS interop;
- observe tamanho de ícones e imagens no mesmo orçamento do WASM.

### 20.13 Mostre uma experiência útil durante o carregamento

No standalone, `index.html` pode exibir um shell leve antes do runtime iniciar:

- logo e identidade visual;
- fundo e estrutura aproximada;
- indicador acessível;
- mensagem curta;
- CSS crítico pequeno.

Isso melhora percepção, mas não antecipa interatividade. Não apresente botões que parecem ativos antes
de o Blazor poder responder.

Se conteúdo real abaixo de 2 segundos for requisito rígido em redes móveis, considere migrar para
Blazor Web App com prerenderização `InteractiveWebAssembly`/`InteractiveAuto`. Isso exige um host
ASP.NET para renderizar HTML; deixa de ser um frontend puramente estático servido independentemente
da API Go.

### 20.14 PWA ajuda visitas seguintes, não a primeira instalação

Um service worker pode pré-armazenar assemblies e oferecer ótima reabertura. Ele não reduz o custo da
primeira visita e pode complicar atualizações. Adote por requisito de produto, não como remendo de
performance.

### 20.15 Meça como produto real

Use DevTools e Lighthouse para diagnóstico, mas também colete Web Vitals de usuários reais:

- LCP: quando o conteúdo principal aparece;
- INP: resposta às interações;
- CLS: estabilidade visual;
- tempo até o Blazor estar interativo;
- payload transferido na primeira visita;
- cache hit em visitas seguintes;
- modelo do aparelho, rede e região de forma respeitosa à privacidade.

Cenários mínimos de teste:

```text
1. Desktop rápido + cache vazio
2. Celular intermediário + 4G + cache vazio
3. Mesmos dispositivos + cache aquecido
4. CPU desacelerada no DevTools
5. API com latência semelhante à produção
6. Deploy de uma nova versão com aba antiga aberta
```

### Checklist de performance do Velyn

- [ ] Release com trimming validado
- [ ] Brotli realmente servido
- [ ] CDN para todos os arquivos estáticos
- [ ] preload do WebAssembly preservado
- [ ] cache longo para assets com fingerprint
- [ ] `index.html` revalidado
- [ ] orçamento de payload acompanhado no CI
- [ ] ICU limitado às culturas necessárias, sem quebrar `pt-BR`
- [ ] bibliotecas grandes isoladas/lazy-loaded
- [ ] listas grandes paginadas e virtualizadas
- [ ] nenhuma cascata desnecessária de chamadas HTTP
- [ ] imagens, fontes e CSS incluídos no orçamento
- [ ] teste em celular intermediário real
- [ ] métricas P75 acompanhadas em produção
- [ ] AOT usado somente se profiling justificar
- [ ] estratégia de atualização/cache testada

---

## 21. Erros comuns e diagnóstico rápido

### “The type or namespace name ... does not exist”

Confira:

- se o `.razor` existe;
- namespace gerado pela pasta e `RootNamespace`;
- `@using` em `_Imports.razor`;
- nome do componente e capitalização;
- referência de projeto quando estiver noutro assembly.

No caso já encontrado no Velyn, `App.razor` apontava para `Pages.NotFound`, mas
`Pages/NotFound.razor` ainda não existia.

### Página funciona navegando, mas retorna 404 ao atualizar

Falta fallback de SPA para `index.html` no host.

### Funciona em Debug e quebra em Release

Suspeite de trimming/reflection, arquivo com capitalização incorreta no Linux ou configuração não
publicada. Reproduza sempre com `dotnet publish -c Release`.

### Arquivos `.br` existem, mas o download continua grande

O host não está negociando compressão. Confira `Content-Encoding` na resposta, não apenas arquivos no
diretório.

### API funciona no terminal e falha no navegador

Verifique CORS, HTTPS, certificado, preflight `OPTIONS`, cookies/SameSite e mixed content.

### UI não atualiza após evento externo

Use `InvokeAsync(StateHasChanged)` e confirme que a assinatura é descartada ao remover o componente.

### Evento executa duas vezes

Verifique clique e submit simultâneos, dupla assinatura, botão sem `type="button"` dentro de formulário
ou renderização/prerenderização em modelo hospedado.

### Alteração não aparece após deploy

Inspecione service worker, cache de `index.html`, assets antigos, falhas de integridade e se o deploy
misturou duas versões.

---

## 22. Checklist antes de concluir uma feature

- [ ] página possui título e `h1`
- [ ] componentes têm responsabilidade e nomes claros
- [ ] parâmetros obrigatórios usam `EditorRequired`
- [ ] listas dinâmicas usam `@key`
- [ ] carregando, vazio, sucesso e erro foram tratados
- [ ] chamadas aceitam `CancellationToken`
- [ ] formulário impede envio duplicado
- [ ] erros do servidor são associados corretamente
- [ ] teclado, foco, labels e leitor de tela foram considerados
- [ ] API revalida e reautoriza tudo
- [ ] nenhum segredo foi colocado no cliente
- [ ] contrato JSON foi testado contra a API Go
- [ ] console do navegador não contém erro
- [ ] build Release funciona
- [ ] impacto no payload foi observado

---

## 23. Referência rápida

| Necessidade                      | Recurso                                |
| -------------------------------- | -------------------------------------- |
| valor C# no HTML                 | `@value`                               |
| evento de clique                 | `@onclick="Method"`                    |
| bind de campo                    | `@bind-Value="model.Property"`         |
| parâmetro do componente          | `[Parameter]`                          |
| evento para o pai                | `EventCallback<T>`                     |
| conteúdo filho                   | `RenderFragment`                       |
| injetar serviço                  | `@inject` ou `[Inject]`                |
| rota                             | `@page "/path/{Id:guid}"`              |
| query string                     | `[SupplyParameterFromQuery]`           |
| navegar                          | `NavigationManager.NavigateTo`         |
| formulário                       | `EditForm`                             |
| validação                        | `DataAnnotationsValidator`             |
| chamada JSON                     | `GetFromJsonAsync` / `PostAsJsonAsync` |
| conteúdo condicional por usuário | `AuthorizeView`                        |
| proteger rota visualmente        | `[Authorize]`                          |
| JavaScript                       | `IJSRuntime` + módulo ES               |
| lista grande                     | `Virtualize` + paginação na API        |
| erro de renderização             | `ErrorBoundary`                        |
| mudar título                     | `PageTitle`                            |
| mudar `<head>`                   | `HeadContent`                          |
| cancelar operação                | `CancellationTokenSource`              |
| limpar recursos                  | `IDisposable` / `IAsyncDisposable`     |

---

## 24. Documentação oficial recomendada

- [Visão geral do Blazor no ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/blazor/?view=aspnetcore-10.0)
- [Modelos de hospedagem](https://learn.microsoft.com/en-us/aspnet/core/blazor/hosting-models?view=aspnetcore-10.0)
- [Componentes Razor](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/?view=aspnetcore-10.0)
- [Ciclo de vida](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/lifecycle?view=aspnetcore-10.0)
- [Roteamento e navegação](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/routing?view=aspnetcore-10.0)
- [Injeção de dependências](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/dependency-injection?view=aspnetcore-10.0)
- [Formulários](https://learn.microsoft.com/en-us/aspnet/core/blazor/forms/?view=aspnetcore-10.0)
- [Validação no .NET 10](https://learn.microsoft.com/en-us/aspnet/core/blazor/forms/validation?view=aspnetcore-10.0)
- [Chamar APIs Web](https://learn.microsoft.com/en-us/aspnet/core/blazor/call-web-api?view=aspnetcore-10.0)
- [Autenticação e autorização](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/?view=aspnetcore-10.0)
- [Gerenciamento de estado no WebAssembly](https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management/webassembly?view=aspnetcore-10.0)
- [JavaScript interop](https://learn.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability/?view=aspnetcore-10.0)
- [Hospedar e publicar WebAssembly](https://learn.microsoft.com/en-us/aspnet/core/blazor/host-and-deploy/webassembly/?view=aspnetcore-10.0)
- [Lazy loading de assemblies](https://learn.microsoft.com/en-us/aspnet/core/blazor/webassembly-lazy-load-assemblies?view=aspnetcore-10.0)
- [Globalização e ICU](https://learn.microsoft.com/en-us/aspnet/core/blazor/globalization-localization?view=aspnetcore-10.0)
- [Práticas de renderização](https://learn.microsoft.com/en-us/aspnet/core/blazor/performance/rendering?view=aspnetcore-10.0)
- [PWA](https://learn.microsoft.com/en-us/aspnet/core/blazor/progressive-web-app/?view=aspnetcore-10.0)
- [Cache e falhas de integridade](https://learn.microsoft.com/en-us/aspnet/core/blazor/host-and-deploy/webassembly/bundle-caching-and-integrity-check-failures?view=aspnetcore-10.0)
