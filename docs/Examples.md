# Exemplos neutros

Os exemplos abaixo demonstram nível de precisão. Os caminhos são ilustrativos e não devem ser copiados sem verificação.

## Bom: regra específica e verificável

```md
# DataExport.md

## Read when

Read this file when the task involves:

- Changing export field names, ordering, or formatting.
- Modifying files under `features/export/`.

## Do not read when

Do not read this file when the task involves:

- Import behavior.
- Presentation changes that do not alter exported data.

## Affected paths

- `features/export/...`
- `tests/export/...`

## Rules

- Preserve existing field names unless the user requests a contract change.
- Keep field ordering consistent with the verified examples in `docs/export/`.
- Update contract tests when output changes intentionally.

## Validation

Before finishing, check:

- Run the repository command that covers export contract tests.
- Compare one generated result with the current documented example.

## Grounding rules

- Do not assume this document is complete.
- Verify names, paths, commands, and conventions in the repository.
- If a referenced file or pattern does not exist, report it instead of inventing it.
- Prefer examples from the codebase over examples from this document.
```

Esse arquivo possui gatilhos claros, escopo limitado, regras observáveis e validação relacionada ao comportamento.

## Ruim: recomendações vagas

```md
# Development.md

- Write clean code.
- Use best practices.
- Add tests when needed.
- Make the application scalable.
- Handle all errors.
```

Problemas:

- não informa quando deve ser lido;
- não delimita caminhos;
- usa critérios subjetivos;
- não identifica contratos ou convenções locais;
- não explica como validar o resultado.

## Bom: mapa de feature conciso

```md
| Feature or area | Source paths | Test paths | Other relevant paths |
| --- | --- | --- | --- |
| Account preferences | `features/preferences/` | `tests/preferences/` | `docs/preferences.md` |
| File export | `features/export/` | `tests/export/` | `docs/export/` |
```

O mapa serve como índice. Regras detalhadas continuam em documentos próprios.

## Ruim: mapa inventado ou excessivo

```md
| Feature | Path | Notes |
| --- | --- | --- |
| Authentication | `src/auth/` | Probably handles login and permissions. |
| Everything else | `src/` | Contains the application. |
```

Problemas:

- “Probably” revela que o caminho não foi verificado;
- a segunda entrada não ajuda a localizar uma feature;
- o mapa mistura suposição e descrição genérica.

## Bom: regra condicionada

```md
- When a public output changes intentionally, update its contract tests and the nearest user-facing example.
```

A regra informa a condição e os artefatos relacionados.

## Ruim: regra absoluta sem evidência

```md
- Every change must update all documentation and all tests.
```

A exigência cria trabalho irrelevante e não define quais documentos ou testes são afetados.

## Bom: instrução de investigação

```md
- Before adding a new handler, inspect sibling handlers in the same verified directory and follow their error boundary.
```

Ela direciona o agente para evidência local sem presumir uma implementação específica.

## Ruim: arquitetura prescrita pelo template

```md
- Every feature must use controllers, services, repositories, events, and a cache.
```

Essa regra impõe uma arquitetura sem provar que ela existe ou que é necessária. O `cleanTemplate` deve permanecer neutro; decisões desse tipo pertencem ao projeto depois de verificadas.
