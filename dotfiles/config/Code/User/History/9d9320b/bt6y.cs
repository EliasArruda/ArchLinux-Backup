namespace Teste.Components.Pages.Models;

public sealed class TransactionService : ITransactionService
{
    private readonly List<Transaction> transactions = [
        new(1, "Salario", 2500m),
        new(2, "Mercado", 3500m)
    ];
    public Task AddAsync(string description, decimal amount)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException(
                "Informe a descrição"
            );
        }

        if (amount <= 0)
        {
            throw new ArgumentException(
                "O valor deve ser positivo"
            );
        }

        var nextId = transactions.Count == 0
            ? 1
            : transactions.Max(x => x.Id) + 1;

        transactions.Add(new Transaction(
            nextId,
            description.Trim(),
            amount
        ));

        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(int id)
    {
        var removed = transactions.RemoveAll(
            transaction => transaction.Id == id
        );

        return Task.FromResult(removed > 0);
    }

    public Task<IReadOnlyList<Transaction>> GetAllAsync()
    {
        IReadOnlyList<Transaction> result = transactions.AsReadOnly();
        return Task.FromResult(result);
    }
}
