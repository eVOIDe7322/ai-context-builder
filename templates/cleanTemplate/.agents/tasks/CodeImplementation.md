# CodeImplementation.md

## Read when

Read this file when the task involves:

- Adding or changing application behavior.
- Implementing a feature, fix, integration point, or internal API.
- Modifying source code and its associated tests.

## Do not read when

Do not read this file when the task involves:

- Review-only work with no requested edits.
- Documentation-only changes.
- Refactoring that must preserve behavior exactly.

## Affected paths

- `src/...`
- `tests/...`

## Rules

- Inspect neighboring implementations and reuse established patterns.
- Keep the change scoped to the requested behavior.
- Preserve existing public contracts unless the request requires a change.
- Handle errors at the boundary where the repository normally handles them.
- Add or update tests for observable behavior changes.
- Avoid unrelated cleanup in the same change.

## Validation

Before finishing, check:

- The implementation matches the requested behavior and edge cases.
- Existing callers and contracts remain valid or were intentionally updated.
- Relevant tests and repository checks pass.
- The diff contains no unrelated changes.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
