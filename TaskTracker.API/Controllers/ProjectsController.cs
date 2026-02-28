//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TaskTracker.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class ProjectsController : ControllerBase
//    {
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.API.Models; // Ensure this matches your DbContext namespace
using TaskTracker.API.DTOs;

namespace TaskTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly TaskTrackerDbContext _context;

        public ProjectsController(TaskTrackerDbContext context)
        {
            _context = context;
        }

        // GET: api/projects
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectResponseDto>>> GetProjects()
        {
            // We use .Select() to directly map the database data to our safe DTO
            var projects = await _context.Projects
                .Include(p => p.CreatedBy) // Join with Users table
                .Select(p => new ProjectResponseDto
                {
                    ProjectId = p.ProjectId,
                    ProjectName = p.ProjectName,
                    Description = p.Description,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    CreatedByFullName = p.CreatedBy.FullName
                })
                .ToListAsync();

            return Ok(projects);
        }

        // POST: api/projects
        [HttpPost]
        public async Task<ActionResult<ProjectResponseDto>> CreateProject(CreateProjectDto projectDto)
        {
            var project = new Project
            {
                ProjectName = projectDto.ProjectName,
                Description = projectDto.Description,
                StartDate = projectDto.StartDate,
                EndDate = projectDto.EndDate,
                CreatedById = projectDto.CreatedById
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return StatusCode(201, "Project Created Successfully");
        }
    }
}