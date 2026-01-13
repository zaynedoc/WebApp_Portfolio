/*
 * SkillService.cs - Service class for Skill data access
 * 
 * PURPOSE:
 * Handles database operations for skills/technologies.
 * Provides methods for fetching skills sorted by year (newest first).
 * 
 * SORTING STRATEGY:
 * Skills are sorted by:
 * 1. YearStarted (descending) - Newest skills first
 * 2. DisplayOrder (ascending) - Within same year, lower numbers first
 * 3. Name (ascending) - Alphabetically as final tiebreaker
 * 
 * This ensures your most recently learned skills appear at the top,
 * showing visitors what you're currently learning.
 */

using Microsoft.EntityFrameworkCore;
using WebApp_Portfolio.Data;
using WebApp_Portfolio.Models;

namespace WebApp_Portfolio.Services
{
    public class SkillService
    {
        private readonly ApplicationDbContext _context;

        public SkillService(ApplicationDbContext context)
        {
            _context = context;
        }

        /*
         * ========================================
         * PUBLIC READ METHODS
         * ========================================
         */

        /// <summary>
        /// Gets all published skills, sorted by year learned (newest first).
        /// 
        /// Used by: About page skills section
        /// </summary>
        public async Task<List<Skill>> GetAllSkillsAsync()
        {
            return await _context.Skills
                .Where(s => s.IsPublished)
                .OrderByDescending(s => s.YearStarted)    // Newest first
                .ThenBy(s => s.DisplayOrder)               // Then by custom order
                .ThenBy(s => s.Name)                       // Then alphabetically
                .ToListAsync();
        }

        /// <summary>
        /// Gets skills to display on the home page.
        /// Filters by ShowOnHomePage flag.
        /// 
        /// Used by: Index.cshtml (home page skills section)
        /// </summary>
        public async Task<List<Skill>> GetHomePageSkillsAsync()
        {
            return await _context.Skills
                .Where(s => s.IsPublished)
                .Where(s => s.ShowOnHomePage)
                .OrderByDescending(s => s.YearStarted)
                .ThenBy(s => s.DisplayOrder)
                .ThenBy(s => s.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Gets skills to display on the about page.
        /// Filters by ShowOnAboutPage flag.
        /// 
        /// Used by: About.cshtml (about page skills section)
        /// </summary>
        public async Task<List<Skill>> GetAboutPageSkillsAsync()
        {
            return await _context.Skills
                .Where(s => s.IsPublished)
                .Where(s => s.ShowOnAboutPage)
                .OrderByDescending(s => s.YearStarted)
                .ThenBy(s => s.DisplayOrder)
                .ThenBy(s => s.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Gets skills grouped by category.
        /// 
        /// Returns a dictionary like:
        /// {
        ///   "Language": [C#, Python, JavaScript],
        ///   "Framework": [ASP.NET Core, React],
        ///   "Database": [SQL, MongoDB]
        /// }
        /// 
        /// Useful for displaying skills in organized sections.
        /// </summary>
        public async Task<Dictionary<string, List<Skill>>> GetSkillsByCategoryAsync()
        {
            var skills = await GetAllSkillsAsync();

            return skills
                .GroupBy(s => s.Category)
                .OrderBy(g => g.Key)  // Sort categories alphabetically
                .ToDictionary(
                    g => g.Key,
                    g => g.ToList()
                );
        }

        /// <summary>
        /// Gets skills grouped by year.
        /// 
        /// Returns a dictionary like:
        /// {
        ///   2025: [ASP.NET Core, EF Core],
        ///   2024: [C#, Java],
        ///   2023: [SQL, Git]
        /// }
        /// 
        /// Useful for displaying a learning timeline.
        /// </summary>
        public async Task<Dictionary<int, List<Skill>>> GetSkillsByYearAsync()
        {
            var skills = await GetAllSkillsAsync();

            return skills
                .GroupBy(s => s.YearStarted)
                .OrderByDescending(g => g.Key)  // Newest year first
                .ToDictionary(
                    g => g.Key,
                    g => g.ToList()
                );
        }

        /// <summary>
        /// Gets a single skill by ID.
        /// </summary>
        public async Task<Skill?> GetSkillByIdAsync(int id)
        {
            return await _context.Skills.FindAsync(id);
        }

        /// <summary>
        /// Gets skills by category name.
        /// </summary>
        public async Task<List<Skill>> GetSkillsByCategoryNameAsync(string category)
        {
            return await _context.Skills
                .Where(s => s.IsPublished)
                .Where(s => s.Category == category)
                .OrderByDescending(s => s.YearStarted)
                .ThenBy(s => s.DisplayOrder)
                .ToListAsync();
        }

        /// <summary>
        /// Gets all unique categories that have at least one skill.
        /// </summary>
        public async Task<List<string>> GetCategoriesAsync()
        {
            return await _context.Skills
                .Where(s => s.IsPublished)
                .Select(s => s.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        /// <summary>
        /// Gets the total count of published skills.
        /// </summary>
        public async Task<int> GetSkillCountAsync()
        {
            return await _context.Skills.CountAsync(s => s.IsPublished);
        }

        /*
         * ========================================
         * WRITE METHODS (CRUD)
         * For admin functionality
         * ========================================
         */

        /// <summary>
        /// Creates a new skill.
        /// </summary>
        public async Task<Skill> CreateSkillAsync(Skill skill)
        {
            _context.Skills.Add(skill);
            await _context.SaveChangesAsync();
            return skill;
        }

        /// <summary>
        /// Updates an existing skill.
        /// </summary>
        public async Task UpdateSkillAsync(Skill skill)
        {
            _context.Skills.Update(skill);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Deletes a skill by ID.
        /// </summary>
        public async Task DeleteSkillAsync(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill != null)
            {
                _context.Skills.Remove(skill);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Toggles the ShowOnHomePage flag for a skill.
        /// </summary>
        public async Task ToggleHomePageVisibilityAsync(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill != null)
            {
                skill.ShowOnHomePage = !skill.ShowOnHomePage;
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Toggles the IsPublished flag for a skill.
        /// </summary>
        public async Task TogglePublishedAsync(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill != null)
            {
                skill.IsPublished = !skill.IsPublished;
                await _context.SaveChangesAsync();
            }
        }
    }
}
