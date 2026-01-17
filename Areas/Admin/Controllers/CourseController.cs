using EduKate.Context;
using EduKate.Helpers;
using EduKate.Models;
using EduKate.ViewModels.CourseVM;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EduKate.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourseController(AppDbContext _context, IWebHostEnvironment _enviroment) : Controller
    {

        public IActionResult Index()
        {
            var courses = _context.Courses.Select(c => new CourseGetVM
            {
                Id = c.Id,
                Name = c.Name,
                ImageUrl = c.ImageUrl,
                TeacherName = c.Teacher.Name,
                Rating = c.Rating
            }).ToList();
            return View(courses);
        }

        public IActionResult Create()
        {
            SendTeachersWithViewBag();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseCreateVM vm)
        {
            SendTeachersWithViewBag();

            if (!ModelState.IsValid)
                return View(vm);

            if (!_context.Teachers.Any(t => t.Id == vm.TeacherId))
            {
                ModelState.AddModelError("TeacherId", "Teacher not found");
                return View(vm);
            }

            if (vm.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View(vm);
            }

            if (!vm.ImageFile.CheckSize(2) || !vm.ImageFile.CheckType("image/"))
            {
                ModelState.AddModelError("ImageFile", "Invalid image");
                return View(vm);
            }

            string folderPath = Path.Combine(_enviroment.WebRootPath, "assets", "img");
            string imagePath = vm.ImageFile.SaveFile(folderPath);

            Course course = new()
            {
                Name = vm.Name,
                Rating = vm.Rating,
                ImageUrl = imagePath,
                TeacherId = vm.TeacherId
            };

            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id)
        {
            var existCourse = _context.Courses.Find(id);
            if (existCourse is null)
            {
                return NotFound();
            }

            _context.Courses.Remove(existCourse);
            await _context.SaveChangesAsync();

            string folderPath = Path.Combine(_enviroment.WebRootPath, "assets", "img");
            string imagePath = Path.Combine(folderPath, existCourse.ImageUrl);
            if (System.IO.File.Exists(imagePath))
                System.IO.File.Delete(imagePath);

            return RedirectToAction(nameof(Index));

        }

        public IActionResult Update(int id)
        {
            SendTeachersWithViewBag();

            var existCourse = _context.Courses.Find(id);
            if (existCourse is null)
            {
                return NotFound();
            }

            CourseUpdateVM vm = new()
            {
                Name = existCourse.Name,
                Rating = existCourse.Rating,
                TeacherId = existCourse.TeacherId
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAsync(CourseUpdateVM vm)
        {
            SendTeachersWithViewBag();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existCourse = _context.Courses.Find(vm.Id);
            if (existCourse is null)
            {
                return NotFound();
            }
            var isExistTeacher = _context.Teachers.Any(x => x.Id == vm.TeacherId);
            if (isExistTeacher)
            {
                ModelState.AddModelError("TeacherId", "Invalid Teacher Name");
                return View(vm);
            }

            if (vm.ImageFile is { })
            {
                if (!vm.ImageFile.CheckSize(2))
                {
                    ModelState.AddModelError("ImageFile", "Image file must be less than 2mb");
                }
                if (!vm.ImageFile.CheckType("image/"))
                {
                    ModelState.AddModelError("ImageFile", "Image file must be in image format");
                }
            }
            if (vm.ImageFile is { })
            {
                string folderPath = Path.Combine(_enviroment.WebRootPath, "assets", "img");
                string newImagePath = vm.ImageFile.SaveFile(folderPath);
                string oldImagepath = Path.Combine(folderPath, existCourse.ImageUrl);
                if (System.IO.File.Exists(oldImagepath))
                    System.IO.File.Delete(oldImagepath);

                existCourse.ImageUrl = newImagePath;
            }

            existCourse.Name = vm.Name;
            existCourse.Rating = vm.Rating;
            existCourse.TeacherId = vm.TeacherId;
            existCourse.Id = vm.Id;

             _context.Courses.Update(existCourse);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }




        private void SendTeachersWithViewBag()
        {
            var teachers = _context.Teachers.Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString()
            }).ToList();
            ViewBag.Teachers = teachers;
        }
    }
}
