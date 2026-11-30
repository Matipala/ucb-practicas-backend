# Guion de demostración — avance del 25 %

Duración objetivo: **12 a 15 minutos**.

## Preparación (antes de la exposición)

1. Reiniciar la base demo para partir del estado conocido:

   ```bash
   cd ucb-practicas-backend
   docker compose down -v
   docker compose up -d
   dotnet run --project src/UCB.Practicas.Api
   ```

2. Frontend en otra terminal:

   ```bash
   cd ucb-practicas-frontend
   npm start
   ```

3. Abrir `http://localhost:4200` y tener a mano:

   | Perfil | Correo | Contraseña |
   |---|---|---|
   | Administrador | `admin@ucb.edu.bo` | `UcbAdmin2026!` |
   | Docente ING-SIS | `docente@ucb.edu.bo` | `Demo2026!` |
   | Director ING-SIS | `director@ucb.edu.bo` | `Demo2026!` |
   | Estudiante ING-SIS | `estudiante@ucb.edu.bo` | `Demo2026!` |
   | Docente ING-CIV | `docente.civ@ucb.edu.bo` | `Demo2026!` |
   | Estudiante ING-CIV | `estudiante.civ@ucb.edu.bo` | `Demo2026!` |
   | Tutor | `tutor@empresa-demo.com` | `Demo2026!` |

4. No reiniciar el volumen durante la demo.

## 1. Introducción (1 minuto)

Mencionar:

- Dos repositorios: backend ASP.NET Core y frontend Angular.
- PostgreSQL con un schema por módulo (9 schemas, 18 tablas).
- Monolito modular: módulos con fronteras, un solo despliegue.
- Alcance del 25 %: autenticación, administración, configuración multicarrera,
  empresas/tutores y prácticas.

## 2. Administrador (2–3 minutos)

1. Iniciar sesión como administrador.
2. Mostrar el menú: **Carreras, Usuarios, Empresas** (no aparece
   “Configuración”: el administrador no gestiona requisitos académicos).
3. **Carreras y periodos:** mostrar ING-SIS e ING-CIV y el periodo 2027-1.
4. **Usuarios:** mostrar los perfiles y su carrera. Señalar que el tutor usa
   correo externo y que el resto usa `@ucb.edu.bo`.
5. **Empresas:** abrir “Empresa Demo S.R.L.” y mostrar el tutor vinculado.

Frase clave: *“El administrador crea la estructura; no define los requisitos de
cada carrera.”*

## 3. Docente encargado: configuración (2 minutos)

1. Cerrar sesión e ingresar como `docente@ucb.edu.bo`.
2. Abrir **Configuración**.
3. Mostrar ING-SIS / 2027-1:
   - versión vigente **v1**;
   - 480 horas;
   - 3 requisitos documentales;
   - 2 criterios de evaluación.
4. Abrir “Ver detalle” y recorrer requisitos y criterios.
5. Explicar el versionado: una vigente y un borrador como máximo; una
   configuración vigente no se edita, se crea otra versión.

Frase clave: *“Cada carrera configura su propio proceso; el sistema no está
hecho a la medida de una sola.”*

## 4. Estudiante: registro de práctica (3 minutos)

1. Cerrar sesión e ingresar como `estudiante@ucb.edu.bo`.
2. Abrir **Prácticas**: se ve la práctica demo en estado *Registrada*.
3. Pulsar **Registrar práctica**.
4. Completar:
   - carrera ING-SIS;
   - periodo 2027-1;
   - empresa “Empresa Demo S.R.L.”;
   - tutor “Tutor Demo”;
   - fechas futuras dentro del periodo (por ejemplo 15/03/2027 a 15/06/2027);
   - modalidad presencial.
5. Guardar y señalar la fila creada.
6. Explicar que las **480 horas** se copiaron de la configuración vigente en ese
   momento (snapshot).

## 5. Docente: seguimiento y aprobación (2 minutos)

1. Cerrar sesión e ingresar como docente.
2. Abrir **Prácticas**: solo ve las prácticas de ING-SIS.
3. En la práctica recién registrada:
   - **Asignar tutor** (si no se eligió antes).
   - **Aprobar**: pasa a *En curso* y queda registrado el docente.
4. Mencionar que el docente de ING-CIV no ve estas prácticas.

## 6. Tutor empresarial (1 minuto)

1. Cerrar sesión e ingresar como `tutor@empresa-demo.com`.
2. Abrir **Prácticas**: solo aparecen las prácticas que tiene asignadas.
3. Señalar que no puede crear ni aprobar prácticas.

## 7. Director de carrera (1 minuto)

1. Cerrar sesión e ingresar como `director@ucb.edu.bo`.
2. Menú: **Inicio, Prácticas, Configuración** (sin opciones de administración).
3. Abrir **Configuración** y luego “Ver detalle”: todo en modo lectura.
4. Abrir **Prácticas**: supervisión sin acciones de escritura.

Frase clave: *“El director supervisa; no opera el proceso.”*

## 8. Cierre (1 minuto)

- Seguridad: JWT de 15 minutos, refresh en cookie HttpOnly, rotación y
  detección de reutilización; permisos por rol y por carrera validados en el
  backend.
- Pruebas: 14 unitarias de backend, 1 de frontend y 15 funcionales de humo.
- Base reproducible desde cero con `docker compose down -v` y el seed.
- Siguiente etapa: gestión documental, seguimiento de horas, evaluaciones y
  analítica.

## Preguntas previsibles

| Pregunta | Respuesta breve |
|---|---|
| ¿Por qué un monolito modular? | Un solo despliegue, módulos con fronteras y menor complejidad operativa que microservicios. |
| ¿Qué pasa si cambian los requisitos? | Se crea una nueva versión; las prácticas conservan la configuración con la que nacieron. |
| ¿Cómo se evita que un docente vea otra carrera? | Claims `career_role` en el JWT + validación de carrera en cada endpoint. |
| ¿Dónde se guarda el refresh token? | Solo su hash en la base; el token viaja en cookie HttpOnly. |
| ¿Por qué el tutor tiene correo externo? | Es un actor externo; la restricción de dominio aplica a cuentas institucionales. |
| ¿Se puede usar en producción? | Falta la segunda etapa funcional y el endurecimiento de despliegue (HTTPS, secretos, almacenamiento documental). |
