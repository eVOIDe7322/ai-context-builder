# Arquitetura

## Dependências

```text
Api ───────────────► Application ◄──────────── Infrastructure
 │                         │                         │
 └─────────────────────────┼─────────────────────────┘
                           ▼
                         Domain

Application ─────────► Shared building blocks
Infrastructure ──────► Shared building blocks
Api ─────────────────► Shared building blocks
```

`Domain` não depende de nenhum outro projeto. `Application` depende apenas de
`Domain` e dos building blocks compartilhados. `Infrastructure` implementa os
contratos definidos em `Application`. `Api` é a composition root.

Os testes em `ArchitectureTests` verificam essas fronteiras.

## CQRS simples

Commands alteram estado e queries retornam modelos de leitura. Os handlers são
registrados diretamente no container:

```csharp
ICommandHandler<CreateOcorrenciaCommand, int>
IQueryHandler<GetOcorrenciasQuery, PagedResult<OcorrenciaListItemDto>>
```

Não há mediator, pipeline ou reflection por padrão. Adicione essas peças apenas
quando cross-cutting behaviors repetidos justificarem o custo.

## Quando usar repository

Use repository para:

- carregar e persistir aggregates;
- encapsular uma query EF reutilizável e relevante para o domínio da aplicação;
- esconder detalhes de persistência de um caso de uso.

Não crie `IGenericRepository<T>` para espelhar `DbSet<T>`. Para queries
especializadas, prefira uma interface orientada ao caso de uso, como
`IOcorrenciaReportQuery`.

## EF Core e Dapper

EF Core é o caminho padrão para commands e queries comuns. Dapper é usado quando
SQL explícito melhora uma agregação, relatório ou join pesado. O exemplo
`OcorrenciaReportQuery` usa `NpgsqlDataSource`, portanto continua usando pooling
de conexão; a conexão é aberta somente durante a query e devolvida ao pool ao
ser descartada.

Não use Dapper como segunda camada genérica de repository.

## Paginação

Os contratos estão no projeto `Shared`; as extensões que dependem de EF Core
ficam em `Infrastructure`.

### `PagedResult<T>`

Use quando a interface precisa de:

- `totalItems`;
- `totalPages`;
- “Página 1 de 10”;
- navegação administrativa por páginas.

Esse modelo executa `COUNT` e depois busca a página. As operações não usam
transaction. Em listas mutáveis, o total pode variar entre os dois comandos;
essa consistência eventual é normalmente correta para paginação de leitura.

### `SliceResult<T>`

Use quando não precisa do total exato:

- scroll infinito;
- feed;
- chat;
- notificações;
- listas muito grandes.

A extensão busca `pageSize + 1` para calcular `HasNextPage`. O exemplo de
comentários usa `beforeId` como cursor antes de chamar a extensão.

### Regras obrigatórias

- aplique `AsNoTracking()` em leitura;
- filtre e ordene antes de paginar;
- use ordenação estável, com desempate por chave única;
- projete para DTO com `Select` antes de paginar;
- não use `Include` para montar list DTOs;
- limite `pageSize` por endpoint;
- passe `CancellationToken`;
- não abra conexão manual nem crie transaction para paginação EF;
- não calcule tamanho da página por KB a cada request.

Perfis incluídos:

| Perfil | Padrão | Máximo | Uso |
|---|---:|---:|---|
| `Default` | 20 | 100 | endpoints comuns |
| `Light` | 50 | 200 | DTOs pequenos |
| `Heavy` | 10 | 50 | joins ou payloads maiores |
| `Mobile` | 20 | 50 | consumidores mobile |

Offset pagination (`Page`/`PageSize`) é simples e adequada para áreas
administrativas. Para feeds com alta taxa de escrita, prefira cursor/keyset,
como o exemplo `beforeId`.
