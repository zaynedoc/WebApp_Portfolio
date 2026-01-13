/*
 * Index.cshtml.cs - The "CODE-BEHIND" for the Home Page
 * 
 * NOW WITH DATABASE INTEGRATION!
 * This file loads data from the database using services.
 * The data is then available in the Razor view via Model.PropertyName
 */

using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages
{
    public class IndexModel : PageModel
    {
        /*
         * DEPENDENCY INJECTION
         * 
         * These services are "injected" via the constructor.
         * ASP.NET Core automatically provides instances based on what we
         * registered in Program.cs with builder.Services.AddScoped<>().
         * 
         * The readonly keyword means these can only be set in the constructor.
         * The underscore prefix (_) is a convention for private fields.
         */
        private readonly ProjectService _projectService;
        private readonly BlogService _blogService;
        private readonly SkillService _skillService;

        // Constructor - receives services from dependency injection
        public IndexModel(
            ProjectService projectService,
            BlogService blogService,
            SkillService skillService)
        {
            _projectService = projectService;
            _blogService = blogService;
            _skillService = skillService;
        }

        /*
         * PUBLIC PROPERTIES - Accessible in the Razor view via Model.PropertyName
         * 
         * In Index.cshtml, you can use:
         *   @foreach (var project in Model.FeaturedProjects) { ... }
         *   @foreach (var post in Model.RecentPosts) { ... }
         *   @foreach (var skill in Model.Skills) { ... }
         */
        public List<Project> FeaturedProjects { get; set; } = new();
        public List<BlogPost> RecentPosts { get; set; } = new();
        public List<Skill> Skills { get; set; } = new();

        /*
         * OnGetAsync() - Runs when someone visits this page via HTTP GET
         * 
         * ASYNC VERSION:
         * - Named OnGetAsync (not OnGet) because it uses async/await
         * - Returns Task instead of void
         * - Uses await for database calls
         * 
         * The data loaded here becomes available in the Razor view.
         */
        public async Task OnGetAsync()
        {
            // Load featured projects for "Selected Work" section (2 projects)
            FeaturedProjects = await _projectService.GetFeaturedProjectsAsync(2);
            
            // Load recent blog posts for "Latest Posts" section (3 posts)
            RecentPosts = await _blogService.GetRecentPostsAsync(3);
            
            // Load skills for "Skills & Technologies" section
            Skills = await _skillService.GetHomePageSkillsAsync();
        }
    }
}
