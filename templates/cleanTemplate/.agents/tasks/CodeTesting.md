# CodeTesting.md

## Read when

Read this file when the task involves:

- Adding, changing, fixing, or reviewing tests.
- Defining test coverage for new or changed behavior.
- Investigating unreliable or insufficient validation.

## Do not read when

Do not read this file when the task involves:

- Documentation changes with no executable behavior.
- Review or implementation work that cannot affect tests.

## Affected paths

- `tests/...`
- `src/...`

## Rules

- Follow the existing test organization, naming, and fixture patterns.
- Test observable behavior rather than implementation details when practical.
- Cover the main path, meaningful edge cases, and confirmed failure modes.
- Keep tests deterministic and independent of execution order.
- Reuse existing test helpers before adding new infrastructure.
- Do not weaken assertions merely to make a failing test pass.

## Validation

Before finishing, check:

- New or changed behavior has proportionate coverage.
- The relevant test command passes.
- Failure messages make the expected behavior clear.
- Tests fail for the intended reason when the behavior is broken.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
