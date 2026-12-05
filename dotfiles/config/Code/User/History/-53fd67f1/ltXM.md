# O que é o @Bind ?
---
`Two-Way Data Binding ( Vinculação de duas vias )`, Quando se utiliza o `@bind`.
o `blazor` faz 2 coisas

- Atualiza o input quando a variavel muda
- Atualiza a variavel no c# quando o usuario digita
```razor
<input @bind="Name" />
<p>@Name</p>

@code {
    private string Name { get; set; }
}
```
---

## Diagrama Demonstrativo
![](../../../Excalidraw/BindBlazor.svg)

---

## Componente (`EditForm`)
Para formularios nao se utiliza `<form>` do `HTML`, Mas sim o componente `<EditForm>`. Ele oferece integração nativa com validação e gerenciamento de estado
```cs
<EditForm Model="@usuario" OnValidSubmit="HandleValidSubmit" OnInvalidSubmit="HandleInvalidSubmit">
    // Inputs aqui
    <button>Submit</button>
</EditForm>

@code {
    private Usuario usuario {get;set;}
    
    public void HandleValidSubmit()
    {
        // Dados validos aqui
    }
    
    public void HandleInvalidSubmit()
    {
        // Dados Invalidos aqui
    }
}
```
---
## Diagrama explicativo
![](../../../Excalidraw/EditFormBlazor.svg)

---
## Componentes de Input
Dentro do `<EditForm>` substituimos os `<input>` comuns por nativos do **Blazor**. A vantagem e que esse componentes conversam com o sistema de validação

| Componente        | Tipo De Dado  | Uso Principal               |
| ----------------- | ------------- | --------------------------- |
| `<InputText>`     | `string`      | Nomes, Emails, Endereços    |
| `<InpuNumber>`    | `int,float`   | Idades,Precos,quantidades   |
| `<InputCheckbox>` | `bool`        | Termos de aceite,flags      |
| `<InputDate>`     | `DateTime`    | Tudo que envolve calendario |
| `<InputSelect>`   | `Enum,String` | Lista de seleção            |
| `<InputTextArea>` | `string`      | Comentario, descrição       |

Diferente do `@bind` simples, em componentes **Blazor** utilizamos
`@bind-Value=""`, pois estamos vinculando a uma propriedade

---
## Validação de dados
A validação e feita através de **Data Annotations**. Isso significa que voce define a `regra de negocios` na sua classe.
```cs
public class Usuario {
    [Required(ErrorMessage = "O nome é Obrigatorio")]
    [StringLength(50, ErroMessage=" O nome deve ter no minimo 50 caracteres")]
    public string Name {get;set;}

    [Required]
    [Range(18,100, ErrorMessage="Voce deve ter entre 18 a 100 anos")]
    public int Idade {get;set;}
    
    [Required]
    [EmailAddress(ErrorMessage="Por favor insira um email valido")]
    public string Email {get;set;}
}
```
### Componentes essenciais
- `<DataAnnotationsValidator/>`: Valida os dados automaticamente
- `<ValidationSummary/>`: Exibe uma lista de todos os erros da pagina
- `<ValidationMessage For="() => usuario.Name"/>`: Exibe mensagem de erro especifico
---
## Blazor Static
Para que o formulario funcione corretamente em mode `Blazor Static` será necessario a utilização do `<SupplyParameterFromForm>` pois sem a utilização da propria, o seu objeto será reiniciado perdendo os valores definido pelo usuario

---