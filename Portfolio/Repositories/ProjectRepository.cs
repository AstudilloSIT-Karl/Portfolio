
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly PortfolioDbContext _context;

        public ProjectRepository(PortfolioDbContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> GetAllAsync()
        {
            return await _context.Projects
                .AsNoTracking()
                .Include(p => p.Course)
                .Include(p => p.Images)
                .OrderBy(p => p.ProjectName)
                .ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(long id)
        {
            return await _context.Projects
                .Include(p => p.Course)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.ProjectId == id);
        }

        public async Task AddAsync(Project project)
        {
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Project project)
        {
            var existing = await _context.Projects
                .FirstOrDefaultAsync(p => p.ProjectId == project.ProjectId);

            if (existing == null)
                return;

            existing.CourseId = project.CourseId;
            existing.ProjectName = project.ProjectName;
            existing.Description = project.Description;
            existing.VideoUrl = project.VideoUrl;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.ProjectId == id);

            if (project == null)
                return;

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }
    }
}
