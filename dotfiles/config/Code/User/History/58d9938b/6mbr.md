## LINQ

```cs
.Where(condition)       // filtrar
.FirstOrDefault(...)    // encontrar um ou null
.Select(...)            // transformar
.OrderBy(...)           // menor para maior
.OrderByDescending(...) // maior para menor
.Any(...)               // existe algum?
.All(...)               // todos atendem?
.Count(...)             // contar
.Sum(...)               // somar
.Average(...)           // média
.Min(...)               // menor valor
.Max(...)               // maior valor
.ToList()               // criar a lista final


.GroupBy(x => x.Category) // agrupar
.Distinct()               // remover valores repetidos
.DistinctBy(x => x.Id)    // remover objetos repetidos

.Skip(10)                 // ignorar dez
.Take(10)                 // pegar dez

.ToList()                 // executar e criar uma lista
.ToArray()                // executar e criar um array
```

---

## Razor

```razor
@* Pai envia dados ao filho *@
[Parameter]

@* Indica parâmetro obrigatório no editor *@
[EditorRequired]

@* Filho envia evento ao pai *@
EventCallback
EventCallback<T>

@* Recebe conteúdo Razor *@
RenderFragment
RenderFragment<T>

@* Recebe atributos HTML adicionais *@
[Parameter(CaptureUnmatchedValues = true)]

@* Identifica elementos de uma lista *@
@key

@* Cria referência direta ao componente *@
@ref
```

---

## Formulario Blazor

```razor
@bind
    @* Liga HTML e variável C# *@

@bind:event="oninput"
    @* Atualiza enquanto digita *@

@bind-Value
    @* Liga um componente Input ao model *@

<EditForm Model="form">
    @* Formulário simples *@

<EditForm EditContext="editContext">
    @* Controle avançado *@

<DataAnnotationsValidator />
    @* Ativa Data Annotations *@

<ValidationMessage For="() => form.Name" />
    @* Erro de um campo *@

<ValidationSummary />
    @* Todos os erros *@

OnValidSubmit
    @* Executa se estiver válido *@

OnInvalidSubmit
    @* Executa se estiver inválido *@

OnSubmit
    @* Executa sempre; validação manual *@

FormName
    @* Nome único do formulário *@
```
