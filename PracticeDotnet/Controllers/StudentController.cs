using Microsoft.AspNetCore.Mvc;
using PracticeDotnet.Models;

namespace PracticeDotnet.Controllers
{
    public class StudentController : Controller
    {
       public IActionResult Details()
        {
            var student = new Student { Name = "Ami mane ami", Age = 25 };
            return View(student);
        }

        

        public IActionResult Create()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult Create(Student student)
        //{
        //    ViewBag.Name = student.Name;
        //    ViewBag.Age = student.Age;

        //    return View("Result");
        //}

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }
            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
