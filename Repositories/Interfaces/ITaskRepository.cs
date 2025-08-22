using UsersTasksApi.Models;

namespace UsersTasksApi.Repositories.Interfaces
{
    public interface ITaskRepository : IGenericRepository<TaskItem>
    {
        Task<IEnumerable<TaskItem>> GetExpiredAsync();
        Task<IEnumerable<TaskItem>> GetActiveAsync();
        Task<IEnumerable<TaskItem>> GetFromDateAsync(DateTime fromDate);
        Task<IEnumerable<TaskItem>> GetByAssigneeAsync(int userId);
    }
}
