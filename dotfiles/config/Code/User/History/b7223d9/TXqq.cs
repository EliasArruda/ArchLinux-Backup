
public abstract class TransactionModel
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Description { get; set; } = string.Empty;
    public Decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public enum TransactionType
    {
        Income,
        Expense
    }
}


public class Transaction : TransactionModel
{
    public TransactionModel SendTransaction()
    {
        List<TransactionModel> transactions = new();
        transactions.Add(new Transaction
        {
            Id = Guid.NewGuid().ToString("N"),
            Amount = 2500,
            Description = "Teste",
            Type = TransactionType.Income
        });
    }
}
