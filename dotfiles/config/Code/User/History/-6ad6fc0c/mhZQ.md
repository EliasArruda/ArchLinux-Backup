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

```razor
@page "/form"

<EditForm Model="form" OnValidSubmit="Save" FormName="create-transaction">
    <InputText @bind-Value="form.Description" />
    <InputNumber @bind-Value="form.Amount" />
    <button type="submit">Submit</button>
</EditForm>

<p>Message: @Message</p>

@code
{
    private TransactionForm form = new();
    private string Message { get; set; } = string.Empty;

    private void Save()
    {
        Message = $"Salvo {form.Description} com sucesso";
    }
}
```

- **Diferença**: Em comparação ao utilizar o `form` normal, juntamente com a utlização de `EditForm` se torna dependente do uso de `Input` com `I` maiusculo

```razor
@* Elemento HTML comum *@
<input @bind="description" />

@* Componente de formulário do Blazor *@
<InputText @bind-Value="form.Description" />
```

---

## Data Annotations

Adicionar regras diretamente ao `model`

- **Atributos Comuns**

```txt
[Required]       → obrigatório
[StringLength]   → limita o texto
[Range]          → limita valores
[EmailAddress]   → valida email
[Compare]        → compara dois campos
```

- **Exemplo**:

```cs
using System.ComponentModel.DataAnnotations;
using Teste.Components.Pages.Models;

namespace Teste.Components.Pages.Formularios.Models;

public class TransactionForm
{
    [Required]
    [StringLength(
        100,
        MinimumLength = 3,
        ErrorMessage = "Use entre 3 e 100 caracteres.")]
    public string Description { get; set; } = string.Empty;

    [Range(
        0.01,
        1000,
        ErrorMessage = "Informe um valor maior que zero")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Escolha o tipo")]
    public TransactionType? Type { get; set; }
}
```

- **DataAnnotationsValidator**: Ativa as regras colocadas no `Model`

```razor
<DataAnnotationsValidator/>
```

- **ValidationMessage**: Erro de um campo, permite trazer o erro esperado por aquele campo

```razor
<ValidationMessage For="() => form.Amount"/>
```

- **ValidationSummary**: Resumo de todos os errors

```razor
<ValidationSummary/>
```

---

## FormName

Permite identificar o `formulario`, cada formulario deve possuir seu `FormName` sendo importante para processamentos no servidor

```razor
<EditForm FormName="server-request"></EditForm>
```
