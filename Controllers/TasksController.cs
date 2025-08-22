using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsersTasksApi.DTOs;
using UsersTasksApi.Models;
using UsersTasksApi.Repositories.Interfaces;

namespace UsersTasksApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskRepository _tasks;
        private readonly IUserRepository _users;

        public TasksController(ITaskRepository tasks, IUserRepository users)
        {
            _tasks = tasks;
            _users = users;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetAll()
        {
            var list = await _tasks.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TaskItem>> Get(int id)
        {
            var task = await _tasks.GetByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<TaskItem>> Create([FromBody] CreateTaskRequest request)
        {
            if (request.AssigneeId.HasValue)
            {
                var user = await _users.GetByIdAsync(request.AssigneeId.Value);
                if (user == null) return BadRequest("Assignee not found.");
            }

            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                AssigneeId = request.AssigneeId,
                DueDate = request.DueDate?.ToUniversalTime()
            };
            await _tasks.AddAsync(task);
            return CreatedAtAction(nameof(Get), new { id = task.Id }, task);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest request)
        {
            if (id != request.Id) return BadRequest("ID mismatch");
            var existing = await _tasks.GetByIdAsync(id);
            if (existing == null) return NotFound();

            if (request.AssigneeId.HasValue)
            {
                var user = await _users.GetByIdAsync(request.AssigneeId.Value);
                if (user == null) return BadRequest("Assignee not found.");
            }

            existing.Title = request.Title;
            existing.Description = request.Description;
            existing.AssigneeId = request.AssigneeId;
            existing.DueDate = request.DueDate?.ToUniversalTime();

            await _tasks.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _tasks.GetByIdAsync(id);
            if (existing == null) return NotFound();
            await _tasks.DeleteAsync(existing);
            return NoContent();
        }

        // Filtering

        [HttpGet("expired")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetExpired()
        {
            var items = await _tasks.GetExpiredAsync();
            return Ok(items);
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetActive()
        {
            var items = await _tasks.GetActiveAsync();
            return Ok(items);
        }

        [HttpGet("from/{date}")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetFromDate(DateTime date)
        {
            var items = await _tasks.GetFromDateAsync(date.ToUniversalTime());
            return Ok(items);
        }

        [HttpGet("by-user/{userId:int}")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetByUser(int userId)
        {
            var items = await _tasks.GetByAssigneeAsync(userId);
            return Ok(items);
        }
    }
}
