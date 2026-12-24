/*using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        public string Index()
        {
            return "This is the Index action";
        }
        public string FirstName()
        {
            return "Valuroutu";
        }

        public string LastName()
        {
            return "Santosh kumar";
        }

        public IActionResult Index()
        {
            ViewData["name"] = "Santosh kumar";
            ViewData["age"] = 21;
            ViewData["Course"] = "B.Tech";
            ViewData["Marks"] = 85;


            ViewBag.name = "Santosh kumar";
            ViewBag.age = 21;
            ViewBag.Course = "B.Tech";
            ViewBag.Marks = 85;


            List<string> students = new List<string>
            {
                "Santosh kumar",
                "Valuroutu",
                "John Doe",
                "Jane Smith"
            };
            ViewData["Students"] = students;

            ViewBag.Students = students;

            TempData["message"]= "Student registered successfully";

            return RedirectToAction("Details");
        }
        public IActionResult Details()
        {
            return View();
        }
        
        public IActionResult FirstName()
        {
            return View();
        }

        public IActionResult LastName()
        {
            return View();
        }
    }
}*/





using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            Student student =new Student
            {
                Id = 1,
                Name = "Santosh kumar",
                Course = "B.Tech",
                Marks = 85
            };
            return View(student);
        }
    }
}
