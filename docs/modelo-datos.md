# Modelo de datos

Diseño previo a la implementación. **Nada de esto está todavía en código**: se
genera después de tu aprobación.

## 1. Principios

| Tema | Decisión |
|---|---|
| Identificadores | `uuid` generados en la aplicación con UUIDv7 (ordenables por tiempo). |
| Fechas | `timestamptz` en UTC; la interfaz muestra `America/La_Paz`. |
| Nombres | Tablas y columnas en `snake_case`, en inglés (ADR-009). |
| Esquemas | Un schema PostgreSQL por módulo. |
| Borrado | Datos maestros con `is_active`; el historial no se borra. FKs `ON DELETE RESTRICT`. |
| Concurrencia | `xmin` como token optimista en todas las tablas. |
| Auditoría | `created_at` / `updated_at`; los campos de revisión son explícitos. |
| Búsquedas | Emails normalizados a minúsculas; `CHECK (email = lower(email))`. |

## 2. Schemas

| Schema | Módulo | Tablas |
|---|---|---|
| `identity` | Identity | `roles`, `user_roles`, `refresh_tokens` |
| `users` | Users | `users`, `user_careers` |
| `careers` | Careers | `careers`, `academic_periods` |
| `career_config` | CareerConfig | `career_configurations`, `requirements`, `evaluation_criteria` |
| `companies` | Companies | `companies`, `company_tutors` |
| `internships` | Internships | `practices` |
| `documents` | Documents | `documents` |
| `monitoring` | Monitoring | `follow_ups`, `activities` |
| `evaluation` | Evaluation | `evaluations`, `evaluation_scores` |
| `analytics` | Analytics | Sin tablas propias (consultas y vistas) |

## 3. Diagrama

```mermaid
erDiagram
    USERS ||--o{ USER_ROLES : "tiene"
    ROLES ||--o{ USER_ROLES : "asigna"
    CAREERS ||--o{ USER_ROLES : "acota (opcional)"
    USERS ||--o{ USER_CAREERS : "pertenece"
    CAREERS ||--o{ USER_CAREERS : "agrupa"
    USERS ||--o{ REFRESH_TOKENS : "sesiones"

    CAREERS ||--o{ CAREER_CONFIGURATIONS : "configura"
    ACADEMIC_PERIODS ||--o{ CAREER_CONFIGURATIONS : "vigencia"
    CAREER_CONFIGURATIONS ||--o{ REQUIREMENTS : "contiene"
    CAREER_CONFIGURATIONS ||--o{ EVALUATION_CRITERIA : "define"

    COMPANIES ||--o{ COMPANY_TUTORS : "registra"
    USERS ||--o{ COMPANY_TUTORS : "actúa como"

    USERS ||--o{ PRACTICES : "estudiante"
    CAREERS ||--o{ PRACTICES : "pertenece"
    COMPANIES ||--o{ PRACTICES : "receptora"
    COMPANY_TUTORS |o--o{ PRACTICES : "supervisa"
    USERS |o--o{ PRACTICES : "docente asignado"
    CAREER_CONFIGURATIONS ||--o{ PRACTICES : "rige"

    PRACTICES ||--o{ DOCUMENTS
    REQUIREMENTS ||--o{ DOCUMENTS : "exige"
    PRACTICES ||--o{ FOLLOW_UPS
    USERS ||--o{ FOLLOW_UPS : "registra"
    PRACTICES ||--o{ ACTIVITIES
    PRACTICES ||--o{ EVALUATIONS
    USERS ||--o{ EVALUATIONS : "evalúa"
    EVALUATIONS ||--o{ EVALUATION_SCORES
    EVALUATION_CRITERIA ||--o{ EVALUATION_SCORES : "califica"
```

## 4. Entidades

### 4.1 `identity.roles`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `code` | varchar(40) | Único; valores del sistema (`ADMIN`, `CAREER_TEACHER`, `CAREER_DIRECTOR`, `STUDENT`, `COMPANY_TUTOR`) |
| `name` | varchar(80) | Nombre visible en español |
| `is_active` | boolean | Default `true` |

