using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Interfaces;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services
{
    public class ProjectService : IProjectService
    {
        private readonly TaskManagerDbContext _context;
        private readonly ILogger<ProjectService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ProjectService(TaskManagerDbContext context, ILogger<ProjectService> logger, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        private int GetCurrentUserId()
        {
            var userValue = _httpContextAccessor.HttpContext?
                .User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userValue, out var userId))
            {
                throw new UnauthorizedAccessException("The authenticated user's ID could not be determined.");
            }

            return userId;
        }

        public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto)
        {
            var userId = GetCurrentUserId();

            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                UserId = userId
            };

            _context.Projects.Add(project);

            // Commit changes to a database
            await _context.SaveChangesAsync();

            _logger.LogInformation("Project {ProjectId} created by user {UserId}", project.Id, userId);

            await _context.Projects.Entry(project)
                .Reference(p => p.User)
                .LoadAsync();

            return new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                CreatedAt = project.CreatedAt,
                Owner = new UserSummaryDto
                {
                    Id = project.User.Id,
                    Name = project.User.Name,
                    Email = project.User.Email
                }
            };
        }

        public async Task<List<ProjectDto>> GetProjectsAsync()
        {
            var userId = GetCurrentUserId();

            var projects = await _context.Projects
                .Where(p => p.UserId == userId)
                .Include(p => p.User)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.Status)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.Priority)
                .ToListAsync();

            var projectsDto = projects.Select(project => new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                CreatedAt = project.CreatedAt,
                Owner = new UserSummaryDto
                {
                    Id = project.User.Id,
                    Name = project.User.Name,
                    Email = project.User.Email
                },
                Tasks = project.Tasks.Select(task => new TaskSummaryDto
                {
                    Id = task.Id,
                    Title = task.Title,
                    DueDate = task.DueDate,
                    CreatedAt = task.CreatedAt,
                    Status = new TaskStatusSummaryDto
                    {
                        Name = task.Status.Name
                    },
                    Priority = new TaskPrioritySummaryDto
                    {
                        Name = task.Priority.Name
                    }
                }).ToList()
            }).ToList();

            return projectsDto;
        }

        public async Task<ProjectDto?> GetProjectAsync(int id)
        {
            var userId = GetCurrentUserId();

            var project = await _context.Projects
                .Where(p => p.Id == id && p.UserId == userId)
                .Include(p => p.User)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.Status)
                .Include(p => p.Tasks)
                    .ThenInclude(t => t.Priority)
                .FirstOrDefaultAsync();

            if (project is null)
            {
                return null;
            }

            return new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                CreatedAt = project.CreatedAt,
                Owner = new UserSummaryDto
                {
                    Id = project.User.Id,
                    Name = project.User.Name,
                    Email = project.User.Email
                },
                Tasks = project.Tasks.Select(t => new TaskSummaryDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    DueDate = t.DueDate,
                    CreatedAt = t.CreatedAt,
                    Status = new TaskStatusSummaryDto
                    {
                        Name = t.Status.Name
                    },
                    Priority = new TaskPrioritySummaryDto
                    {
                        Name = t.Priority.Name
                    }
                }).ToList()
            };
        }

        public async Task<bool> UpdateProjectAsync(int id, UpdateProjectDto dto)
        {
            var userId = GetCurrentUserId();

            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (project is null)
            {
                return false;
            }

            if (dto.Name is not null)
            {
                project.Name = dto.Name;
            }

            if (dto.Description is not null)
            {
                project.Description = dto.Description;
            }

            // Commit changes to a database
            await _context.SaveChangesAsync();

            _logger.LogInformation("Project {ProjectId} updated by user {UserId}", id, userId);

            // Project updated successfully
            return true;
        }

        public async Task<bool> DeleteProjectAsync(int id)
        {
            var userId = GetCurrentUserId();

            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

            if (project is null)
            {
                return false;
            }

            _context.Projects.Remove(project);

            // Commit changes to a database
            await _context.SaveChangesAsync();

            _logger.LogInformation("Project {ProjectId} deleted by user {UserId}", id, userId);

            // Project deleted successfully
            return true;
        }
    }
}