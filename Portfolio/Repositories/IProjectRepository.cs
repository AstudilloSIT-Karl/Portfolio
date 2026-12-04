
using Portfolio.Models;

namespace Portfolio.Repositories
{
    public interface IProjectRepository
    {
        Task<List<Project>> GetAllAsync();

        Task<Project?> GetByIdAsync(long id);

        Task AddAsync(Project project);

        Task UpdateAsync(Project project);

        Task DeleteAsync(long id);

        Task AddImageAsync(ProjectImage image);
    }
}
