# Frontend.md

## Read when

Read this file when the task involves:

- User-facing behavior, presentation, navigation, or interaction.
- Client-side state or integration with a backend contract.
- Accessibility, responsiveness, or visible error handling.

## Do not read when

Do not read this file when the task involves:

- Backend behavior with no user-facing or client contract impact.
- Infrastructure-only or documentation-only work.

## Affected paths

- `src/...`
- `tests/...`
- `assets/...`

## Rules

- Replace these defaults with verified frontend paths and conventions.
- Reuse existing components, interaction patterns, and visual tokens.
- Preserve accessibility and keyboard behavior where applicable.
- Represent loading, empty, success, and failure states when the feature requires them.
- Keep client assumptions aligned with verified external contracts.

## Validation

Before finishing, check:

- The main interaction and relevant states behave as intended.
- Accessibility and responsive behavior were not regressed.
- External contract changes are reflected in both implementation and tests.
- Relevant frontend checks pass.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
