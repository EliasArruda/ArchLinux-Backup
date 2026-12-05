## Where

`Where` mantém todos os elementos que atendem a condição

```razor
@foreach (var transaction in expenses)
{
  <span>@transaction.Description</span>
}

@code {
  private List<Transaction> expenses =>
    transactions
      .Where(transaction => transaction.Type == TransactionType.Expense)
      .ToList();

  private readonly List<Transaction> transactions = [
    new(){Id = 1, Description = "Salario", Amount = 2500m, Type = TransactionType.Income},
    new(){Id = 2, Description = "Mercado", Amount = 4500m, Type = TransactionType.Expense},
    new(){Id = 1, Description = "Internet", Amount = 6500m, Type = TransactionType.Income},
  ];
}
```

---

## FirstOrDefault

Retorna o primeiro elemento
