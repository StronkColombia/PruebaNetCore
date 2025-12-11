Arquitectura:

Decisión: Arquitectura Limpia/Por Capas.

Justificación: Se separaron las responsabilidades en proyectos: TaskAPI (Presentación/Controladores), TaskNegocio (Lógica), TaskDATA (Persistencia/DbContext) y TaskEntidades (Modelos/DTOs). Esto garantiza código limpio, modular y facilita las pruebas.

Base de Datos:

Decisión: Entity Framework Core In-Memory.

Justificación: Elegida para simplificar la configuración y la ejecución del proyecto, eliminando la dependencia de SQL Server o Docker. Los datos iniciales (prueba@mail.com) se cargan mediante seed data.

Autenticación:

Decisión: JWT Bearer Authentication.

Justificación: Implementada utilizando Microsoft.AspNetCore.Authentication.JwtBearer y configurando la validación del token en Program.cs mediante claves (Issuer, Audience, Key) cargadas desde appsettings.json.

Validación y DTOs:

Decisión: Data Annotations y DTOs.

Justificación: La validación se realiza utilizando [Required], [MaxLength], etc., en los modelos DTO, asegurando la validación de datos en el backend antes de llegar a la lógica de negocio.

Documentación:

Decisión: Swagger/OpenAPI.

Justificación: Se implementó para facilitar la prueba de los endpoints de la API  

**********************************************************************************************************

El .gitignore es personalizado (por ejemplo, incluye carpetas especiales, archivos sensibles o configuraciones específicas).

**********************************************************************************************************

Usuario de prueba: pruebaapi@mail.com
password: StronkPrueba