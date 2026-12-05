## Listas

Uma lista armazena vários objetos:

```cs
var transactions = new List<Transaction>();
```

---

Adicionando:

```cs
transaction.Add(new Transaction{
  Id = 1,
  Description = "Salario",
  Amount = 2500,
  Type = Transaction.Income
})
```

---

## Percorrendo

```cs
foreach (var transaction in transactions)
{
  Console.WriteLine(transaction.Description)
}
```
