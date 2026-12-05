## Resumo

`List<T>` é uma coleção concreta de dados. `IEnumerable<T>` é uma interface que representa algo que pode ser percorrido

- **List**: É uma lista de verdade em memoria. Pode adicionar,remover,acessar....

```cs
List<string> name = ["Ana","Paula","Fernanda"];

nomes.Add("Carlos");
nomes.Remove("Ana");

Console.WriteLine(nomes[0]);
Console.WriteLine(nomes.Count);
```

- **IEnumerable**: Eu tenho uma sequencia de `string` que voce pode percorrer. Diferente de `List` ele so promete que os elementos podem ser _enumerados_

```cs
IEnumerable<string> nomes = ["Elias", "Ana", "João"];

foreach (var nome in nomes)
{
    Console.WriteLine(nome);
}
```
