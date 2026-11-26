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