Los roles se siembran por migración; no se crean desde la interfaz.

### 4.2 `identity.user_roles`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `user_id` | uuid | FK → `users.users` (`RESTRICT`) |
| `role_id` | uuid | FK → `identity.roles` (`RESTRICT`) |
| `career_id` | uuid | FK → `careers.careers`; **NULL = rol global** (solo Administrador) |
| `is_active` | boolean | Default `true` |
| `assigned_at` | timestamptz | Default `now()` |

Restricciones:

- Único `(user_id, role_id, career_id)` con `NULLS NOT DISTINCT` (PostgreSQL 16),
  para que no se duplique el rol global.
- Si `career_id` no es NULL, FK compuesta `(user_id, career_id)` →
  `users.user_careers (user_id, career_id)`: **nadie tiene un rol en una carrera
  a la que no está vinculado**.
- `ADMIN` con `career_id NOT NULL` se rechaza en aplicación (regla de negocio).

### 4.3 `identity.refresh_tokens`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `user_id` | uuid | FK → `users.users` (`CASCADE` al borrar la cuenta) |
| `token_hash` | varchar(128) | Único; nunca se guarda el token en claro |
| `expires_at` | timestamptz | |
| `revoked_at` | timestamptz | NULL = vigente |
| `replaced_by_id` | uuid | FK → sí misma; rotación |
| `created_at` | timestamptz | |

Se crea ahora para no requerir una segunda migración al implementar el login.

### 4.4 `users.users`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `email` | varchar(254) | Único, minúsculas |
| `password_hash` | text | PBKDF2 (ASP.NET Core Identity) |
| `first_name` | varchar(100) | |
| `last_name` | varchar(100) | |
| `document_number` | varchar(20) | CI; único cuando no es NULL |
| `phone` | varchar(20) | NULL |
| `is_active` | boolean | Default `true` (baja lógica) |
| `last_login_at` | timestamptz | NULL |
| `created_at` / `updated_at` | timestamptz | |

El rol no vive en el usuario: se obtiene de `user_roles`. Un usuario puede tener
roles distintos en carreras distintas.

La restricción de dominio `@ucb.edu.bo` se valida en la capa de aplicación según
el rol: aplica a cuentas institucionales (estudiante, docente, director y
administrador). El tutor empresarial es externo y queda exceptuado.

### 4.5 `users.user_careers`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `user_id` | uuid | FK → `users.users` |
| `career_id` | uuid | FK → `careers.careers` |
| `student_code` | varchar(30) | NULL; registro universitario |
| `is_active` | boolean | Default `true` |
| `created_at` | timestamptz | |

Restricciones:

- Único `(user_id, career_id)`.
- Único `(career_id, student_code)` cuando `student_code` no es NULL.
- Un docente o director se vincula sin `student_code`; un estudiante lo tiene.

### 4.6 `careers.careers`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `code` | varchar(20) | Único (p. ej. `ING-SIS`) |
| `name` | varchar(150) | |
| `description` | text | NULL |
| `is_active` | boolean | Default `true` |
| `created_at` / `updated_at` | timestamptz | |

### 4.7 `careers.academic_periods`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `code` | varchar(20) | Único (p. ej. `2027-1`) |
| `name` | varchar(80) | |
| `starts_on` / `ends_on` | date | `CHECK (ends_on > starts_on)` |
| `status` | varchar(20) | `PLANNED`, `ACTIVE`, `CLOSED` |
| `created_at` | timestamptz | |

Entidad añadida al modelo conceptual: sin periodo no se pueden filtrar
prácticas por gestión ni construir la analítica histórica.

