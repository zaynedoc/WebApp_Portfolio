/*
 * ProjectService.cs - Service class for Project data access
 * 
 * Handles all database operations for portfolio projects including
 * fetching published/featured projects and CRUD operations.
 */

using Microsoft.EntityFrameworkCore;
using WebApp_Portfolio.Data;
using WebApp_Portfolio.Models;

namespace WebApp_Portfolio.Services
{
    public class ProjectService
    {
        private readonly ApplicationDbContext _context;

        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> GetAllProjectsAsync()
        {
            return await _context.Projects
                .Where(p => p.IsPublished)
                .OrderByDescending(p => p.Year)
                .ThenBy(p => p.DisplayOrder)
                .ThenBy(p => p.Title)
                .ToListAsync();
        }

        public async Task<List<Project>> GetAllProjectsForAdminAsync()
        {
            return await _context.Projects
                .OrderByDescending(p => p.Year)
                .ThenBy(p => p.DisplayOrder)
                .ThenBy(p => p.Title)
                .ToListAsync();
        }

        public async Task<List<Project>> GetFeaturedProjectsAsync(int count = 2)
        {
            return await _context.Projects
                .Where(p => p.IsPublished)
                .OrderBy(p => p.DisplayOrder)
                .ThenByDescending(p => p.Year)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            return await _context.Projects.FindAsync(id);
        }

        public async Task<Project> CreateProjectAsync(Project project)
        {
            project.CreatedAt = DateTime.UtcNow;
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
            return project;
        }

        public async Task UpdateProjectAsync(Project project)
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync();
        }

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