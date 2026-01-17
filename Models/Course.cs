using EduKate.Models.Common;

namespace EduKate.Models
{
    public class Course:BaseEntity
    {
        public string Name { get; set; }

        public Teacher Teacher { get; set; }

        public int TeacherId { get; set; }

        public float Rating { get; set; }

        public string ImageUrl { get; set; }
    }
}
