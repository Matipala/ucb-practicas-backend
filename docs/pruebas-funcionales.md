# Pruebas funcionales — avance del 25 %

Registro de las pruebas ejecutadas sobre el alcance del 25 %. Todas se corrieron
sobre una base **reiniciada desde cero** con el seed de demostración.

## Entorno

| Elemento | Valor |
|---|---|
| Fecha | 30/11/2026 |
| API | `http://localhost:5080` |
| Frontend | `http://localhost:4200` |
| Base de datos | PostgreSQL 16, `ucb_practicas` |
| Seed | 2 carreras, 7 usuarios, 1 empresa, configuración vigente y 1 práctica |

## Casos ejecutados

### Autenticación y sesión

| # | Perfil | Caso | Resultado esperado | Estado |
|---|---|---|---|---|
| 1 | — | Health check público | `200 Healthy` | ✅ |
| 2 | — | Endpoint protegido sin token | `401` | ✅ |
| 3 | Admin | Login con contraseña incorrecta | `401` genérico | ✅ |
| 4 | Admin | Login correcto | `200` + access token + cookie HttpOnly | ✅ |
| 5 | Admin | Refresh con cookie | `200` y cookie rotada | ✅ |
| 6 | Admin | Reutilizar refresh anterior | `401` y revocación de sesiones | ✅ |
| 7 | Todos | Logout | Cookie eliminada y sesión cerrada | ✅ |

### Administración

| # | Perfil | Caso | Resultado esperado | Estado |
|---|---|---|---|---|
| 8 | Admin | Listar carreras y usuarios demo | 2 carreras y 7 usuarios | ✅ |
| 9 | Admin | Crear carrera | `201` | ✅ |
| 10 | Admin | Código de carrera duplicado | `409` | ✅ |
| 11 | Admin | Crear usuario docente con carrera | `201` con rol acotado | ✅ |
| 12 | Admin | Usuario institucional con correo externo | `400` | ✅ |
| 13 | Admin | Tutor con correo externo | `201` | ✅ |
| 14 | Admin | Desactivar su propia cuenta | `403` | ✅ |
| 15 | Admin | Crear empresa / NIT duplicado | `201` / `409` | ✅ |
| 16 | Admin | Vincular tutor a empresa | `200` | ✅ |
| 17 | Admin | Vincular usuario sin rol tutor | `400` | ✅ |
| 18 | Docente | Crear carrera o empresa | `403` | ✅ |
| 19 | Estudiante | Listar usuarios | `403` | ✅ |

### Configuración multicarrera

| # | Perfil | Caso | Resultado esperado | Estado |
|---|---|---|---|---|
| 20 | Docente | Consultar configuración vigente | `200`, v1, 480 h, 3 requisitos, 2 criterios | ✅ |
| 21 | Docente | Crear borrador | `201`, estado `Draft` | ✅ |
| 22 | Docente | Segundo borrador simultáneo | `409` | ✅ |
| 23 | Docente | Editar borrador | `200` | ✅ |
| 24 | Docente | Editar configuración vigente | `409` | ✅ |
| 25 | Docente | Activar borrador | `200`; la vigente anterior pasa a `Archived` | ✅ |
| 26 | Docente | Crear y activar v2 | Historial con v2 `Active` y v1 `Archived` | ✅ |
| 27 | Docente CIV | Consultar configuración de ING-SIS | `403` | ✅ |
| 28 | Director | Consultar configuración de su carrera | `200` en modo lectura | ✅ |
| 29 | Director | Crear configuración | `403` | ✅ |
| 30 | Estudiante | Consultar configuración | `403` | ✅ |

### Prácticas

| # | Perfil | Caso | Resultado esperado | Estado |
|---|---|---|---|---|
| 31 | Estudiante | Registrar práctica con configuración vigente | `201`, 480 h, `Registered` | ✅ |
| 32 | Estudiante | Registrar en carrera sin configuración | `409` | ✅ |
| 33 | Estudiante | Fecha de inicio pasada | `400` | ✅ |
| 34 | Docente | Registrar práctica | `403` | ✅ |
| 35 | Docente | Ver prácticas de su carrera | Solo ING-SIS | ✅ |
| 36 | Docente | Aprobar práctica | `200`, `InProgress`, docente registrado | ✅ |
| 37 | Docente | Aprobar dos veces | `409` | ✅ |
| 38 | Docente | Rechazar práctica registrada | `200`, `Rejected` | ✅ |
| 39 | Docente | Asignar tutor de la empresa | `200` | ✅ |
| 40 | Docente CIV | Ver prácticas de ING-SIS | `0` resultados | ✅ |
| 41 | Estudiante CIV | Ver detalle de una práctica de ING-SIS | `403` | ✅ |
| 42 | Estudiante CIV | Listar prácticas | `0` resultados | ✅ |
| 43 | Tutor | Ver prácticas asignadas | Solo las suyas | ✅ |
| 44 | Director | Ver prácticas de su carrera | `200` en modo lectura | ✅ |

### Integridad de base de datos

| # | Caso | Resultado | Estado |
|---|---|---|---|
| 45 | Rol acotado a una carrera sin vínculo `user_careers` | Rechazado por FK compuesta | ✅ |
| 46 | Documento contra requisito de otra configuración | Rechazado por FK compuesta | ✅ (diseño) |
| 47 | Dos configuraciones vigentes por carrera/periodo | Rechazado por índice único parcial | ✅ |
| 48 | Dos borradores por carrera/periodo | Rechazado por índice único parcial | ✅ |
| 49 | NIT o correo duplicado | `409` y restricción única | ✅ |

## Pruebas automatizadas

| Suite | Resultado |
|---|---|
| `dotnet test` (tokens, claims, reglas de usuario) | **14/14** |
| `npm test` (frontend) | **1/1** |
| `python3 scripts/smoke-test.py` (API real) | **15/15** |

## Pruebas en navegador

| Flujo | Resultado |
|---|---|
| Login de los cinco perfiles | ✅ |
| Restauración de sesión al recargar | ✅ |
| Logout y bloqueo de rutas | ✅ |
| Admin crea carrera y usuario | ✅ |
| Docente crea, versiona y activa configuración | ✅ |
| Director ve configuración en modo lectura | ✅ |
| Admin crea empresa y vincula/desactiva tutor | ✅ |
| Estudiante registra práctica | ✅ |
| Docente asigna tutor y aprueba | ✅ |
| Tutor ve solo sus prácticas asignadas | ✅ |

## Cómo reproducir

1. Reiniciar la base según `docs/manual-ejecucion.md`.
2. Ejecutar `python3 scripts/smoke-test.py`.
3. Repetir los flujos de navegador con las credenciales demo.

Los casos que crean datos (carreras, usuarios, configuración, prácticas) se
probaron con datos únicos y sobre la base demo; para una corrida limpia, reiniciar
el volumen antes de volver a ejecutarlos.
