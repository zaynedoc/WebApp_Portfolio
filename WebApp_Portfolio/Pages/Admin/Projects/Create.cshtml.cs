using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Projects
{
    /// <summary>
    /// Admin Project Create - Form to create a new project.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ProjectService _projectService;
        private readonly ISecurityEventLogger _securityEventLogger;

        public CreateModel(ProjectService projectService, ISecurityEventLogger securityEventLogger)
        {
            _projectService = projectService;
            _securityEventLogger = securityEventLogger;
        }

        [BindProperty]
        public ProjectInput Input { get; set; } = new();

        [TempData]
        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
            // Initialize with defaults
            Input = new ProjectInput
            {
                Year = DateTime.Now.Year,
                IsPublished = true
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var project = new Project
            {
                Title = Input.Title,
                Description = Input.Description,
                ImageUrl = Input.ImageUrl,
                Year = Input.Year,
                EndYear = Input.EndYear,
                Tags = Input.Tags,
                GitHubUrl = Input.GitHubUrl,
                LiveUrl = Input.LiveUrl,
                IsPublished = Input.IsPublished,
                DisplayOrder = Input.DisplayOrder
            };

            try
            {
                await _projectService.CreateProjectAsync(project);
                await _securityEventLogger.LogAdminActionAsync(
                    SecurityEventType.AdminContentCreated,
                    User.Identity?.Name ?? "Unknown",
                    $"Created project: {project.Title}",
                    new Dictionary<string, string> { { "ProjectId", project.Id.ToString() } });
                TempData["SuccessMessage"] = $"Project '{project.Title}' has been created successfully.";
                return RedirectToPage("/Admin/Projects/Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to create project: {ex.Message}";
                return Page();
            }
        }

        /// <summary>
        /// Input model for creating a project.
        /// Separate from the entity to control what can be bound from the form.
        /// </summary>
        public class ProjectInput
        {
            [Required(ErrorMessage = "Title is required")]
            [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
            public string Title { get; set; } = string.Empty;

            [Required(ErrorMessage = "Description is required")]
            [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
            public string Description { get; set; } = string.Empty;

            [StringLength(500)]
            [Display(Name = "Image URL")]
            public string? ImageUrl { get; set; }

            [Required]
            [Range(1990, 2100, ErrorMessage = "Please enter a valid year")]
            public int Year { get; set; } = DateTime.Now.Year;

            [Display(Name = "End Year")]
            [Range(1990, 2100, ErrorMessage = "Please enter a valid year")]
            public int? EndYear { get; set; }

            [StringLength(500)]
            [Display(Name = "Tags (comma-separated)")]
            public string? Tags { get; set; }

            [StringLength(500)]
            [Url(ErrorMessage = "Please enter a valid URL")]
            [Display(Name = "GitHub URL")]
            public string? GitHubUrl { get; set; }

            [StringLength(500)]
            [Url(ErrorMessage = "Please enter a valid URL")]
            [Display(Name = "Live URL")]
            public string? LiveUrl { get; set; }

            [Display(Name = "Publish immediately")]
            public bool IsPublished { get; set; } = true;

            [Display(Name = "Display Order")]
            public int DisplayOrder { get; set; } = 0;
        }
    }
}
