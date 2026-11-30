# Manual de ejecución

Guía para levantar la plataforma desde cero, ejecutar las pruebas y reiniciar
los datos de demostración.

## 1. Requisitos

| Herramienta | Versión |
|---|---|
| Docker Desktop | 24 o superior |
| .NET SDK | 10 (ver `global.json`) |
| Node.js | 20.19 o superior |
| npm | 10 o superior |
| Git | 2.40 o superior |
| Python (opcional) | 3.11 o superior, para el smoke test |

## 2. Repositorios

El proyecto está separado en dos repositorios independientes:

```text
PlataformaMulticarrera/          # carpeta contenedora
├── ucb-practicas-backend/       # ASP.NET Core + PostgreSQL
└── ucb-practicas-frontend/      # Angular
```

## 3. Puesta en marcha desde cero

### 3.1 Backend

```bash
cd ucb-practicas-backend

# Variables de Docker (opcional; hay valores por defecto)
cp .env.example .env

# Secreto JWT local (obligatorio, no se versiona)
dotnet user-secrets init --project src/UCB.Practicas.Api
dotnet user-secrets set "Jwt:Secret" "$(openssl rand -base64 48)" \
  --project src/UCB.Practicas.Api

# PostgreSQL 16 + Adminer
docker compose up -d

# API (en Development aplica migraciones y siembra datos demo)
dotnet run --project src/UCB.Practicas.Api
```

La API queda en `http://localhost:5080`. La primera ejecución crea el esquema,
los roles, el administrador y los datos de demostración.

### 3.2 Frontend

En otra terminal:

```bash
cd ucb-practicas-frontend
npm install
npm start
```

La aplicación queda en `http://localhost:4200` y usa `proxy.conf.json` para
llamar a la API sin problemas de CORS.

### 3.3 Verificación rápida

```bash
# Salud de la API y PostgreSQL
curl http://localhost:5080/health

# Pruebas funcionales de humo (requiere la base demo recién sembrada)
cd ucb-practicas-backend
python3 scripts/smoke-test.py
```

## 4. Direcciones y credenciales

| Servicio | URL |
|---|---|
| Frontend | http://localhost:4200 |
| API | http://localhost:5080 |
| Swagger UI | http://localhost:5080/swagger |
| Health check | http://localhost:5080/health |
| Adminer | http://localhost:8081 |
| PostgreSQL | `localhost:5433` — BD `ucb_practicas`, usuario `ucb_app` |

### Usuarios demo

| Perfil | Correo | Contraseña | Carrera |
|---|---|---|---|
| Administrador | `admin@ucb.edu.bo` | `UcbAdmin2026!` | Global |
| Docente encargado | `docente@ucb.edu.bo` | `Demo2026!` | ING-SIS |
| Director de carrera | `director@ucb.edu.bo` | `Demo2026!` | ING-SIS |
| Estudiante | `estudiante@ucb.edu.bo` | `Demo2026!` | ING-SIS |
| Docente encargado | `docente.civ@ucb.edu.bo` | `Demo2026!` | ING-CIV |
| Estudiante | `estudiante.civ@ucb.edu.bo` | `Demo2026!` | ING-CIV |
| Tutor empresarial | `tutor@empresa-demo.com` | `Demo2026!` | Externo |

> Las credenciales son exclusivamente para desarrollo. El tutor usa un correo
> externo porque la restricción `@ucb.edu.bo` aplica solo a cuentas
> institucionales.

### Datos demo

- Carreras `ING-SIS` (Ingeniería de Sistemas) e `ING-CIV` (Ingeniería Civil).
- Periodo `2027-1` (Semestre I - 2027).
- Configuración **vigente v1** para ING-SIS: 480 horas, 3 requisitos y 2
  criterios de evaluación. ING-CIV queda sin configuración a propósito, para
  demostrar el caso negativo.
- Empresa `Empresa Demo S.R.L.` (NIT 1234567) con el tutor vinculado.
- Práctica del estudiante de ING-SIS: 01/03/2027 – 15/06/2027, 480 horas,
  estado `Registered`, tutor asignado.

## 5. Reiniciar la demostración

Para volver al estado inicial (borra todos los datos locales):

```bash
cd ucb-practicas-backend
lsof -ti tcp:5080 | xargs kill 2>/dev/null || true
docker compose down -v
docker compose up -d
dotnet run --project src/UCB.Practicas.Api
```

El seed es idempotente: se puede ejecutar varias veces sin duplicar carreras,
usuarios, configuración ni la práctica demo.

## 6. Pruebas

```bash
# Backend: pruebas unitarias de tokens, claims y reglas de usuario
cd ucb-practicas-backend
dotnet test

# Pruebas funcionales contra la API en ejecución
python3 scripts/smoke-test.py

# Frontend: pruebas unitarias
cd ../ucb-practicas-frontend
npm test

# Compilaciones
dotnet build
npm run build
```

## 7. Migraciones

```bash
cd ucb-practicas-backend
dotnet tool restore

dotnet ef migrations add <Nombre> \
  --project src/UCB.Practicas.Infrastructure \
  --startup-project src/UCB.Practicas.Api \
  --output-dir Persistence/Migrations

dotnet ef database update \
  --project src/UCB.Practicas.Infrastructure \
  --startup-project src/UCB.Practicas.Api
```

En Development, la API aplica las migraciones pendientes al arrancar.

## 8. Problemas comunes

| Síntoma | Causa / solución |
|---|---|
| `Falta configurar Jwt:Secret` | Ejecutar `dotnet user-secrets set "Jwt:Secret" ...` en el proyecto de la API. |
| `dotnet ef` no encontrado | `dotnet tool restore` en la raíz del backend. |
| No se puede conectar a PostgreSQL | Verificar `docker compose ps`; el puerto local es **5433**. |
| El frontend recibe 401 al iniciar | No hay sesión; es el comportamiento esperado. Iniciar sesión. |
| Las cookies de sesión no viajan | Usar el frontend en `4200` con el proxy; no llamar a la API desde otro origen sin credenciales. |
| `npm start` falla por versión de Node | Actualizar a Node 20.19+ (o 22). |
| El seed no crea datos | Solo se ejecuta con `ASPNETCORE_ENVIRONMENT=Development` y `Seed:DemoData=true`. |
| Conflicto en el puerto 5080/4200 | Detener el proceso anterior: `lsof -ti tcp:5080 \| xargs kill`. |

## 9. Seguridad en desarrollo

- El secreto JWT se guarda con `user-secrets`, fuera del repositorio.
- Las contraseñas se almacenan con PBKDF2 (ASP.NET Core Identity).
- El refresh token va en una cookie `HttpOnly`, `SameSite=Lax`, rotativa.
- Las credenciales demo y las de PostgreSQL son locales; **cambiar antes de
  cualquier despliegue**.
- En producción: HTTPS, cookie `Secure`, gestor de secretos y migraciones
  controladas (la API no debe auto-migrar).
