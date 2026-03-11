using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.DTOs;
using TaskManagementSystem.Helper;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Repository
{
    public class TaskRepository :ITaskRepository
    {
        private readonly AppDbContext context;

        public TaskRepository(AppDbContext _context)
        {
            context = _context;
        }

        public async Task<IEnumerable<TaskItem>> GetUserTasks(string userId)
        {
            return await context.Tasks
                .Where(t => t.UserId == userId)
                .ToListAsync();
        }

 
        public async Task<TaskItem> GetByIdAsync(int id)
        {
            return await context.Tasks.FindAsync(id);
        }

        public async Task AddAsync(TaskItem task)
        {
            await context.Tasks.AddAsync(task);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TaskItem task)
        {
            context.Tasks.Update(task);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var task = await context.Tasks.FindAsync(id);

            if (task != null)
            {
                context.Tasks.Remove(task);
                await context.SaveChangesAsync();
            }
        }


        public async Task<PagedResult<TaskItem>> GetTasks(string userId, PaginationParams pagination, TaskFilterDTO filter)
        {
            var query = context.Tasks.Where(t => t.UserId == userId);

            if (filter.IsCompleted.HasValue)
                query = query.Where(t => t.IsCompleted == filter.IsCompleted);

            if (!string.IsNullOrEmpty(filter.Search))
                query = query.Where(t => t.Title.Contains(filter.Search));

            var totalCount = await query.CountAsync();

            var tasks = await query
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

            return new PagedResult<TaskItem>
            {
                PageNumber = pagination.PageNumber,
                PageSize = pagination.PageSize,
                TotalCount = totalCount,
                Data = tasks
            };
        }
    }
}
