## Lambda

Lambda e nada mais e nada menos, que uma função curta:

```cs
transaction => transaction.Amount > 300
```

---

# Usando no Blazor

```cs
<p>Dobro de 50: @doubleValue(50) </p>

@code {
  private Func<decimal, decimal> doubleValue =
    value => value * 2;
}
```
