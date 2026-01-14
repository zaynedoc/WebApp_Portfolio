/*
 * About.cshtml.cs - The "CODE-BEHIND" for the About Page
 * 
 * NOW WITH DATABASE INTEGRATION!
 * Loads skills/technologies from the database using SkillService.
 * The data is then available in the Razor view via Model.Skills
 */

using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages
{
    public class AboutModel : PageModel
    {
        /*
         * DEPENDENCY INJECTION
         * 
         * SkillService is injected via the constructor.
         * ASP.NET Core automatically provides the instance based on what we
         * registered in Program.cs with builder.Services.AddScoped<>().
         */
        private readonly SkillService _skillService;

        public AboutModel(SkillService skillService)
        {
            _skillService = skillService;
        }

        /*
         * PUBLIC PROPERTIES - Accessible in the Razor view via Model.PropertyName
         * 
         * In About.cshtml, you can use:
         *   @foreach (var skill in Model.Skills) { ... }
         */
        public List<Skill> Skills { get; set; } = new();

        /*
         * OnGetAsync() - Runs when the About page is requested
         * 
         * Loads skills from the database for the Tools & Technologies section.
         * Uses GetAboutPageSkillsAsync() which filters by ShowOnAboutPage flag.
         */
        public async Task OnGetAsync()
        {
            // Load skills for "Tools & Technologies" section
            Skills = await _skillService.GetAboutPageSkillsAsync();
        }
    }
}
