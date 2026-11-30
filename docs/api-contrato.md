# Contrato de la API

Documento de referencia para el repositorio `ucb-practicas-frontend`. El
backend es el dueño del contrato; el frontend lo consume, no lo define.

## Fuente de verdad

- Swagger UI: `http://localhost:5080/swagger`
- OpenAPI JSON: `http://localhost:5080/swagger/v1/swagger.json`
- Entorno de desarrollo: `http://localhost:5080`
- En desarrollo, el frontend usa `proxy.conf.json` y llama rutas relativas
  (`/api/...`, `/health`).

## Convenciones

| Tema | Regla |
|---|---|
| Prefijo | `/api/v1/...` |
| Formato | JSON, propiedades en `camelCase` |
| Fechas | ISO 8601 en UTC (`2026-11-26T14:30:00Z`) |
| Enums | Se serializan como texto (`"Aprobado"`), no como números |
| Errores | `ProblemDetails` (RFC 9457) con `title`, `status`, `detail` y `errors` |
| Paginación | `?page=1&pageSize=20`; respuesta `PagedResult<T>` |
| Autenticación | `Authorization: Bearer <access_token>` (etapa 2) |
| Zona horaria de presentación | `America/La_Paz` (la conversión es responsabilidad del frontend) |

## Autenticación

| Método | Ruta | Cuerpo / cookie | Respuesta |
|---|---|---|---|
| `POST` | `/api/v1/auth/login` | `{ email, password }` | `200` + access token + cookie de refresh |
| `POST` | `/api/v1/auth/refresh` | cookie `ucb_refresh_token` | `200` + nuevo access token y cookie rotada |
| `POST` | `/api/v1/auth/logout` | cookie `ucb_refresh_token` | `204` |
| `GET` | `/api/v1/auth/me` | `Authorization: Bearer` | `200` + usuario, roles y carreras |

- El **access token** se envía en `Authorization: Bearer <token>` y dura 15 minutos.
- El **refresh token** viaja en una cookie `HttpOnly`, `SameSite=Lax` y `Path=/api/v1/auth`;
  el frontend no puede leerlo.
- La cookie `ucb_session=1` (legible, sin datos sensibles) solo indica que hay una
  sesión que se puede restaurar.
- `401` con credenciales inválidas o sesión expirada; `429` al superar el límite de intentos.
- En producción, servir el frontend y la API bajo el mismo sitio (subdominios del
  mismo dominio) para que `SameSite=Lax` funcione sin CSRF adicional.

## Administración

| Método | Ruta | Permiso |
|---|---|---|
| `GET` | `/api/v1/careers?page&pageSize&search&isActive` | Autenticado, filtrado por carrera |
| `POST` / `PUT` | `/api/v1/careers` | Administrador |
| `GET` | `/api/v1/academic-periods` | Autenticado |
| `POST` / `PUT` | `/api/v1/academic-periods` | Administrador |
| `GET` | `/api/v1/users?page&pageSize&search&roleCode&careerId` | Administrador |
| `POST` / `PUT` | `/api/v1/users` | Administrador |
| `GET` | `/api/v1/roles` | Administrador |
| `GET` | `/api/v1/profile` | Autenticado |
| `POST` | `/api/v1/profile/change-password` | Autenticado |

Los listados devuelven `PagedResult<T>`. Los errores de validación son `400`,
los recursos fuera del alcance `404`, los duplicados `409` y las operaciones no
permitidas `403`.

## Configuración multicarrera

| Método | Ruta | Permiso |
|---|---|---|
| `GET` | `/api/v1/career-configurations?careerId&academicPeriodId` | Docente o director de la carrera |
| `GET` | `/api/v1/career-configurations/{id}` | Docente o director de la carrera |
| `POST` | `/api/v1/career-configurations` | Docente encargado de la carrera |
| `PUT` | `/api/v1/career-configurations/{id}` | Docente, solo borradores |
| `POST` | `/api/v1/career-configurations/{id}/activate` | Docente, solo borradores |

- Una configuración vigente y un borrador como máximo por carrera y periodo.
- Activar un borrador archiva la versión vigente anterior.
- Una versión vigente no se modifica; se crea una nueva.
- `409` si ya existe un borrador, si se intenta editar una vigente o si se
  intenta activar algo que no es borrador.

## Empresas y tutores

| Método | Ruta | Permiso |
|---|---|---|
| `GET` | `/api/v1/companies?page&pageSize&search&isActive` | Autenticado |
| `GET` | `/api/v1/companies/{id}` | Autenticado |
| `POST` / `PUT` | `/api/v1/companies` | Administrador |
| `GET` | `/api/v1/companies/{id}/tutors` | Autenticado |
| `POST` | `/api/v1/companies/{id}/tutors` | Administrador |
| `PUT` | `/api/v1/companies/{id}/tutors/{tutorId}` | Administrador |

- Los no administradores solo reciben empresas activas.
- Un tutor debe tener el rol `COMPANY_TUTOR`; si ya está vinculado, el alta
  actualiza su cargo y lo reactiva.
- No se elimina el vínculo: se desactiva para conservar historial.

## Prácticas

| Método | Ruta | Permiso |
|---|---|---|
| `GET` | `/api/v1/practices?page&pageSize&search&status&careerId&academicPeriodId` | Autenticado, filtrado por rol |
| `GET` | `/api/v1/practices/{id}` | Con alcance al recurso |
| `POST` | `/api/v1/practices` | Estudiante |
| `POST` | `/api/v1/practices/{id}/tutor` | Docente de la carrera |
| `POST` | `/api/v1/practices/{id}/approve` | Docente de la carrera |
| `POST` | `/api/v1/practices/{id}/reject` | Docente de la carrera |

- El registro exige configuración vigente y empresa activa; las horas quedan
  congeladas desde la configuración.
- Los estados iniciales son `Registered`, `InProgress` y `Rejected`.
- Un recurso fuera del alcance responde `403`.

## Reglas de evolución

1. Los cambios **compatibles** (nuevos campos opcionales, nuevos endpoints) se
   hacen dentro de `v1`.
2. Los cambios **incompatibles** (renombrar o eliminar campos, cambiar tipos)
   requieren `/api/v2` y un período de convivencia.
3. El frontend no debe depender de campos que no estén documentados en Swagger.
4. Cualquier cambio de contrato se anota en este documento y se avisa al
   repositorio frontend.

## Códigos de estado esperados

| Código | Uso |
|---|---|
| `200` | Consulta o actualización exitosa |
| `201` | Recurso creado (incluye `Location`) |
| `204` | Eliminación o actualización sin cuerpo |
| `400` | Validación fallida |
| `401` | Sin token o token inválido |
| `403` | Autenticado sin permiso |
| `404` | Recurso inexistente **o fuera del alcance del usuario** |
| `409` | Conflicto de unicidad o estado |
