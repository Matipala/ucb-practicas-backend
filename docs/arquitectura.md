# Arquitectura y decisiones técnicas

Documento vivo. Cada decisión relevante se registra como ADR (Architecture
Decision Record) para poder justificarla en la memoria del proyecto.

## 1. Estilo arquitectónico: monolito modular

Una **única aplicación backend** desplegable, dividida internamente en módulos
con límites explícitos. No se usan microservicios: el volumen, el equipo y el
plazo del proyecto no los justifican, y añadirían complejidad operativa
(comunicación distribuida, consistencia eventual, despliegues múltiples).

Reglas de convivencia entre módulos:

1. Cada módulo tiene su propio proyecto (`UCB.Practicas.<Modulo>`).
2. Un módulo solo puede depender de `UCB.Practicas.Shared`.
3. La comunicación entre módulos se hace mediante **interfaces de aplicación**
   expuestas por el módulo proveedor; nunca por acceso directo a sus tablas.
4. El host (`UCB.Practicas.Api`) es el único que conoce a todos los módulos y
   los compone.

```text
                 ┌──────────────────────────────┐
                 │        UCB.Practicas.Api     │  host / composición
                 └───────────────┬──────────────┘
                                 │ AddXxxModule()
   ┌─────────────┬───────────────┼───────────────┬─────────────┐
   │  Identity   │    Careers    │  Internships  │  Analytics  │  …
   └──────┬──────┴───────┬───────┴───────┬───────┴──────┬──────┘
          └──────────────┴───────────────┴──────────────┘
                                 │
                    ┌────────────▼────────────┐
                    │   UCB.Practicas.Shared  │
                    └─────────────────────────┘
```

Dentro de cada módulo:

| Capa | Responsabilidad |
|---|---|
| `Domain` | Entidades, value objects, reglas e invariantes del negocio. |
| `Application` | Casos de uso, DTOs, validaciones, interfaces de persistencia. |
| `Infrastructure` | EF Core, repositorios, servicios externos, configuración. |

La dirección de dependencias es siempre hacia adentro:
`Infrastructure → Application → Domain`.

## 2. Organización de la base de datos

Un **único `DbContext`** y una **única base de datos**, pero con un
**schema PostgreSQL por módulo** (`identity`, `users`, `careers`, …).

- Se obtiene separación lógica y trazabilidad sin transacciones distribuidas.
- Una sola migración por versión del esquema, más simple de operar y de
  defender académicamente.
- Las tablas se nombran y mapean desde el módulo dueño; los demás módulos
  consultan mediante interfaces, no con SQL cruzado.

**Implementación:** `UCB.Practicas.Infrastructure` contiene el `AppDbContext`,
los mapeos EF (`Persistence/Configurations`) y las migraciones. La API solo lo
referencia para registrarlo en el contenedor de dependencias. Las entidades
viven en el `Domain` de cada módulo y no se referencian entre sí: las relaciones
cruzadas usan identificadores y se materializan en las configuraciones EF.

**Concurrencia:** todas las tablas usan `xmin` como token optimista mediante un
shadow property `uint` marcado con `IsRowVersion()`; no se crea una columna
extra.

## 3. Decisiones (ADR)

### ADR-001 — .NET 10 LTS en lugar de .NET 8

**Contexto:** el alcance definía .NET 8, pero su soporte terminó el 10/11/2026
(.NET 9 STS terminó el 12/05/2026).
**Decisión:** usar .NET 10 LTS (soporte hasta 14/11/2028), anclado en
`global.json`.
**Consecuencia:** se documenta la actualización en la memoria del proyecto. El
código sigue las APIs estables de ASP.NET Core y EF Core 10.

### ADR-002 — Monolito modular con proyectos por módulo

**Decisión:** un proyecto por módulo en lugar de carpetas dentro de un único
proyecto. El compilador impide dependencias no deseadas.
**Consecuencia:** más proyectos en la solución, pero límites verificables.

### ADR-003 — API REST versionada

**Decisión:** rutas bajo `/api/v1/...`, JSON con enums serializados como texto,
errores según el estándar `ProblemDetails` (RFC 9457).
**Motivo:** contratos estables, mensajes de error uniformes y buen soporte en
Angular.

### ADR-004 — Autenticación con JWT y refresh token

**Decisión:** access token de vida corta (15 minutos) + refresh token rotativo
(7 días) almacenado en una cookie `HttpOnly`; contraseñas con `PasswordHasher`
de ASP.NET Core Identity (PBKDF2).
**Motivo:** no inventar criptografía, permitir revocación y sesiones seguras.
**Detalle:** solo se persiste el hash SHA-256 del refresh token. Si se presenta
un token ya rotado, se interpreta como robo y se revocan todas las sesiones del
usuario. El access token vive en memoria del frontend, no en `localStorage`.

