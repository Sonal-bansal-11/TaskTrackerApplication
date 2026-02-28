//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TaskTracker.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class TasksController : ControllerBase
//    {
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.API.DTOs;
using TaskTracker.API.Models;

namespace TaskTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly TaskTrackerDbContext _context;

        public TasksController(TaskTrackerDbContext context)
        {
            _context = context;
        }

        // GET: api/tasks/project/5 (Custom API 1: Get tasks for a specific project)
        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTasksByProject(int projectId)
        {
            var tasks = await _context.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedTo)
                .Where(t => t.ProjectId == projectId)
                .Select(t => new TaskResponseDto
                {
                    TaskId = t.TaskId,
                    Title = t.Title,
                    Description = t.Description,
                    Priority = t.Priority,
                    Status = t.Status,
                    DueDate = t.DueDate,
                    ProjectName = t.Project.ProjectName,
                    AssignedToFullName = t.AssignedTo != null ? t.AssignedTo.FullName : "Unassigned"
                })
                .ToListAsync();

            return Ok(tasks);
        }

        // GET: api/tasks/assigned/3 (Custom API 2: Get tasks for a specific employee)
        [HttpGet("assigned/{userId}")]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetTasksForUser(int userId)
        {
            var tasks = await _context.Tasks
                .Include(t => t.Project)
                .Where(t => t.AssignedToId == userId)
                .Select(t => new TaskResponseDto
                {
                    TaskId = t.TaskId,
                    Title = t.Title,
                    Description = t.Description,
                    Priority = t.Priority,
                    Status = t.Status,
                    DueDate = t.DueDate,
                    ProjectName = t.Project.ProjectName,
                    AssignedToFullName = "You"
                })
                .ToListAsync();

            return Ok(tasks);
        }

        // POST: api/tasks
        [HttpPost]
        public async Task<ActionResult> CreateTask(CreateTaskDto taskDto)
        {
            var task = new Models.Task // Fully qualifying to avoid namespace clash with System.Threading.Tasks
            {
                ProjectId = taskDto.ProjectId,
                Title = taskDto.Title,
                Description = taskDto.Description,
                Priority = taskDto.Priority,
                DueDate = taskDto.DueDate,
                CreatedById = taskDto.CreatedById,
                AssignedToId = taskDto.AssignedToId,
                Status = "Pending" // Default status
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return StatusCode(201, "Task Created Successfully");
        }

        // PATCH: api/tasks/5/status (Custom API 3: Quick status update)
        [HttpPatch("{taskId}/status")]
        public async Task<IActionResult> UpdateTaskStatus(int taskId, [FromBody] string newStatus)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            if (task == null) return NotFound("Task not found.");

            task.Status = newStatus;
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Status updated to " + newStatus });
        }
    }
}