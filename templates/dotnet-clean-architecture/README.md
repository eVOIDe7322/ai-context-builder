# Clean Architecture API Template

Template reutilizável para APIs ASP.NET Core com:

- .NET 10 LTS;
- Clean Architecture;
- CQRS simples, sem mediator obrigatório;
- EF Core e PostgreSQL para persistência padrão;
- Dapper para read models e consultas SQL pesadas;
- paginação com total (`PagedResult<T>`) e sem `COUNT` (`SliceResult<T>`);
- testes unitários, de integração e de arquitetura;
- Docker Compose, migration inicial e CI.

## Criar um projeto

Na pasta deste template:

```bash
dotnet new install .
dotnet new clean-cqrs-api -n MinhaEmpresa.Ocorrencias
cd MinhaEmpresa.Ocorrencias
```

O `sourceName` substitui `CleanArchitectureTemplate` no nome da solução, nos
projetos, namespaces e arquivos.

## Executar

Com Docker:

```bash
docker compose up --build
```

Localmente:

```bash
docker compose up database -d
dotnet run --project src/CleanArchitectureTemplate.Api
```

O ambiente `Development` aplica migrations e inclui um registro de exemplo.
Em produção, prefira executar migrations como etapa explícita do deploy e deixe
`DatabaseOptions__ApplyMigrations=false`.

## Validar

```bash
dotnet restore
dotnet tool restore
dotnet build --no-restore
dotnet test --no-build
```

## Estrutura

```text
src/
├── CleanArchitectureTemplate.Api
├── CleanArchitectureTemplate.Application
├── CleanArchitectureTemplate.Domain
├── CleanArchitectureTemplate.Infrastructure
└── CleanArchitectureTemplate.Shared
tests/
├── CleanArchitectureTemplate.UnitTests
├── CleanArchitectureTemplate.IntegrationTests
└── CleanArchitectureTemplate.ArchitectureTests
docs/
├── architecture.md
├── database.md
└── api.md
```

## Decisões principais

- `Domain` não conhece banco, HTTP ou EF Core.
- `Application` contém casos de uso, DTOs e contratos.
- `Infrastructure` implementa EF Core, repositories e queries Dapper.
- `Api` é a composition root e traduz HTTP para commands/queries.
- `Shared` contém apenas building blocks pequenos, como CQRS e paginação.
- Não existe `GenericRepository<T>`. Repository é usado quando encapsula um
  aggregate de escrita ou uma consulta reutilizável com intenção clara.
- Queries Dapper são isoladas atrás de contratos de leitura e não retornam
  entidades de domínio.

Veja [docs/architecture.md](docs/architecture.md),
[docs/database.md](docs/database.md) e [docs/api.md](docs/api.md).