### ADR-005 — Autorización por rol **y por alcance**

**Decisión:** dos capas.
1. Política por rol (`Administrador`, `DocenteEncargado`, `DirectorCarrera`,
   `Estudiante`, `TutorEmpresarial`).
2. Autorización basada en recursos: se valida carrera, pertenencia del
   estudiante, docente asignado o tutor asignado a la práctica concreta.

**Motivo:** un docente de una carrera no puede ver otra; un tutor solo ve sus
prácticas. No basta con ocultar opciones en Angular.

**Modelo de roles:** `UsuarioRol` incluye `CarreraId` opcional.
`NULL` = rol global (Administrador); con valor = rol acotado a esa carrera.
Así un usuario puede ser Docente en una carrera y Director en otra.

### ADR-006 — Documentos fuera de la base de datos

**Decisión:** archivos en almacenamiento local (volumen) detrás de
`IFileStorage`, con metadatos en PostgreSQL (ruta, MIME, tamaño, hash, versión).
**Motivo:** PostgreSQL no es un sistema de archivos; la abstracción permite
migrar a S3/MinIO sin tocar el dominio.

### ADR-007 — Angular standalone + Material

**Decisión:** componentes standalone, `signals`, rutas lazy por módulo,
interceptor HTTP único y Angular Material como sistema de componentes.
**Motivo:** accesibilidad, coherencia visual y menos código propio de UI.

### ADR-008 — Correo institucional

**Decisión:** en esta etapa se valida únicamente el dominio `@ucb.edu.bo` al
registrar usuarios. No se implementa verificación por correo.
**Consecuencia:** el alta de usuarios queda restringida al Administrador.

### ADR-009 — Idioma del código

**Decisión:** identificadores, nombres de clases y rutas en inglés; textos de
interfaz, mensajes de error y documentación en español.
**Motivo:** convención del ecosistema y consistencia con librerías.

### ADR-010 — Claims de rol con alcance por carrera

**Decisión:** además del claim estándar `role`, el token incluye
`career_role` con formato `ROL:careerId` y `career` con cada carrera vinculada.
**Motivo:** `[Authorize(Roles=...)]` resuelve capacidades, pero no dice en qué
carrera. Los endpoints usan `HasRoleInCareer`/`CanAccessCareer` para el alcance
y así un docente de una carrera no puede operar sobre otra.

### ADR-011 — Seguridad cerrada por defecto

**Decisión:** política de autorización de respaldo que exige autenticación en
todos los endpoints; lo público se marca explícitamente con `[AllowAnonymous]`.
El login tiene rate limiting por IP (20 intentos por minuto).
**Motivo:** un endpoint nuevo queda protegido aunque se olvide el atributo.

### ADR-012 — Configuración versionada e inmutable

**Decisión:** la configuración de una carrera se versiona por periodo
académico. Puede existir una versión vigente y un borrador; al activar el
borrador, la versión anterior se archiva. Una configuración vigente no se
edita: se crea una versión nueva. Los requisitos y criterios pertenecen a la
versión, no a la carrera.

**Motivo:** dos prácticas del mismo periodo deben regirse por las mismas
condiciones, y el historial no puede cambiar retroactivamente cuando la carrera
actualiza sus requisitos. La analítica por periodo necesita esa estabilidad.

## 4. Modelo de permisos (resumen)

| Rol | Alcance de datos |
|---|---|
| Administrador | Global: usuarios, roles, carreras. Sin operación de prácticas. |
| Docente encargado | Prácticas y configuración de **sus** carreras. |
| Director de carrera | Solo lectura de prácticas, indicadores y reportes de **sus** carreras. |
| Estudiante | Solo sus propias prácticas y documentos. |
| Tutor empresarial | Solo las prácticas que tiene asignadas. |

El backend es la fuente de verdad; el frontend solo refleja lo permitido.

## 5. Convenciones de la API

- Recurso en plural y en inglés: `/api/v1/internships`, `/api/v1/careers`.
- Paginación: `?page=1&pageSize=20`, respuesta con `PagedResult<T>`.
- Fechas en ISO 8601 UTC; la interfaz las muestra en `America/La_Paz`.
- Errores de validación: `400` + `ProblemDetails` con detalle por campo.
- `401` sin token válido, `403` autenticado sin permiso, `404` recurso
  inexistente o **fuera del alcance del usuario** (no se filtra su existencia).
