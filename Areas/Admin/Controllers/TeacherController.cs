using EduKate.Context;
using EduKate.Models;
using EduKate.ViewModels.TeacherVM;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EduKate.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TeacherController(AppDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            var teachers = _context.Teachers.Select(t => new TeacherVM
            {
                Id=t.Id,
                Name=t.Name
            }).ToList();
            return View(teachers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( TeacherVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            Teacher teacher = new()
            {
                Name=vm.Name,
                Id=vm.Id
            };
           await  _context.Teachers.AddAsync(teacher);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var existTeacher = _context.Teachers.Find(id);
            if(existTeacher is null)
            {
                return NotFound();
            }
            _context.Teachers.Remove(existTeacher);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }

        public IActionResult Update(int id)
        {
            var existTeacher = _context.Teachers.Find(id);
            if (existTeacher is null)
            {
                return NotFound();
            }

            TeacherVM vm = new()
            {
                Name = existTeacher.Name,
                Id = existTeacher.Id
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(TeacherVM vm)
        {
            var existTeacher = _context.Teachers.Find(vm.Id);
            if (existTeacher is null)
            {
                return NotFound();
            }

            existTeacher.Name = vm.Name;
            existTeacher.Id = vm.Id;

            _context.Teachers.Update(existTeacher);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");

        }
    }
}
