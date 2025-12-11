 
using Xunit;
using Microsoft.EntityFrameworkCore;
using TaskEntidades;
using TaskNegocio;
using TaskDATA;  

public class TaskServiceTests
{
 
    private ApplicationDbContext GetInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        var context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();  
        return context;
    }

    [Fact]
    public async Task GetMetricsAsync_ShouldReturnCorrectCountsForSpecificUser()
    {
        // Arrange
        const int userId = 1;
        var context = GetInMemoryDbContext("TestMetricsDb");

        // Datos iniciales para el usuario 1
        context.Tasks.AddRange(new List<TaskItem>
        {
            new TaskItem { Id = 1, UserId = userId, IsCompleted = true, Title = "Done" },
            new TaskItem { Id = 2, UserId = userId, IsCompleted = false, Title = "Pending 1" },
            new TaskItem { Id = 3, UserId = userId, IsCompleted = false, Title = "Pending 2" },
            new TaskItem { Id = 4, UserId = 99, IsCompleted = true, Title = "Other User Task" }  
        });
        await context.SaveChangesAsync();

        var service = new TaskService(context);  

        // Act
        TaskMetricsDto metrics = await service.GetMetricsAsync(userId);

        // Assert
        Assert.Equal(3, metrics.TotalTasks);        
        Assert.Equal(1, metrics.CompletedTasks);
        Assert.Equal(2, metrics.PendingTasks);
    }
}