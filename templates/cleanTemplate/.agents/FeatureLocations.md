# FeatureLocations.md

## Read when

Read this file when the task involves:

- Locating the source, tests, configuration, or documentation for a feature.
- Determining which project areas a requested change may affect.
- Adding or updating the repository feature map.

## Do not read when

Do not read this file when the task involves:

- Work outside this repository.
- A path already identified by a more specific, verified instruction.

## Affected paths

- `<replace-with-feature-source-path>`
- `<replace-with-feature-test-path>`

## Rules

- Keep this file as an index, not as a detailed architecture document.
- Add only features and paths that exist in the repository.
- Use repository-relative paths.
- Include tests, configuration, and documentation paths when they are important to the feature.
- Remove entries when their paths or features no longer exist.

## Feature map

| Feature or area | Source paths | Test paths | Other relevant paths |
| --- | --- | --- | --- |
| <!-- Add verified entries here. --> |  |  |  |

## Validation

Before finishing, check:

- Every listed path exists or is clearly marked as planned.
- Feature names match terminology used by the codebase.
- Entries are concise and point to the most useful starting locations.
- Changes that move features also update this map.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
