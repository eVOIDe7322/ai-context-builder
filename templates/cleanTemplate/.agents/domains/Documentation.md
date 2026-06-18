# Documentation.md

## Read when

Read this file when the task involves:

- Creating or updating user, contributor, operational, or API documentation.
- Changing behavior, commands, paths, or configuration that existing docs describe.
- Reviewing documentation for accuracy and discoverability.

## Do not read when

Do not read this file when the task involves:

- Internal code changes that do not affect documented behavior.
- Temporary investigation notes that should not become project documentation.

## Affected paths

- `README.md`
- `docs/...`
- `.agents/...`

## Rules

- Write for the audience that must perform the documented task.
- Use commands, paths, and names verified in the repository.
- Put information in the nearest relevant document and avoid duplication.
- Prefer short executable examples over abstract descriptions.
- Update or remove stale instructions when behavior changes.

## Validation

Before finishing, check:

- Examples and commands match the current repository.
- Links and referenced paths resolve.
- Prerequisites and expected outcomes are explicit.
- The same rule is not maintained in multiple conflicting locations.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
