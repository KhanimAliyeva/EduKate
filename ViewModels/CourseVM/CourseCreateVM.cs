using System.ComponentModel.DataAnnotations;

namespace EduKate.ViewModels.CourseVM
{
    public class CourseCreateVM
    {
        

        [Required, MaxLength(256)]
        public string Name { get; set; }

        [Required]
        public int TeacherId { get; set; }

        [Required]
        public float Rating { get; set; }

        [Required]
        public IFormFile ImageFile { get; set; }

    }
}