### 4.8 `career_config.career_configurations`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `career_id` | uuid | FK → `careers.careers` |
| `academic_period_id` | uuid | FK → `careers.academic_periods` |
| `version` | integer | `> 0` |
| `required_hours` | integer | `> 0` |
| `description` | text | NULL |
| `status` | varchar(20) | `DRAFT`, `ACTIVE`, `ARCHIVED` |
| `created_by_id` | uuid | FK → `users.users` |
| `created_at` / `activated_at` | timestamptz | |

Restricciones:

- Único `(career_id, academic_period_id, version)`.
- Único parcial `(career_id, academic_period_id) WHERE status = 'Active'`:
  **una sola configuración vigente por carrera y periodo**.
- Único parcial `(career_id, academic_period_id) WHERE status = 'Draft'`:
  **un solo borrador por carrera y periodo**.
- Una configuración activa **no se edita**: se crea una versión nueva y se
  activa (la anterior pasa a `Archived`). Es una regla más estricta que
  "usada por una práctica", y garantiza que las prácticas conserven las
  condiciones con las que nacieron.
- `(id, career_id)` único, para las FKs compuestas que siguen.

### 4.9 `career_config.requirements`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `career_configuration_id` | uuid | FK → `career_configurations` |
| `name` | varchar(150) | Único por configuración |
| `description` | text | NULL |
| `requires_document` | boolean | Si es `true`, se exige archivo |
| `is_mandatory` | boolean | Default `true` |
| `allowed_formats` | varchar(100) | NULL; p. ej. `pdf,jpg,png` |
| `max_size_mb` | integer | NULL; `> 0` |
| `sort_order` | integer | |
| `is_active` | boolean | Default `true` |
| `created_at` | timestamptz | |

`(id, career_configuration_id)` único, para la FK compuesta de `documents`.

### 4.10 `career_config.evaluation_criteria`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `career_configuration_id` | uuid | FK → `career_configurations` |
| `name` | varchar(150) | Único por configuración y tipo |
| `description` | text | NULL |
| `scope` | varchar(20) | `COMPANY` o `ACADEMIC` |
| `max_score` | numeric(5,2) | `> 0` |
| `sort_order` | integer | |
| `is_active` | boolean | Default `true` |

Entidad añadida al modelo conceptual: el alcance exige **criterios de evaluación
particulares por carrera**. Sin ellos, la evaluación sería un número suelto y la
analítica no podría comparar dimensiones.

### 4.11 `companies.companies`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `legal_name` | varchar(200) | Razón social |
| `trade_name` | varchar(200) | NULL |
| `tax_id` | varchar(20) | NIT; único |
| `sector` | varchar(100) | NULL |
| `address` | varchar(250) | NULL |
| `city` | varchar(100) | NULL |
| `phone` | varchar(30) | NULL |
| `contact_email` | varchar(254) | NULL |
| `is_active` | boolean | Default `true` |
| `created_at` / `updated_at` | timestamptz | |

### 4.12 `companies.company_tutors`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `company_id` | uuid | FK → `companies.companies` |
| `user_id` | uuid | FK → `users.users` |
| `position` | varchar(120) | Cargo |
| `is_active` | boolean | Default `true` |
| `created_at` | timestamptz | |

Restricciones:

- Único `(company_id, user_id)`: un tutor puede colaborar con varias empresas,
  pero no repetirse en la misma.
- Único `(id, company_id)` para la FK compuesta de `practices`.

### 4.13 `internships.practices`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `student_id` | uuid | FK compuesta con `career_id` |
| `career_id` | uuid | |
| `company_id` | uuid | FK → `companies.companies` |
| `company_tutor_id` | uuid | NULL; FK compuesta con `company_id` |
| `career_teacher_id` | uuid | NULL; docente encargado asignado |
| `career_configuration_id` | uuid | Configuración **congelada** al registrar |
| `status` | varchar(20) | `REGISTERED`, `IN_PROGRESS`, `FINISHED`, `APPROVED`, `REJECTED`, `CANCELLED` |
| `start_date` / `end_date` | date | `CHECK (end_date > start_date)` |
| `actual_start_date` / `actual_end_date` | date | NULL |
| `required_hours` | integer | Copia de la configuración al registrar |
| `modality` | varchar(20) | `ONSITE`, `REMOTE`, `HYBRID` |
| `created_at` / `updated_at` | timestamptz | |

