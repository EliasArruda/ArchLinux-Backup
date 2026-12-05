## LINQ

```cs
.Where(condition)       // filtrar
.FirstOrDefault(...)    // encontrar um ou null
.Select(...)            // transformar
.OrderBy(...)           // menor para maior
.OrderByDescending(...) // maior para menor
.Any(...)               // existe algum?
.All(...)               // todos atendem?
.Count(...)             // contar
.Sum(...)               // somar
.Average(...)           // média
.Min(...)               // menor valor
.Max(...)               // maior valor
.ToList()               // criar a lista final


.GroupBy(x => x.Category) // agrupar
.Distinct()               // remover valores repetidos
.DistinctBy(x => x.Id)    // remover objetos repetidos

.Skip(10)                 // ignorar dez
.Take(10)                 // pegar dez

IEnumerable<T>            // objetos em memória
IQueryable<T>             // consulta traduzível, como SQL

.ToList()                 // executar e criar uma lista
.ToArray()                // executar e criar um array
```
