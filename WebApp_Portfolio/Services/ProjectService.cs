/*
 * ProjectService.cs - Service class for Project data access
 * 
 * WHAT IS A SERVICE?
 * A service is a class that handles business logic and data access.
 * Benefits:
 * - Keeps PageModel classes clean and focused
 * - Reusable across multiple pages
 * - Easy to test and maintain
 * - Follows the Single Responsibility Principle
 * 
 * DEPENDENCY INJECTION:
 * The DbContext is "injected" through the constructor.
 * ASP.NET Core automatically provides the correct instance.
 */

using Microsoft.EntityFrameworkCore;
using WebApp_Portfolio.Data;
using WebApp_Portfolio.Models;

namespace WebApp_Portfolio.Services
{
    public class ProjectService
    {
        // The database context - injected via constructor
        private readonly ApplicationDbContext _context;

        // Constructor - receives the DbContext from dependency injection
        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        /*
         * GetAllProjectsAsync - Get all published projects, sorted by year (newest first)
         * 
         * ASYNC/AWAIT:
         * Database operations should be async to not block the web server.
         * - ToListAsync() returns a Task<List<Project>>
         * - await pauses until the database responds
         * - The method returns List<Project> after awaiting
         */
        public async Task<List<Project>> GetAllProjectsAsync()
        {
            return await _context.Projects
                .Where(p => p.IsPublished)           // Only published projects
                .OrderByDescending(p => p.Year)      // Newest first
                .ThenBy(p => p.DisplayOrder)         // Then by display order
                .ThenBy(p => p.Title)                // Then alphabetically
                .ToListAsync();
        }

        /*
         * GetFeaturedProjectsAsync - Get projects for home page display
         * 
         * Uses IsPublished and DisplayOrder to determine featured projects.
         * Projects with lower DisplayOrder values appear first.
         */
        public async Task<List<Project>> GetFeaturedProjectsAsync(int count = 2)
        {
            return await _context.Projects
                .Where(p => p.IsPublished)           // Only published projects
                .OrderBy(p => p.DisplayOrder)        // Lower display order = more featured
                .ThenByDescending(p => p.Year)       // Then newest first
                .Take(count)                          // Limit to specified count
                .ToListAsync();
        }

        /*
         * GetProjectByIdAsync - Get a single project by its ID
         */
        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            return await _context.Projects.FindAsync(id);
        }

        /*
         * CreateProjectAsync - Add a new project to the database
         */
        public async Task<Project> CreateProjectAsync(Project project)
        {
            project.CreatedAt = DateTime.UtcNow;
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();       // Save changes to database
            return project;
        }

        /*
         * UpdateProjectAsync - Update an existing project
         */
        public async Task UpdateProjectAsync(Project project)
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync();
        }

        /*
         * DeleteProjectAsync - Remove a project from the database
         */
        public async Task DeleteProjectAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
        }
    }
}
