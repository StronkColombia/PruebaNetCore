TaskServiceTest

Esta prueba unitaria verifica que el método GetMetricsAsync de TaskService calcule correctamente el total de tareas, las completadas y las pendientes para un usuario específico.
Usa una base de datos InMemory para simular datos reales y asegura que el servicio filtre por usuario y retorne las métricas exactas.

TasksControllerTests
Esta prueba unitaria verifica que el método CreateTask del TasksController asigne correctamente el UserId desde los claims, invoque el servicio AddAsync con los datos esperados y retorne un CreatedAtActionResult.
Se utiliza un servicio simulado (Moq) para asegurar que el controlador llame al método correspondiente una única vez con la tarea construida correctamente.