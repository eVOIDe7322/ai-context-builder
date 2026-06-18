# Backend.md

## Read when

Read this file when the task involves:

- Server-side behavior, data processing, or service boundaries.
- Request handling, background work, or integration logic.
- Backend contracts consumed by another project area.

## Do not read when

Do not read this file when the task involves:

- Client-side presentation with no backend contract change.
- Infrastructure-only or documentation-only work.

## Affected paths

- `src/...`
- `tests/...`

## Rules

- Replace these defaults with verified backend paths and conventions.
- Preserve input, output, error, and compatibility contracts unless a change is requested.
- Validate data at the boundary used by the existing codebase.
- Keep business behavior separate from transport or integration details when the repository does so.
- Follow existing patterns for state changes, failures, and observability.

## Validation

Before finishing, check:

- Inputs, outputs, errors, and edge cases match the intended contract.
- State changes are consistent and tested.
- Affected consumers remain compatible or were intentionally updated.
- Relevant backend checks pass.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
