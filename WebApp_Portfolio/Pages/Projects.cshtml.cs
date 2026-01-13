/*
 * Projects.cshtml.cs - Code-behind for the Projects page
 * 
 * NOW WITH DATABASE INTEGRATION!
 * Loads all projects from the database, sorted by year (newest first).
 */

using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages
{
    public class ProjectsModel : PageModel
    {
        private readonly ProjectService _projectService;

        // Constructor - receives ProjectService from dependency injection
        public ProjectsModel(ProjectService projectService)
        {
            _projectService = projectService;
        }

        // Property to hold the list of projects - accessible in Razor view as Model.Projects
        public List<Project> Projects { get; set; } = new();

        /*
         * OnGetAsync() - Runs when the Projects page is requested
         * Loads all projects from the database, sorted by year (newest first)
         */
        public async Task OnGetAsync()
        {
            Projects = await _projectService.GetAllProjectsAsync();
        }
    }
}
