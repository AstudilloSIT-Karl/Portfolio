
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

        // Get all projects with their courses and images
        public async Task<List<Project>> GetAllAsync()
        {
            return await _context.Projects
                .Include(p => p.Course)
                .Include(p => p.Images)
                .ToListAsync();
        }

        // Get one project by ID
        public async Task<Project?> GetByIdAsync(long id)
        {
            return await _context.Projects
                .Include(p => p.Course)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.ProjectId == id);
        }

        // Add a new project
        public async Task AddAsync(Project project)
        {
            _context.Projects.Add(project);

            await _context.SaveChangesAsync();
        }

        // Update an existing project
        public async Task UpdateAsync(Project project)
        {
            _context.Projects.Update(project);

            await _context.SaveChangesAsync();
        }

        // Delete a project
        public async Task DeleteAsync(long id)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.ProjectId == id);

            if (project != null)
            {
                _context.Projects.Remove(project);

                await _context.SaveChangesAsync();
            }
        }

        // Save an uploaded image record
        public async Task AddImageAsync(ProjectImage image)
        {
            _context.ProjectImages.Add(image);

            await _context.SaveChangesAsync();
        }
    }
}
