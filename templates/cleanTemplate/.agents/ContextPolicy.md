# ContextPolicy.md

## Read when

Read this file when the task involves:

- Any change, review, investigation, or documentation work in this repository.
- Choosing which task-specific or domain-specific context files to load.
- Resolving overlap or conflicts between context documents.

## Do not read when

Do not read this file when the task involves:

- Work that does not use or inspect this repository.
- A higher-priority instruction explicitly replaces this context-loading policy.

## Affected paths

- `AGENTS.md`
- `.agents/**/*.md`

## Rules

- Start with `AGENTS.md`, this file, and `.agents/FeatureLocations.md`.
- Classify the request by task type, then load only the matching file from `.agents/tasks/`.
- Load a file from `.agents/domains/` only when the affected code belongs to that domain.
- Load more than one task or domain file only when the request genuinely crosses those boundaries.
- Search for a nearer `AGENTS.md` before editing files in a nested directory.
- Treat repository files and executable commands as stronger evidence than examples in context documents.
- Stop loading context when the selected files are sufficient to perform and validate the task.

## Validation

Before finishing, check:

- The selected context files match the actual task and affected paths.
- No relevant nearer `AGENTS.md` was ignored.
- Conflicting instructions were identified and resolved by priority.
- Unrelated context did not introduce unnecessary changes.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
