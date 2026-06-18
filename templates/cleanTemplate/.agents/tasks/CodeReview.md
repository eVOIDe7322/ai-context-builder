# CodeReview.md

## Read when

Read this file when the task involves:

- Reviewing a diff, change set, branch, or proposed implementation.
- Identifying correctness, security, compatibility, or maintainability risks.
- Checking whether tests adequately cover changed behavior.

## Do not read when

Do not read this file when the task involves:

- Implementing changes without a review request.
- Summarizing code without evaluating its risks.

## Affected paths

- `src/...`
- `tests/...`
- `docs/...`

## Rules

- Prioritize concrete defects and regressions over stylistic preferences.
- Verify findings against the surrounding code and existing contracts.
- Explain the failure mode and the conditions that trigger each finding.
- Reference the smallest relevant path and location.
- Distinguish blocking defects from optional improvements.
- Do not report speculative issues without repository evidence.

## Validation

Before finishing, check:

- Each finding is actionable and tied to changed code.
- Severity reflects real user or system impact.
- Test gaps describe behavior that is currently unverified.
- The review clearly states when no material findings were found.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
