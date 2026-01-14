using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin
{
    /// <summary>
    /// Admin Dashboard - Shows overview of content and quick links to manage content.
    /// 
    /// AUTHORIZATION:
    /// This page requires the "Admin" role.
    /// Authorization is configured globally in Program.cs for the /Admin folder.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly BlogService _blogService;
        private readonly ProjectService _projectService;
        private readonly ContactService _contactService;

        public IndexModel(BlogService blogService, ProjectService projectService, ContactService contactService)
        {
            _blogService = blogService;
            _projectService = projectService;
            _contactService = contactService;
        }

        // Dashboard statistics
        public int TotalBlogPosts { get; set; }
        public int PublishedBlogPosts { get; set; }
        public int DraftBlogPosts { get; set; }
        public int TotalProjects { get; set; }
        public int UnreadMessages { get; set; }

        public async Task OnGetAsync()
        {
            // Get blog statistics
            var allPosts = await _blogService.GetAllPostsAsync();
            TotalBlogPosts = allPosts.Count;
            PublishedBlogPosts = allPosts.Count(p => p.IsPublished);
            DraftBlogPosts = allPosts.Count(p => !p.IsPublished);

            // Get project count
            var allProjects = await _projectService.GetAllProjectsAsync();
            TotalProjects = allProjects.Count;

            // Get unread message count
            var messages = await _contactService.GetAllMessagesAsync();
            UnreadMessages = messages.Count(m => !m.IsRead);
        }
    }
}