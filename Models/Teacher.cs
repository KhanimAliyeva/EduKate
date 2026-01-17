using EduKate.Models.Common;

namespace EduKate.Models
{
    public class Teacher:BaseEntity
    {
        public string Name { get; set; }
     
        public ICollection<Course> Courses { get; set; }
    }
}
