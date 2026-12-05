namespace Teste.Components.Pages.Models;

public class Transaction
{

    public int Id { get; set; }
    public required string Description { get; init; }
    public decimal Amount { get; init; }
    public TransactionType Type { get; init; }
}

public enum TransactionType
{
    Income,
    Expense
}
