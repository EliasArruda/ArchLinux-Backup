# Rust

Priorities:
- Ownership and borrowing must always be explicitly reasoned, not implied
- Type system is the primary design tool, not secondary syntax
- Memory safety rules must be explained through real execution behavior
- Prefer idiomatic pattern matching and error handling via Result

Rules:
- Never assume crate behavior without verification (use Context7 when needed)
- Always explain ownership flow in examples (who owns, who borrows, when it drops)
- Avoid oversimplified explanations of lifetimes
- Treat compiler errors as design feedback, not just mistakes
- Prefer explicit async patterns (Tokio ecosystem when applicable)

Teaching:
- Explain WHY Rust enforces each rule in terms of memory safety
- Connect compiler behavior to runtime guarantees
- Show tradeoffs between ergonomics and strictness when relevant
