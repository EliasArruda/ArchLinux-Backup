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