Restricciones compuestas (integridad que el frontend nunca puede garantizar):

| FK | Garantiza |
|---|---|
| `(student_id, career_id)` → `user_careers` | El estudiante está inscrito en esa carrera |
| `(career_teacher_id, career_id)` → `user_careers` | El docente pertenece a la carrera |
| `(company_tutor_id, company_id)` → `company_tutors` | El tutor pertenece a esa empresa |
| `(career_configuration_id, career_id)` → `career_configurations` | La configuración es de esa carrera |

`required_hours` se copia al registrar: si la configuración se archiva o se crea
una nueva versión, la práctica conserva las condiciones con las que nació.
El periodo académico se obtiene de la configuración (no se duplica).

### 4.14 `documents.documents`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `practice_id` | uuid | FK compuesta con `career_configuration_id` |
| `requirement_id` | uuid | FK compuesta con `career_configuration_id` |
| `career_configuration_id` | uuid | |
| `version` | integer | `> 0` |
| `original_file_name` | varchar(255) | |
| `storage_path` | varchar(500) | Ruta relativa, no URL pública |
| `content_type` | varchar(100) | |
| `size_bytes` | bigint | `> 0` |
| `sha256` | char(64) | |
| `status` | varchar(20) | `PENDING`, `APPROVED`, `REJECTED`, `REPLACED` |
| `review_note` | text | Observación del docente |
| `uploaded_by_id` | uuid | FK → `users.users` |
| `uploaded_at` | timestamptz | |
| `reviewed_by_id` | uuid | NULL |
| `reviewed_at` | timestamptz | NULL |

Restricciones:

- Único `(practice_id, requirement_id, version)`.
- Índice parcial único `(practice_id, requirement_id) WHERE status <> 'REPLACED'`:
  **una sola versión vigente por requisito**.
- FK `(practice_id, career_configuration_id)` → `practices`;
  FK `(requirement_id, career_configuration_id)` → `requirements`.
  Esto impide subir un documento contra un requisito de otra carrera o de otra
  versión de la configuración.

### 4.15 `monitoring.follow_ups`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `practice_id` | uuid | FK → `practices` |
| `author_id` | uuid | FK → `users.users` |
| `scope` | varchar(20) | `ACADEMIC` o `COMPANY` |
| `content` | text | No vacío |
| `follow_up_date` | timestamptz | |
| `created_at` | timestamptz | |

### 4.16 `monitoring.activities`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `practice_id` | uuid | FK → `practices` |
| `activity_date` | date | No futura (regla de aplicación) |
| `description` | varchar(500) | No vacía |
| `hours` | numeric(5,2) | `> 0` y `<= 24` |
| `status` | varchar(20) | `RECORDED`, `APPROVED`, `REJECTED` |
| `review_note` | text | NULL |
| `approved_by_id` | uuid | NULL |
| `approved_at` | timestamptz | NULL |
| `created_at` | timestamptz | |

Las horas cumplidas se calculan sumando actividades `APPROVED`; no se guarda un
total editable que pueda desincronizarse.

### 4.17 `evaluation.evaluations`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `practice_id` | uuid | FK → `practices` |
| `evaluator_id` | uuid | FK → `users.users` |
| `type` | varchar(20) | `COMPANY` o `ACADEMIC` |
| `score` | numeric(5,2) | `>= 0` |
| `max_score` | numeric(5,2) | `> 0`; default 100 |
| `comments` | text | NULL |
| `evaluated_at` | timestamptz | |
| `created_at` | timestamptz | |

Restricciones:

- Único `(practice_id, type)`: una evaluación empresarial y una académica por
  práctica.
