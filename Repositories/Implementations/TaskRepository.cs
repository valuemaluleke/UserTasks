using Microsoft.EntityFrameworkCore;
using UsersTasksApi.Data;
using UsersTasksApi.Models;
using UsersTasksApi.Repositories.Interfaces;

namespace UsersTasksApi.Repositories.Implementations
{
    public class TaskRepository : GenericRepository<TaskItem>, ITaskRepository
    {
        public TaskRepository(AppDbContext db) : base(db) { }

        public async Task<IEnumerable<TaskItem>> GetExpiredAsync()
        {
            var now = DateTime.UtcNow;
            return await _db.Tasks.Where(t => t.DueDate != null && t.DueDate < now).ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetActiveAsync()
        {
            var now = DateTime.UtcNow;
            return await _db.Tasks.Where(t => t.DueDate == null || t.DueDate >= now).ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetFromDateAsync(DateTime fromDate)
        {
            return await _db.Tasks.Where(t => t.DueDate != null && t.DueDate >= fromDate).ToListAsync();
        }

        public async Task<IEnumerable<TaskItem>> GetByAssigneeAsync(int userId)
        {
            return await _db.Tasks.Where(t => t.AssigneeId == userId).ToListAsync();
        }
    }
}
