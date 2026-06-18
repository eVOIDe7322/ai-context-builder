# Debugging.md

## Read when

Read this file when the task involves:

- Diagnosing runtime errors, build errors, or failing tests.
- Reproducing an unexpected behavior or intermittent failure.
- Identifying the root cause of a regression.

## Do not read when

Do not read this file when the task involves:

- Implementing a known change with no unresolved failure.
- Refactoring code that already behaves as expected.

## Affected paths

- `src/...`
- `tests/...`
- `logs/...`

## Rules

- Reproduce the failure with the smallest reliable command or scenario.
- Record the observed result separately from hypotheses.
- Trace inputs, state changes, boundaries, and outputs around the failure.
- Change one relevant variable at a time while isolating the cause.
- Fix the root cause rather than suppressing the visible symptom.
- Add a regression test when the failure can be reproduced automatically.

## Validation

Before finishing, check:

- The original failure no longer reproduces.
- The explanation accounts for the observed evidence.
- Relevant existing behavior still passes validation.
- Any temporary diagnostics or generated artifacts were removed.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