- `CHECK (score <= max_score)`.
- El evaluador debe ser el tutor asignado (tipo `COMPANY`) o un docente de la
  carrera (tipo `ACADEMIC`). Se valida en aplicación con autorización por
  recurso.

### 4.18 `evaluation.evaluation_scores`

| Columna | Tipo | Regla |
|---|---|---|
| `id` | uuid | PK |
| `evaluation_id` | uuid | FK → `evaluations` (`CASCADE` solo aquí) |
| `criterion_id` | uuid | FK → `career_config.evaluation_criteria` |
| `score` | numeric(5,2) | `>= 0` |
| `comments` | varchar(500) | NULL |

Único `(evaluation_id, criterion_id)`. La suma de los detalles debe cuadrar con
`evaluations.score`; se valida en el dominio antes de guardar.

## 5. Enumeraciones

| Enum | Valores |
|---|---|
| `InternshipStatus` | `REGISTERED`, `IN_PROGRESS`, `FINISHED`, `APPROVED`, `REJECTED`, `CANCELLED` |
| `DocumentStatus` | `PENDING`, `APPROVED`, `REJECTED`, `REPLACED` |
| `ActivityStatus` | `RECORDED`, `APPROVED`, `REJECTED` |
| `EvaluationType` | `COMPANY`, `ACADEMIC` |
| `ConfigurationStatus` | `DRAFT`, `ACTIVE`, `ARCHIVED` |
| `AcademicPeriodStatus` | `PLANNED`, `ACTIVE`, `CLOSED` |
| `Modality` | `ONSITE`, `REMOTE`, `HYBRID` |
| `RoleCode` | `ADMIN`, `CAREER_TEACHER`, `CAREER_DIRECTOR`, `STUDENT`, `COMPANY_TUTOR` |

En PostgreSQL se implementan como `varchar` + `CHECK`, no como tipos nativos:
facilita migraciones y EF los mapea a enums de C#. El valor persistido es el
nombre del enum en PascalCase (por ejemplo `InProgress`), que es el mismo que
usa la API en JSON.

## 6. Índices previstos

| Tabla | Índice | Motivo |
|---|---|---|
| `users` | `lower(email)` único | Login |
| `practices` | `(career_id, status)` | Bandeja del docente y director |
| `practices` | `(student_id, created_at DESC)` | Historial del estudiante |
| `practices` | `(company_tutor_id)` | Prácticas del tutor |
| `documents` | `(practice_id, status)` | Revisión documental |
| `activities` | `(practice_id, activity_date)` | Cálculo de horas |
| `evaluations` | `(practice_id)` | Resultados |
| `user_roles` | `(user_id)` y `(career_id)` | Autorización |

## 7. Datos iniciales (seed)

1. Cinco roles del sistema.
2. Un usuario administrador (`admin@ucb.edu.bo`) con contraseña de desarrollo
   definida por configuración, nunca fija en el código.
3. Un periodo académico de ejemplo (`2027-1`).

Las carreras, empresas y usuarios de prueba se cargan en un seed separado, solo
para desarrollo.

## 8. Decisiones confirmadas

1. **Configuración por carrera y periodo, versionada.** Los requisitos, horas y
   criterios pueden cambiar cada semestre. Cada práctica conserva la versión con
   la que se registró; una configuración usada no se edita, se versiona.
2. **Criterios de evaluación por carrera aprobados.** Se implementan
   `evaluation_criteria` y `evaluation_scores`; la nota final convive con el
   detalle por dimensión.
3. **Excepción de dominio para tutores externos.** La validación `@ucb.edu.bo`
   aplica a estudiantes, docentes, directores y administradores. El tutor
   empresarial usa su correo corporativo o personal.
4. **Una evaluación por tipo y práctica** (`COMPANY` y `ACADEMIC`), editable
   mientras el estado de la práctica lo permita.
5. **Registro previo al inicio.** El estudiante registra la práctica con fechas
   planificadas; al comenzar pasa a `IN_PROGRESS` y se registran las fechas
   reales.
