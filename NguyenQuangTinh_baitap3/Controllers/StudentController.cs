using Microsoft.AspNetCore.Mvc;

namespace NguyenQuangTinh_baitap3.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> RegisterdStudents = new List<Student>();

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]

        public IActionResult ShowKQ(Student student)
        {
            RegisterdStudents.Add(student);

            int sameMajorCount = RegisterdStudents.FindAll(s => s.ChuyenNganh == student.ChuyenNganh).Count;

            ViewBag.MSSV = student.MSSV;
            ViewBag.HoTen = student.HoTen;
            ViewBag.ChuyenNganh = student.ChuyenNganh;
            ViewBag.SameMajorCount = sameMajorCount;

            return View();
        }
    }
}

public class Student
{
    public string MSSV { get; set; }
    public string HoTen { get; set; }
    public double DiemTB { get; set; }
    public string ChuyenNganh { get; set; }
}
