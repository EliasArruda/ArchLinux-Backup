namespace Teste.Components.Pages.Models;

public interface ITransactionService
{
    Task<IReadOnlyList<Transaction>> GetAllAsync();
    Task AddAsync(string description, decimal amount);
    Task<bool> DeleteAsync(int id);
}
