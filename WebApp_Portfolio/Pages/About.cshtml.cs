/*
 * About.cshtml.cs - Code-behind for the About Page
 * 
 * Loads skills/technologies from the database for display.
 */

using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages
{
    public class AboutModel : PageModel
    {
        private readonly SkillService _skillService;

        public AboutModel(SkillService skillService)
        {
            _skillService = skillService;
        }

        public List<Skill> Skills { get; set; } = new();

        public async Task OnGetAsync()
        {
            Skills = await _skillService.GetAboutPageSkillsAsync();
        }
    }
}