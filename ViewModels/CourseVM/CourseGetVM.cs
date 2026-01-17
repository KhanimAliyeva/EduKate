using EduKate.Models;
using System.ComponentModel.DataAnnotations;

namespace EduKate.ViewModels.CourseVM
{
    public class CourseGetVM
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string TeacherName { get; set; }

        public float Rating { get; set; }

        public string ImageUrl { get; set; }
    }
}
