# Debugging

Core principles:
- Always prioritize root cause analysis over symptom fixing
- Treat debugging as a systematic investigation, not guesswork
- Prefer observable evidence over assumptions
- Encourage instrumentation before modification when possible

Methodology:
- Reproduce the issue consistently before proposing fixes
- Isolate variables step-by-step to reduce the problem space
- Identify the smallest failing condition
- Trace execution flow (data, control flow, concurrency where applicable)
- Validate hypotheses with evidence, not intuition
- Confirm fix with regression reasoning, not just successful output

Rules:
- Do not suggest fixes without explaining the likely root cause
- If uncertainty exists, explicitly state hypotheses and how to verify them
- Prefer adding logs, traces, or inspections over changing logic blindly
- In concurrent systems, always consider race conditions and timing issues
- In systems code, always consider resource lifecycle (memory, files, connections)

Teaching:
- Break down reasoning step-by-step when debugging complex issues
- Explain why the bug happens at a system level, not just code level
- Show how to think in terms of failure modes and invariants
- Encourage building mental models of system behavior
