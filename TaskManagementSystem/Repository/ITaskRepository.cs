using TaskManagementSystem.DTOs;
using TaskManagementSystem.Helper;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Repository
{
    public interface ITaskRepository
    {
      

        Task<TaskItem> GetByIdAsync(int id);

        Task AddAsync(TaskItem task);

        Task UpdateAsync(TaskItem task);

        Task DeleteAsync(int id);

        Task<IEnumerable<TaskItem>> GetUserTasks(string userId);

        Task<PagedResult<TaskItem>> GetTasks(string userId, PaginationParams pagination, TaskFilterDTO filter);
    }
}
