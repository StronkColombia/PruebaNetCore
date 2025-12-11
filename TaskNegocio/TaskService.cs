// TaskNegocio/TaskService.cs

using Microsoft.EntityFrameworkCore;
using TaskDATA;
using TaskEntidades;
using TaskInterface;

namespace TaskNegocio
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- CRUD Implementation ---

        public async Task<TaskItem> AddAsync(TaskItem task)
        {
            task.CreatedDate = DateTime.UtcNow;
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var task = await GetByIdAsync(id, userId);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync(int userId, string? filterStatus)
        {
            var query = _context.Tasks.Where(t => t.UserId == userId).AsQueryable();

             if (filterStatus?.ToLower() == "completed")
            {
                query = query.Where(t => t.IsCompleted);
            }
            else if (filterStatus?.ToLower() == "pending")
            {
                query = query.Where(t => !t.IsCompleted);
            }

            return await query.ToListAsync();
        }

        // Implementación de otros métodos CRUD...

        // --- Operaciones Específicas ---

        public async Task<bool> UpdateAsync(int id, int userId, TaskUpdateDto dto)
        {
            // 1. Buscar la tarea por ID Y verificar la propiedad del usuario
            var task = await _context.Tasks
                                     .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (task == null)
            {
                // Tarea no encontrada o no pertenece a este usuario
                return false;
            }

            // 2. Aplicar las actualizaciones desde el DTO
            task.Title = dto.Title;
            task.IsCompleted = dto.IsCompleted; // Se permite actualizar el estado aquí también

            try
            {
                // 3. Guardar los cambios
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            { 
                if (!_context.Tasks.Any(e => e.Id == id))
                {
                    return false;
                }
                throw;
            }
        }

        // --- Dashboard Implementation ---

        public async Task<TaskMetricsDto> GetMetricsAsync(int userId)
        {
            var tasks = await _context.Tasks.Where(t => t.UserId == userId).ToListAsync();

            return new TaskMetricsDto
            {
                 TotalTasks = tasks.Count, // Número total de tareas [cite: 32]
                CompletedTasks = tasks.Count(t => t.IsCompleted), // Número de tareas completadas [cite: 33]
               PendingTasks = tasks.Count(t => !t.IsCompleted) // Número de tareas pendientes [cite: 34]
            };
        }

        public Task<TaskItem?> GetByIdAsync(int id, int userId)
        {
            throw new NotImplementedException();
        }
         

        public Task<bool> ToggleStatusAsync(int id, int userId, bool isCompleted)
        {
            throw new NotImplementedException();
        }
    }
}