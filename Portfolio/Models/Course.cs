
using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class Course
    {
        public long CourseId { get; set; }

        [Required(ErrorMessage = "Course code is required.")]
        [StringLength(30)]
        public string CourseCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course name is required.")]
        [StringLength(150)]
        public string CourseName { get; set; } = string.Empty;

        public string? Description { get; set; }

        // One course can have many projects.
        public ICollection<Project> Projects { get; set; }
            = new List<Project>();
    }
}
