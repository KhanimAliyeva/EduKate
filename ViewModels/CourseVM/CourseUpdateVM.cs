using System.ComponentModel.DataAnnotations;

namespace EduKate.ViewModels.CourseVM
{
    public class CourseUpdateVM
    {

        [Required]
        public int Id { get; set; }

        [Required, MaxLength(256)]
        public string Name { get; set; }

        [Required]
        public int TeacherId { get; set; }

        [Required]
        public float Rating { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
