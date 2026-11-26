# UCB Prácticas — Backend

Backend de la **Plataforma web multicarrera para la gestión, seguimiento y
evaluación de las prácticas preprofesionales** de la Universidad Católica
Boliviana «San Pablo», Sede Santa Cruz.

Este repositorio contiene **solo el backend**. El frontend Angular vive en un
repositorio independiente (`ucb-practicas-frontend`).

## Stack

| Capa | Tecnología |
|---|---|
| Backend | ASP.NET Core (.NET 10 LTS) — monolito modular |
| Base de datos | PostgreSQL 16 |
| ORM | EF Core (a partir de la etapa 1) |
| API | REST / JSON, versionada en `/api/v1` |
| Infraestructura local | Docker Compose (PostgreSQL + Adminer) |

> **Nota de alcance:** el documento del proyecto define .NET 8. Se actualizó a
> .NET 10 LTS porque .NET 8 finalizó su soporte el 10/11/2026 y .NET 9 el
> 12/05/2026. Ver `docs/arquitectura.md` (ADR-001).

## Estructura

```text
ucb-practicas-backend/
├── PlataformaMulticarrera.sln
├── global.json                     # SDK 10.0.202
├── Directory.Build.props
├── docker-compose.yml              # PostgreSQL 16 + Adminer
├── .env.example
├── database/                       # Scripts y documentación del esquema
├── docs/
│   ├── arquitectura.md             # ADRs y reglas de diseño
│   └── api-contrato.md             # Contrato que consume el frontend
└── src/
    ├── UCB.Practicas.Api/          # Host: composición, middleware, Swagger
    ├── UCB.Practicas.Shared/       # Result<T>, PagedResult<T>
    └── Modules/                    # 10 módulos del monolito
        ├── Identity/
        ├── Users/
        ├── Careers/
        ├── CareerConfig/
        ├── Companies/
        ├── Internships/
        ├── Documents/
        ├── Monitoring/
        ├── Evaluation/
        └── Analytics/
```

Cada módulo expone `XxxModule.AddXxxModule()` y organiza su código en
`Domain/`, `Application/` e `Infrastructure/`. La API es el único proyecto que
conoce a todos los módulos.

## Requisitos

- Docker Desktop
- .NET SDK 10 (ver `global.json`)

## Puesta en marcha

```bash
# 1. Variables de entorno (opcional; hay valores por defecto de desarrollo)
cp .env.example .env

# 2. PostgreSQL + Adminer
docker compose up -d

# 3. API
dotnet run --project src/UCB.Practicas.Api
```

| Servicio | URL |
|---|---|
| API | http://localhost:5080 |
| Swagger UI | http://localhost:5080/swagger |
| Health check | http://localhost:5080/health |
| Adminer | http://localhost:8081 (sistema: PostgreSQL, servidor: `postgres`) |
| PostgreSQL | `localhost:5433` — BD `ucb_practicas`, usuario `ucb_app` |

Credenciales locales de desarrollo: ver `.env.example` y
`src/UCB.Practicas.Api/appsettings.Development.json`. **Nunca** usar estas
credenciales fuera del entorno local.

## Comandos

```bash
dotnet build
dotnet test
docker compose ps
docker compose logs -f postgres
docker compose down          # conserva datos
docker compose down -v       # borra datos locales
```

## Estado del avance

**Etapa 0 — base ejecutable (completada):** solución con 10 módulos,
PostgreSQL en Docker, Swagger, CORS, manejo de errores y `/health`.

**Siguiente:** modelo de datos y migración inicial (etapa 1).

## Documentación

- [Arquitectura y decisiones](docs/arquitectura.md)
- [Contrato de la API](docs/api-contrato.md)
- Modelo de datos (se incorpora en la etapa 1)

## Alcance

El proyecto contempla **analítica de datos descriptiva**, no inteligencia
artificial ni modelos predictivos.
