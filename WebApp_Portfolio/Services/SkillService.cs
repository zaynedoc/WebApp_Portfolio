/*
 * SkillService.cs - Service class for Skill data access
 * 
 * Handles database operations for skills/technologies.
 * Skills are sorted by YearStarted (newest first), then DisplayOrder, then Name.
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

        public async Task<List<Skill>> GetAllSkillsAsync()
        {
            return await _context.Skills
                .Where(s => s.IsPublished)
                .OrderByDescending(s => s.YearStarted)
                .ThenBy(s => s.DisplayOrder)
                .ThenBy(s => s.Name)
                .ToListAsync();
        }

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

        public async Task<Dictionary<string, List<Skill>>> GetSkillsByCategoryAsync()
        {
            var skills = await GetAllSkillsAsync();

            return skills
                .GroupBy(s => s.Category)
                .OrderBy(g => g.Key)
                .ToDictionary(
                    g => g.Key,
                    g => g.ToList()
                );
        }

        public async Task<Dictionary<int, List<Skill>>> GetSkillsByYearAsync()
        {
            var skills = await GetAllSkillsAsync();

            return skills
                .GroupBy(s => s.YearStarted)
                .OrderByDescending(g => g.Key)
                .ToDictionary(
                    g => g.Key,
                    g => g.ToList()
                );
        }

        public async Task<Skill?> GetSkillByIdAsync(int id)
        {
            return await _context.Skills.FindAsync(id);
        }

        public async Task<List<Skill>> GetSkillsByCategoryNameAsync(string category)
        {
            return await _context.Skills
                .Where(s => s.IsPublished)
                .Where(s => s.Category == category)
                .OrderByDescending(s => s.YearStarted)
                .ThenBy(s => s.DisplayOrder)
                .ToListAsync();
        }

        public async Task<List<string>> GetCategoriesAsync()
        {
            return await _context.Skills
                .Where(s => s.IsPublished)
                .Select(s => s.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<int> GetSkillCountAsync()
        {
            return await _context.Skills.CountAsync(s => s.IsPublished);
        }

        public async Task<List<Skill>> GetAllSkillsForAdminAsync()
        {
            return await _context.Skills
                .OrderByDescending(s => s.YearStarted)
                .ThenBy(s => s.DisplayOrder)
                .ThenBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Skill> CreateSkillAsync(Skill skill)
        {
            _context.Skills.Add(skill);
            await _context.SaveChangesAsync();
            return skill;
        }

        public async Task UpdateSkillAsync(Skill skill)
        {
            _context.Skills.Update(skill);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSkillAsync(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill != null)
            {
                _context.Skills.Remove(skill);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ToggleHomePageVisibilityAsync(int id)
        {
            var skill = await _context.Skills.FindAsync(id);
            if (skill != null)
            {
                skill.ShowOnHomePage = !skill.ShowOnHomePage;
                await _context.SaveChangesAsync();
            }
        }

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