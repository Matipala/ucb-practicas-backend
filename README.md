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
| ORM | EF Core 10 + Npgsql |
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
│   ├── api-contrato.md             # Contrato que consume el frontend
│   └── modelo-datos.md             # Entidades, relaciones e integridad
└── src/
    ├── UCB.Practicas.Api/          # Host: composición, middleware, Swagger
    ├── UCB.Practicas.Infrastructure/  # DbContext, mapeos EF, migraciones y seed
    ├── UCB.Practicas.Shared/       # Result<T>, PagedResult<T>, EntityBase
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
conoce a todos los módulos; `UCB.Practicas.Infrastructure` es el único que
conoce la persistencia.

## Requisitos

- Docker Desktop
- .NET SDK 10 (ver `global.json`)

## Puesta en marcha

```bash
# 1. Variables de entorno (opcional; hay valores por defecto de desarrollo)
cp .env.example .env

# 2. Secreto JWT (obligatorio; no se versiona)
dotnet user-secrets init --project src/UCB.Practicas.Api
dotnet user-secrets set "Jwt:Secret" "$(openssl rand -base64 48)" \
  --project src/UCB.Practicas.Api

# 3. PostgreSQL + Adminer
docker compose up -d

# 4. API (en Development aplica migraciones y seed automáticamente)
dotnet run --project src/UCB.Practicas.Api
```

El secreto JWT también puede definirse con la variable de entorno
`Jwt__Secret` (mínimo 32 bytes). Sin él, la API no arranca.

### Usuarios de demostración (solo desarrollo)

| Perfil | Correo | Contraseña |
|---|---|---|
| Administrador | `admin@ucb.edu.bo` | `UcbAdmin2026!` |
| Docente encargado | `docente@ucb.edu.bo` | `Demo2026!` |
| Director de carrera | `director@ucb.edu.bo` | `Demo2026!` |
| Estudiante | `estudiante@ucb.edu.bo` | `Demo2026!` |
| Docente encargado (ING-CIV) | `docente.civ@ucb.edu.bo` | `Demo2026!` |
| Estudiante (ING-CIV) | `estudiante.civ@ucb.edu.bo` | `Demo2026!` |
| Tutor empresarial | `tutor@empresa-demo.com` | `Demo2026!` |

El tutor usa un correo externo: la restricción `@ucb.edu.bo` aplica solo a
cuentas institucionales. El seed se controla con `Seed:DemoData` en
`appsettings.Development.json` y **no se ejecuta en producción**.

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

## Autenticación

| Método | Ruta | Descripción |
|---|---|---|
| `POST` | `/api/v1/auth/login` | Valida credenciales; devuelve el access token y fija la cookie de refresh. |
| `POST` | `/api/v1/auth/refresh` | Rota la cookie de refresh y devuelve un nuevo access token. |
| `POST` | `/api/v1/auth/logout` | Revoca la sesión y elimina las cookies. |
| `GET` | `/api/v1/auth/me` | Devuelve el usuario autenticado y sus roles por carrera. |

- **Access token:** JWT de 15 minutos, se mantiene en memoria en el frontend.
- **Refresh token:** 7 días, en cookie `HttpOnly`, `SameSite=Lax`, rotativo.
- **Reutilización de un refresh ya usado:** se revocan todas las sesiones del usuario.
- **Autorización cerrada por defecto:** todo endpoint exige autenticación salvo
  `[AllowAnonymous]`.
- **Límite de intentos:** 20 inicios de sesión por minuto por IP.

## Administración

| Método | Ruta | Permiso |
|---|---|---|
| `GET` | `/api/v1/careers` | Autenticado; el administrador ve todas, el resto solo las suyas |
| `GET` | `/api/v1/careers/{id}` | Autenticado, con alcance por carrera |
| `POST` / `PUT` | `/api/v1/careers` | Solo administrador |
| `GET` | `/api/v1/academic-periods` | Autenticado |
| `POST` / `PUT` | `/api/v1/academic-periods` | Solo administrador |
| `GET` | `/api/v1/users` | Solo administrador (búsqueda, rol, carrera, estado) |
| `POST` / `PUT` | `/api/v1/users` | Solo administrador |
| `GET` | `/api/v1/roles` | Solo administrador |
| `GET` | `/api/v1/profile` | Autenticado (perfil propio) |
| `POST` | `/api/v1/profile/change-password` | Autenticado |

## Configuración multicarrera

| Método | Ruta | Permiso |
|---|---|---|
| `GET` | `/api/v1/career-configurations?careerId&academicPeriodId` | Docente o director de la carrera (el administrador puede consultar) |
| `GET` | `/api/v1/career-configurations/{id}` | Igual que el listado |
| `POST` | `/api/v1/career-configurations` | Solo docente encargado de la carrera |
| `PUT` | `/api/v1/career-configurations/{id}` | Solo docente, y solo si está en borrador |
| `POST` | `/api/v1/career-configurations/{id}/activate` | Solo docente, y solo si está en borrador |

Reglas del versionado:

- Cada configuración pertenece a una carrera y un periodo académico.
- Puede existir **una versión vigente y un borrador** por carrera y periodo.
- Un borrador se edita y luego se activa; la versión vigente anterior pasa a
  archivada.
- Una configuración vigente **no se edita**: se crea una versión nueva.
- No se configura un periodo cerrado.
- Los requisitos incluyen formatos y tamaño máximo; los criterios se dividen en
  ámbito empresarial y académico.

## Empresas y tutores

