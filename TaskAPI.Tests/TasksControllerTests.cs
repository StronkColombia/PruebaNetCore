 
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using TaskEntidades;
using TaskInterface; 

public class TasksControllerTests
{
    [Fact]
    public async Task CreateTask_ShouldCallServiceAndReturnCreatedAtAction()
    { 
        const int expectedUserId = 1;
         
        var mockTaskService = new Mock<ITaskService>();
        mockTaskService.Setup(s => s.AddAsync(It.IsAny<TaskItem>()))
                       .ReturnsAsync((TaskItem t) =>
                       {
                           t.Id = 10;
                           return t;
                       });

        // Inicializar el DTO que enviaría el cliente
        var createDto = new TaskCreateDto { Title = "Nueva tarea de prueba" };
         
        var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
        {
            new Claim(ClaimTypes.NameIdentifier, expectedUserId.ToString()),
        }));
         
        var controller = new TasksController(mockTaskService.Object);
         
        controller.ControllerContext = new ControllerContext()
        {
            HttpContext = new DefaultHttpContext() { User = user }
        };

        // ACT (Ejecución del Método a Probar)
        var result = await controller.CreateTask(createDto);

        // ASSERT (Verificación de Resultados)
         
        Assert.IsType<CreatedAtActionResult>(result.Result);
         
        mockTaskService.Verify(s => s.AddAsync(
            It.Is<TaskItem>(t => t.Title == createDto.Title && t.UserId == expectedUserId)),
            Times.Once);
    }

 
}