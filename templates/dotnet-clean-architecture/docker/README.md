# Docker

O `Dockerfile` usa build multi-stage e o `docker-compose.yml` sobe a API com
PostgreSQL.

```bash
docker compose up --build
```

A API fica disponível em `http://localhost:8080` e o health check em
`http://localhost:8080/health`.

As credenciais do compose são apenas para desenvolvimento local. Use secrets no
ambiente de deploy.