| Método | Ruta | Permiso |
|---|---|---|
| `GET` | `/api/v1/companies?search&isActive` | Autenticado; los no administradores solo ven activas |
| `GET` | `/api/v1/companies/{id}` | Autenticado, con la misma restricción |
| `POST` / `PUT` | `/api/v1/companies` | Solo administrador |
| `GET` | `/api/v1/companies/{id}/tutors` | Autenticado |
| `POST` | `/api/v1/companies/{id}/tutors` | Solo administrador (vincula o reactiva) |
| `PUT` | `/api/v1/companies/{id}/tutors/{tutorId}` | Solo administrador |

Reglas aplicadas:

- El NIT es único.
- Solo se vincula un usuario con rol **Tutor empresarial** y cuenta activa.
- Un tutor puede colaborar con varias empresas, pero no repetirse en la misma.
- La desvinculación es lógica (`isActive = false`); se conserva el historial.
- Los listados para estudiantes y docentes muestran únicamente empresas activas.

## Prácticas

| Método | Ruta | Permiso |
|---|---|---|
| `GET` | `/api/v1/practices?search&status&careerId&academicPeriodId` | Autenticado, con alcance por rol |
| `GET` | `/api/v1/practices/{id}` | Dueño, docente/director de la carrera, tutor asignado o administrador |
| `POST` | `/api/v1/practices` | Solo estudiante, para sus carreras |
| `POST` | `/api/v1/practices/{id}/tutor` | Docente encargado de la carrera |
| `POST` | `/api/v1/practices/{id}/approve` | Docente encargado de la carrera |
| `POST` | `/api/v1/practices/{id}/reject` | Docente encargado de la carrera |

Reglas aplicadas:

- El estudiante debe estar inscrito en la carrera y existir una configuración
  vigente para la carrera y el periodo.
- Las horas requeridas se copian de la configuración en el momento del registro.
- La empresa debe estar activa y el tutor, si se indica, pertenecer a ella.
- La fecha de inicio no puede ser anterior a hoy y el fin debe ser posterior.
- El estudiante solo ve sus prácticas; el docente y el director, las de sus
  carreras; el tutor, solo las que tiene asignadas.
- El docente puede asignar tutor mientras la práctica esté registrada o en curso.
- La aprobación pasa la práctica de `Registered` a `InProgress` y registra al
  docente que la aprobó; el rechazo la deja en `Rejected`.

## Base de datos

Un solo `AppDbContext` y un schema PostgreSQL por módulo (`identity`, `users`,
`careers`, `career_config`, `companies`, `internships`, `documents`,
`monitoring`, `evaluation`). Ver `docs/modelo-datos.md`.

```bash
dotnet tool restore        # instala dotnet-ef local
dotnet ef migrations add <Nombre> \
  --project src/UCB.Practicas.Infrastructure \
  --startup-project src/UCB.Practicas.Api \
  --output-dir Persistence/Migrations

dotnet ef database update \
  --project src/UCB.Practicas.Infrastructure \
  --startup-project src/UCB.Practicas.Api
```

## Comandos

```bash
dotnet build
dotnet test
python3 scripts/smoke-test.py   # requiere la API en ejecución y el seed demo
docker compose ps
docker compose logs -f postgres
docker compose down          # conserva datos
docker compose down -v       # borra datos locales
```

## Estado del avance

**Etapa 0 — base ejecutable (completada):** solución con 10 módulos,
PostgreSQL en Docker, Swagger, CORS, manejo de errores y `/health`.

**Etapa 1 — modelo de datos (completada):** 18 tablas en 9 schemas, claves
foráneas compuestas de integridad, migración inicial, roles y administrador
sembrados, y `xmin` como token de concurrencia.

**Etapa 2 — autenticación y autorización (completada):** JWT + refresh rotativo
en cookie HttpOnly, políticas por rol, claims de alcance por carrera, bloqueo
por defecto, rate limiting y frontend con login, guards e interceptor. Seis
pruebas unitarias aprobadas.

**Etapa 3 — usuarios, roles y carreras (completada):** CRUD de carreras y
periodos, alta y edición de usuarios con roles acotados por carrera, validación
de dominio de correo, perfil propio, cambio de contraseña y pantallas Angular
con tablas, filtros y diálogos. Catorce pruebas unitarias aprobadas.

**Etapa 4 — configuración multicarrera (completada):** configuración versionada
por carrera y periodo, requisitos documentales, criterios de evaluación,
activación con archivado de la versión anterior, inmutabilidad tras activar y
pantalla del docente con vista de solo lectura para el director.

**Etapa 5a — empresas y tutores (completada):** CRUD de empresas con NIT único,
vinculación de tutores con rol específico, desactivación lógica y pantalla
administrativa con gestión de tutores por empresa.

**Etapa 5b — prácticas (completada):** registro por el estudiante contra la
configuración vigente, snapshot de horas, consultas con alcance por rol,
asignación de tutor y aprobación/rechazo por el docente encargado.

**Etapa 6 — cierre del 25 % (completada):** seed demo reproducible desde una
base limpia, smoke test de 15 comprobaciones, matriz de pruebas funcionales,
manual de ejecución y guion de demostración.

**El alcance funcional del 25 % está completo y demostrable.**

**Siguiente (segunda etapa):** gestión documental, seguimiento de actividades y
horas, evaluaciones y analítica.

## Documentación

- [Arquitectura y decisiones](docs/arquitectura.md)
- [Contrato de la API](docs/api-contrato.md)
- [Modelo de datos](docs/modelo-datos.md)
- [Manual de ejecución](docs/manual-ejecucion.md)
- [Pruebas funcionales](docs/pruebas-funcionales.md)
- [Guion de demostración](docs/guion-demo.md)

## Alcance

El proyecto contempla **analítica de datos descriptiva**, no inteligencia
artificial ni modelos predictivos.
