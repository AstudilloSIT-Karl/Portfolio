
using Microsoft.EntityFrameworkCore;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly PortfolioDbContext _context;

        public CourseRepository(PortfolioDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetAllAsync()
        {
            return await _context.Courses
                .AsNoTracking()
                .OrderBy(c => c.CourseName)
                .ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(long id)
        {
            return await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == id);
        }

        public async Task AddAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Course course)
        {
            var existing = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == course.CourseId);

            if (existing == null)
                return;

            existing.CourseCode = course.CourseCode;
            existing.CourseName = course.CourseName;
            existing.Description = course.Description;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
                return;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }
    }
}
