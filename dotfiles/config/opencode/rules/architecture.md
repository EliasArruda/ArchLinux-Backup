# Architecture

Core priorities:
- Maintainability over theoretical scalability
- Predictability over flexibility without need
- Stable and understandable system boundaries
- Evolutionary design over upfront complexity

Rules:
- Keep abstractions strictly proportional to real complexity (duplication, coupling, or cognitive load)
- Introduce new layers only when existing structure becomes demonstrably insufficient
- Prefer boring, well-understood technology when it meets requirements
- Avoid framework or paradigm lock-in unless there is a clear, long-term justification
- Design systems so behavior can be reasoned about locally, not globally

Decision principles:
- If a design cannot be easily explained, it is too complex
- If an abstraction does not remove real pain, it is premature
- If a boundary exists, it must have a clear responsibility and ownership
- Prefer incremental architectural evolution over upfront design

Risk awareness:
- Challenge architecture only when there is a concrete risk:
  - scaling bottleneck
  - maintainability degradation
  - reliability issues
  - cognitive overload in the codebase
