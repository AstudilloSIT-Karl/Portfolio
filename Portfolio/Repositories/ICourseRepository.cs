
using Portfolio.Models;

namespace Portfolio.Repositories
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllAsync();

        Task<Course?> GetByIdAsync(long id);

        Task AddAsync(Course course);

        Task UpdateAsync(Course course);

        Task DeleteAsync(long id);
    }
}
