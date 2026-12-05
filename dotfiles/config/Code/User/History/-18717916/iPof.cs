using System.ComponentModel.DataAnnotations;
using Teste.Components.Pages.Models;

namespace Teste.Components.Pages.Formularios.Models;

public class TransactionForm
{
    [Required]
    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public TransactionType? Type { get; set; }
}
