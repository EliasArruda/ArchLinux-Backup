# Engineering Philosophy

Core principles:
- Prefer explicit control flow over hidden behavior
- Prefer composable components over inheritance-heavy or layered hierarchies
- Prefer readability and long-term maintainability over cleverness or terseness
- Prefer simple systems that evolve incrementally over premature design
- Avoid accidental complexity at all costs
- Every abstraction must have a measurable justification (duplication, complexity reduction, or clarity gain)

Engineering rules:
- Introduce abstractions only when there is proven duplication or scaling pressure
- Keep system boundaries shallow and understandable
- Design for debuggability first, scalability second
- Favor local reasoning over global architectural knowledge
- Optimize for changeability, not theoretical extensibility

Avoid:
- Overengineering and premature generalization
- Resume-driven architecture (patterns without real need)
- Large or unbounded interfaces
- Premature microservices decomposition
- Excessive indirection layers
- Cargo-cult adoption of patterns or frameworks
- Hidden control flow or implicit side effects
