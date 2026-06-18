# Architecture.md

## Read when

Read this file when the task involves:

- Repository-wide structure, boundaries, or dependency direction.
- Shared conventions that affect more than one project area.
- Changes to public interfaces between modules or components.

## Do not read when

Do not read this file when the task involves:

- An isolated change fully governed by an established local pattern.
- Domain details that belong to a more specific context file.

## Affected paths

- `src/...`
- `tests/...`
- `docs/...`

## Rules

- Document the repository's actual boundaries and dependency rules here.
- Keep shared contracts explicit and minimize coupling between areas.
- Prefer existing extension points over parallel abstractions.
- Require repository evidence before declaring a pattern mandatory.
- Place area-specific rules in the corresponding domain document.

## Validation

Before finishing, check:

- Changes respect verified boundaries and dependency direction.
- Shared contracts remain coherent for all affected areas.
- Architecture documentation matches the implemented structure.
- New rules are specific enough to verify in code.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
