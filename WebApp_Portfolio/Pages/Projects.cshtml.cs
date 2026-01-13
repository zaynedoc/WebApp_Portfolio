using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp_Portfolio.Pages
{
    public class ProjectsModel : PageModel
    {
        /*
         * OnGet() - Runs when the Projects page is requested
         * 
         * FUTURE DATABASE INTEGRATION:
         * When you add a database, you'll:
         * 1. Create a Project model class (in Models folder)
         * 2. Add a DbSet<Project> to your ApplicationDbContext
         * 3. Inject the DbContext here via constructor
         * 4. Load projects in OnGet():
         * 
         * Example:
         * 
         * public List<Project> Projects { get; set; }
         * 
         * private readonly ApplicationDbContext _context;
         * 
         * public ProjectsModel(ApplicationDbContext context)
         * {
         *     _context = context;
         * }
         * 
         * public void OnGet()
         * {
         *     Projects = _context.Projects
         *         .OrderByDescending(p => p.Date)
         *         .ToList();
         * }
         */
        public void OnGet()
        {
        }
    }
}
