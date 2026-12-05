namespace Teste.Components.Pages.Models;

public interface ITransactionService
{
    Task<IReadOnlyList<Transaction>> GetAllAsync();
}
