# API

Base URL local: `http://localhost:8080`.

## Ocorrências paginadas

```http
GET /api/ocorrencias?page=1&pageSize=20&status=Aberta&search=exemplo
```

Usa `PaginationProfiles.Default`.

```json
{
  "page": 1,
  "pageSize": 20,
  "totalItems": 1,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false,
  "items": [
    {
      "id": 1,
      "titulo": "Exemplo de ocorrência",
      "status": "Aberta",
      "criadoEm": "2026-01-01T12:00:00Z"
    }
  ]
}
```

`page < 1` vira `1`. `pageSize` inválido usa o padrão do endpoint e valores
acima do máximo são limitados.

## Criar ocorrência

```http
POST /api/ocorrencias
Content-Type: application/json

{
  "titulo": "Nova ocorrência"
}
```

## Comentários paginados

```http
GET /api/ocorrencias/1/comentarios?page=1&pageSize=10
```

Usa `PaginationProfiles.Heavy` (`10`, máximo `50`).

## Comentários sem `COUNT`

```http
GET /api/ocorrencias/1/comentarios/slice?pageSize=20&beforeId=150
```

Retorna:

```json
{
  "pageSize": 20,
  "hasNextPage": true,
  "items": []
}
```

O cliente envia o menor `id` recebido como próximo `beforeId`.

## Relatório Dapper

```http
GET /api/ocorrencias/relatorios/resumo-status
```

Executa uma agregação SQL explícita e retorna totais por status.

## Health check

```http
GET /health
```

O health check padrão confirma que o processo responde. Para verificar
dependências externas, adicione checks específicos e defina separadamente
endpoints de liveness e readiness.
