#flashcards

@Bind;;;Permite eu pegar valores dos inputs
`<EditForm>`;;;Diferente do `<form>` tradicional, ele valida em tempo de runtime o formulario e monitora o estado do modelo, para que seja decidido se pode enviar ou nao o formulario
Estado do Modelo;;;Significa acompanhar tudo oque acontece com os dados do `formulario` em tempo real
Blazor-Inputs;;; A real vantagem de se utilizar ele, e que em tempo de execução ele conversa com o sistema de validação.
@Bind-Value;;;Se utiliza em componentes blazor
Data Annotations Blazor;;; Permite voce definir `regras de negocios` no seu `<Input>`
[Required];;;Força o usuario a passa valores ao input
[StringLength];;; Define o minimo de caracteres ao input
[Range];;; Define um valor `Minimo` e `Maximo` ao input
[EmailAddress];;; Define o input como `Email`
`<DataAnnotationsValidator>`;;; Valida os dados automaticamente
`<ValidationSummary>`;;; Exibe uma lista de todos os erros na pagina
`<ValidationMessage For="..."/>`;;; Exibe uma mensagem de erro especifica logo embaixo do input
`<SupplyParameterFromFor>`;;; Para nao reiniciar toda vez o objeto a cada `POST`