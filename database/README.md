# Base de datos

Scripts SQL auxiliares, datos de prueba y documentación del esquema.

- El esquema se genera con migraciones de EF Core.
- Las migraciones viven junto al `DbContext` (se define en la etapa 1).
- Convención: un schema PostgreSQL por módulo (`identity`, `users`, `careers`,
  `internships`, …).

No versionar volcados con datos personales reales.
