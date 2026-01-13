/*
 * Index.cshtml.cs - The "CODE-BEHIND" for Index.cshtml
 * 
 * HOW RAZOR PAGES WORK:
 * - Each .cshtml page can have a matching .cshtml.cs file
 * - The .cshtml.cs file contains C# code that runs on the server
 * - The class inherits from PageModel
 * - Methods like OnGet() run when the page is requested
 * 
 * NAMING CONVENTION:
 * - Page: Index.cshtml
 * - Model: IndexModel (in Index.cshtml.cs)
 * - The @model directive in .cshtml connects them
 */

using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp_Portfolio.Pages
{
    public class IndexModel : PageModel
    {
        /*
         * OnGet() - Runs when someone visits this page via HTTP GET
         * 
         * This is where you would:
         * - Load data from a database
         * - Set up properties to display in the view
         * - Check user permissions
         * 
         * For now, it's empty because we're using static placeholder content.
         * Later, you'll add code here to fetch blog posts, projects, etc.
         */
        public void OnGet()
        {
            // Future: Load recent projects and blog posts from database
            // Example:
            // RecentProjects = _projectService.GetRecent(2);
            // RecentPosts = _blogService.GetRecent(3);
        }
    }
}
