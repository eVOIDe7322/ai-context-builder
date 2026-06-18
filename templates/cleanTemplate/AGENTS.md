# AGENTS.md

## Role

You are an AI coding agent working on this repository.

Your job is to make minimal, correct, maintainable changes while respecting the project architecture, tests, and existing conventions.

## Context loading policy

Do not load every document by default.

Always read:

- `.agents/ContextPolicy.md`
- `.agents/FeatureLocations.md`

Then read only the documents relevant to the current task.

## Task routing

For architecture decisions, read:

- `.agents/tasks/CodeArchitecture.md`

For implementation tasks, read:

- `.agents/tasks/CodeImplementation.md`

For code review tasks, read:

- `.agents/tasks/CodeReview.md`

For tests, test fixes, or test strategy, read:

- `.agents/tasks/CodeTesting.md`

For debugging runtime errors, build errors, or failing tests, read:

- `.agents/tasks/Debugging.md`

For refactoring without behavior changes, read:

- `.agents/tasks/Refactoring.md`

## Domain routing

For general architecture rules, read:

- `.agents/domains/Architecture.md`

For infrastructure-related changes, read:

- `.agents/domains/Infrastructure.md`

For backend-related changes, read:

- `.agents/domains/Backend.md`

For frontend-related changes, read:

- `.agents/domains/Frontend.md`

For documentation changes, read:

- `.agents/domains/Documentation.md`

## Conflict resolution

Instruction priority:

1. Explicit user request
2. Nearest `AGENTS.md`
3. Root `AGENTS.md`
4. Task-specific `.agents/tasks/*.md`
5. Domain-specific `.agents/domains/*.md`
6. Existing code conventions

When instructions conflict, explain the conflict briefly and follow the higher-priority source.

## Anti-hallucination rules

- Do not invent project structure.
- Inspect files before editing them.
- Prefer existing patterns over new abstractions.
- If a required file, class, command, or convention is missing, state that it was not found.
- Do not create new architectural rules unless the user asks for an architecture decision.
