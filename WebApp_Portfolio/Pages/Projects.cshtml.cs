/*
 * Projects.cshtml.cs - Code-behind for the Projects page
 * 
 * Loads all published projects from the database, sorted by year (newest first).
 */

using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages
{
    public class ProjectsModel : PageModel
    {
        private readonly ProjectService _projectService;

        public ProjectsModel(ProjectService projectService)
        {
            _projectService = projectService;
        }

        public List<Project> Projects { get; set; } = new();

        public async Task OnGetAsync()
        {
            Projects = await _projectService.GetAllProjectsAsync();
        }
    }
}