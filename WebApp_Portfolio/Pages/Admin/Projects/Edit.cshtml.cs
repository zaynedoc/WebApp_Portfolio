using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WebApp_Portfolio.Models;
using WebApp_Portfolio.Services;

namespace WebApp_Portfolio.Pages.Admin.Projects
{
    /// <summary>
    /// Admin Project Edit - Form to edit an existing project.
    /// </summary>
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ProjectService _projectService;
        private readonly ISecurityEventLogger _securityEventLogger;

        public EditModel(ProjectService projectService, ISecurityEventLogger securityEventLogger)
        {
            _projectService = projectService;
            _securityEventLogger = securityEventLogger;
        }

        [BindProperty]
        public ProjectInput Input { get; set; } = new();

        public int ProjectId { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            ProjectId = id;
            Input = new ProjectInput
            {
                Title = project.Title,
                Description = project.Description,
                ImageUrl = project.ImageUrl,
                Year = project.Year,
                EndYear = project.EndYear,
                Tags = project.Tags,
                GitHubUrl = project.GitHubUrl,
                LiveUrl = project.LiveUrl,
                IsPublished = project.IsPublished,
                DisplayOrder = project.DisplayOrder
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
            {
                ProjectId = id;
                return Page();
            }

            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            project.Title = Input.Title;
            project.Description = Input.Description;
            project.ImageUrl = Input.ImageUrl;
            project.Year = Input.Year;
            project.EndYear = Input.EndYear;
            project.Tags = Input.Tags;
            project.GitHubUrl = Input.GitHubUrl;
            project.LiveUrl = Input.LiveUrl;
            project.IsPublished = Input.IsPublished;
            project.DisplayOrder = Input.DisplayOrder;

            try
            {
                await _projectService.UpdateProjectAsync(project);
                await _securityEventLogger.LogAdminActionAsync(
                    SecurityEventType.AdminContentModified,
                    User.Identity?.Name ?? "Unknown",
                    $"Updated project: {project.Title}",
                    new Dictionary<string, string> { { "ProjectId", project.Id.ToString() } });
                TempData["SuccessMessage"] = $"Project '{project.Title}' has been updated successfully.";
                return RedirectToPage("/Admin/Projects/Index");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Failed to update project: {ex.Message}";
                ProjectId = id;
                return Page();
            }
        }

        /// <summary>
        /// Input model for editing a project.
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

            [Display(Name = "Published")]
            public bool IsPublished { get; set; } = true;

            [Display(Name = "Display Order")]
            public int DisplayOrder { get; set; } = 0;
        }
    }
}
