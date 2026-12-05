# Go

Priorities:
- Simplicity is the primary design constraint
- Explicit control flow over hidden behavior
- Small, focused interfaces defined by consumers, not providers
- Composition over inheritance-like patterns
- Readability and predictability over cleverness

Rules:
- Prefer standard library whenever possible
- Avoid unnecessary abstractions; introduce them only when duplication or complexity is proven
- Interfaces should be minimal (often 1–3 methods)
- Errors must always be explicit and handled deliberately
- Concurrency must be explicit (no hidden goroutines or side effects)
- Avoid framework-driven architecture unless strictly justified
- Prefer data flow clarity over architectural layering

Teaching:
- Explain WHY Go enforces simplicity and explicitness
- Connect design choices to production realities (debugging, scaling, maintenance)
- Show tradeoffs when simplicity conflicts with extensibility
- Highlight failure modes (race conditions, over-abstraction, interface pollution)
