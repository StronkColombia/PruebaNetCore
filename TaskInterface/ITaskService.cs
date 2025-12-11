using TaskEntidades;

namespace TaskInterface
{
    public interface ITaskService
    {
        // CRUD Básico
        Task<IEnumerable<TaskItem>> GetAllAsync(int userId, string? filterStatus);
        Task<TaskItem?> GetByIdAsync(int id, int userId);
        Task<TaskItem> AddAsync(TaskItem task);
        Task<bool> DeleteAsync(int id, int userId);

        // Operaciones Específicas
        Task<bool> ToggleStatusAsync(int id, int userId, bool isCompleted);
        Task<TaskMetricsDto> GetMetricsAsync(int userId);
        Task<bool> UpdateAsync(int id, int userId, TaskUpdateDto dto);
    }
}