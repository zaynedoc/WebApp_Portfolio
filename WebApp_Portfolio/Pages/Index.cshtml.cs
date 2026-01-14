/*
 * Index.cshtml.cs - Code-behind for the Home Page
 * 
 * Loads featured projects, recent blog posts, and skills from the database.
 */

using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ProjectService _projectService;
        private readonly BlogService _blogService;
        private readonly SkillService _skillService;

        public IndexModel(
            ProjectService projectService,
            BlogService blogService,
            SkillService skillService)
        {
            _projectService = projectService;
            _blogService = blogService;
            _skillService = skillService;
        }

        public List<Project> FeaturedProjects { get; set; } = new();
        public List<BlogPost> RecentPosts { get; set; } = new();
        public List<Skill> Skills { get; set; } = new();

        public async Task OnGetAsync()
        {
            FeaturedProjects = await _projectService.GetAllProjectsAsync();
            RecentPosts = await _blogService.GetRecentPostsAsync(3);
            Skills = await _skillService.GetHomePageSkillsAsync();
        }
    }
}