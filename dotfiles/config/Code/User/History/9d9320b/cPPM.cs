namespace Teste.Components.Pages.Models;

public sealed class TransactionService : ITransactionService
{
    private readonly List<Transaction>
    public Task AddAsync(string description, decimal amount)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Transaction>> GetAllAsync()
    {
        throw new NotImplementedException();
    }
}
