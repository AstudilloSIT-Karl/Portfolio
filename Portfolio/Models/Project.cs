
using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class Project
    {
        public long ProjectId { get; set; }

        [Required]
        public long CourseId { get; set; }

        [Required(ErrorMessage = "Activity name is required.")]
        [StringLength(150)]
        public string ProjectName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select an activity category.")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select an academic period.")]
        public string Period { get; set; } = "Prelims";

        public string? Description { get; set; }

        [Url(ErrorMessage = "Please enter a valid video URL.")]
        public string? VideoUrl { get; set; }

        // Navigation property
        public Course? Course { get; set; }

        // One project can have many images.
        public ICollection<ProjectImage> Images { get; set; }
            = new List<ProjectImage>();
    }
}
