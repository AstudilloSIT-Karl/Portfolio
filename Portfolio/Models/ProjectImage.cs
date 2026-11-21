
using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class ProjectImage
    {
        public long ImageId { get; set; }

        [Required]
        public long ProjectId { get; set; }

        [Required(ErrorMessage = "Image URL is required.")]
        [Url(ErrorMessage = "Please enter a valid image URL.")]
        public string ImageUrl { get; set; } = string.Empty;

        // Navigation property
        public Project? Project { get; set; }
    }
}
