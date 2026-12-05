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

```razor
@if (firstElement is not null)
{
  <div>
    <span>ID: @firstElement.Id</span><br>
    <span>Description: @firstElement.Description</span><br>
  </div>
}
else
{
  <span>Esse elemento é nulo</span>
}
<hr style="border: 2px solid aqua;">


@code {
  private Transaction? firstElement =>
    transactions.FirstOrDefault(element => element.Type == TransactionType.Income);

  private readonly List<Transaction> transactions = [
    new(){Id = 1, Description = "Salario", Amount = 2500m, Type = TransactionType.Income},
    new(){Id = 2, Description = "Mercado", Amount = 4500m, Type = TransactionType.Expense},
    new(){Id = 1, Description = "Internet", Amount = 6500m, Type = TransactionType.Income},
  ];
}
```

---

## Select

O `Select` transforma cada elemento

```txt
Transaction -> string
```
