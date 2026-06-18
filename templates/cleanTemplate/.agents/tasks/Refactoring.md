# Refactoring.md

## Read when

Read this file when the task involves:

- Improving code structure without intentionally changing behavior.
- Removing duplication or simplifying an existing implementation.
- Renaming, moving, or reorganizing internal code.

## Do not read when

Do not read this file when the task involves:

- Adding new behavior or changing a public contract.
- Fixing an unresolved defect whose cause is not yet understood.

## Affected paths

- `src/...`
- `tests/...`

## Rules

- Establish the current behavior and relevant test coverage before editing.
- Keep refactoring steps small and independently verifiable.
- Preserve public interfaces and observable behavior.
- Reuse existing abstractions before introducing new ones.
- Avoid combining broad cleanup with unrelated feature work.
- Update paths and documentation when files or symbols move.

## Validation

Before finishing, check:

- Relevant tests pass before and after the refactoring.
- Public behavior and contracts are unchanged.
- The resulting structure is simpler for a concrete reason.
- No dead code, stale imports, or obsolete references remain.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
