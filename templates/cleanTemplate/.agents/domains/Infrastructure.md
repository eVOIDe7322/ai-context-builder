# Infrastructure.md

## Read when

Read this file when the task involves:

- Build, delivery, deployment, runtime configuration, or operational automation.
- Environment-dependent behavior or external service boundaries.
- Scripts and configuration used to run or distribute the project.

## Do not read when

Do not read this file when the task involves:

- Application behavior with no infrastructure or configuration impact.
- Local code organization unrelated to runtime or delivery.

## Affected paths

- `infrastructure/...`
- `config/...`
- `scripts/...`

## Rules

- Discover the repository's actual infrastructure paths and commands before editing.
- Keep environment-specific values outside source code when the project supports configuration.
- Preserve safe defaults and existing compatibility requirements.
- Avoid embedding secrets, credentials, or machine-specific paths.
- Update operational documentation when commands or configuration change.

## Validation

Before finishing, check:

- Configuration is valid for the affected environments.
- Referenced scripts and commands exist and run as documented.
- No secret or local-only value was added.
- Failure and rollback behavior were considered where relevant.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
