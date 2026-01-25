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
        private readonly IWebHostEnvironment _environment;

        public AboutModel(SkillService skillService, IWebHostEnvironment environment)
        {
            _skillService = skillService;
            _environment = environment;
        }

        public List<Skill> Skills { get; set; } = new();
        public List<ToolImage> ToolImages { get; set; } = new();

        public async Task OnGetAsync()
        {
            Skills = await _skillService.GetAboutPageSkillsAsync();
            LoadToolImages();
        }

        private void LoadToolImages()
        {
            var toolsPath = Path.Combine(_environment.WebRootPath, "images", "tools-languages");
            
            if (Directory.Exists(toolsPath))
            {
                var imageExtensions = new[] { ".png", ".jpg", ".jpeg", ".gif", ".svg", ".webp" };
                var files = Directory.GetFiles(toolsPath)
                    .Where(f => imageExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                    .OrderBy(f => f);

                foreach (var file in files)
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    var extension = Path.GetExtension(file);
                    
                    // Convert filename to display name (e.g., "azure-sql" -> "Azure SQL")
                    var displayName = string.Join(" ", 
                        fileName.Split('-', '_')
                            .Select(word => char.ToUpperInvariant(word[0]) + word[1..]));

                    ToolImages.Add(new ToolImage
                    {
                        FileName = Path.GetFileName(file),
                        DisplayName = displayName,
                        Path = $"~/images/tools-languages/{Path.GetFileName(file)}"
                    });
                }
            }
        }
    }

    public class ToolImage
    {
        public string FileName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
    }
}