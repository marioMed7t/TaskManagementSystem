using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManagementSystem.DTOs;
using TaskManagementSystem.Helper;
using TaskManagementSystem.Models;
using TaskManagementSystem.Repository;

namespace TaskManagementSystem.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository repo;

        public TasksController(ITaskRepository repo)
        {
            this.repo = repo;
        }

        // GET ALL TASKS FOR USER
        [HttpGet]
        public async Task<IActionResult> GetTasks(
 [FromQuery] PaginationParams pagination,
 [FromQuery] TaskFilterDTO filter)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await repo.GetTasks(userId, pagination, filter);

            return Ok(new ApiResponse<PagedResult<TaskItem>>
            {
                Success = true,
                Message = "Tasks retrieved successfully",
                Data = result
            });
        }
        // CREATE TASK
        [HttpPost]
        public async Task<IActionResult> CreateTask(CreateTaskDtO dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow,
                IsCompleted = false,
                UserId = userId
            };

            await repo.AddAsync(task);

            return Ok(new ApiResponse<TaskItem>
            {
                Success = true,
                Message = "Tasks created successfully",
                Data = task
            });
        }

        // UPDATE TASK
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, CreateTaskDtO dto)
        {
            var task = await repo.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            task.Title = dto.Title;
            task.Description = dto.Description;

            await repo.UpdateAsync(task);

            return Ok(new ApiResponse<TaskItem>
            {
                Success = true,
                Message = "Tasks updated successfully",
                Data = task
            });
        }

        // DELETE TASK
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await repo.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            await repo.DeleteAsync(id);

            return Ok(new ApiResponse<TaskItem>
            {
                Success = true,
                Message = "Tasks deleted successfully",
                Data = null
            });
        }

        // COMPLETE TASK
        [HttpPut("complete/{id}")]
        public async Task<IActionResult> CompleteTask(int id)
        {
            var task = await repo.GetByIdAsync(id);

            if (task == null)
                return NotFound();

            task.IsCompleted = true;

            await repo.UpdateAsync(task);

            return Ok(new ApiResponse<TaskItem>
            {
                Success = true,
                Message = "Tasks completed successfully",
                Data = task
            });

       
        }
    }
}
