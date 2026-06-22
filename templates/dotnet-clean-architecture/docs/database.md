# Banco de dados

O template usa PostgreSQL, EF Core e Npgsql.

## Connection string

```json
{
  "ConnectionStrings": {
    "Database": "Host=localhost;Port=5432;Database=clean_architecture;Username=postgres;Password=postgres"
  }
}
```

Em produção, configure por secret ou variável de ambiente:

```bash
ConnectionStrings__Database="Host=...;Database=...;Username=...;Password=..."
```

## Pooling

`NpgsqlDataSource` é singleton e gerencia o pool usado por EF Core e Dapper.
Não mantenha conexões abertas entre requests. A paginação EF usa
`CountAsync`, `Skip`, `Take` e o gerenciamento normal do provider.

## Migrations

Restaure a ferramenta local uma vez:

```bash
dotnet tool restore
```

Criar uma migration:

```bash
dotnet ef migrations add NomeDaMigration \
  --project src/CleanArchitectureTemplate.Infrastructure \
  --startup-project src/CleanArchitectureTemplate.Api \
  --output-dir Persistence/Migrations
```

Aplicar:

```bash
dotnet ef database update \
  --project src/CleanArchitectureTemplate.Infrastructure \
  --startup-project src/CleanArchitectureTemplate.Api
```

O template inclui `InitialCreate`. A aplicação automática é habilitada em
`Development` e deve ser desabilitada em produção quando migrations fizerem
parte do pipeline de deploy.

## Índices

O exemplo inclui:

- índice por `status`;
- índice ordenado por `criado_em` e `id`;
- índice de comentários por `ocorrencia_id`, `criado_em` e `id`.

Revise índices com planos reais (`EXPLAIN ANALYZE`) antes de otimizar. Índice
deve acompanhar filtros e ordenações reais, não apenas propriedades da entidade.

## Dapper

Use SQL parametrizado e `CommandDefinition` com `CancellationToken`. Mapeie
resultados diretamente para DTOs. Dapper não participa do change tracking do EF
Core; transactions compartilhadas só devem ser adicionadas quando uma operação
de negócio realmente exigir atomicidade entre comandos.
