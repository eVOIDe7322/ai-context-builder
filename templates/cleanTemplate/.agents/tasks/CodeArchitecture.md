# CodeArchitecture.md

## Read when

Read this file when the task involves:

- Defining or changing module boundaries, dependencies, or public interfaces.
- Evaluating architectural alternatives or cross-cutting behavior.
- Recording a decision that affects multiple features or layers.

## Do not read when

Do not read this file when the task involves:

- A small implementation that follows an established local pattern.
- Formatting, copy changes, or isolated test maintenance.

## Affected paths

- `src/...`
- `.agents/domains/...`
- `docs/...`

## Rules

- Inspect the current dependency direction and existing boundaries before proposing changes.
- Prefer the smallest design that satisfies the confirmed requirements.
- State constraints, tradeoffs, and migration impact for significant decisions.
- Preserve public behavior unless the requested decision explicitly changes it.
- Do not introduce a new layer, abstraction, or pattern without a concrete need.
- Keep architecture guidance aligned with code that actually exists.

## Validation

Before finishing, check:

- The decision addresses the stated problem and constraints.
- Dependency direction and ownership remain clear.
- Affected callers, tests, configuration, and documentation were considered.
- The result can be implemented and validated incrementally.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
