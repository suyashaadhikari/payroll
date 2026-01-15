using BroadwayIntroduction.DAO;
using BroadwayIntroduction.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace BroadwayIntroduction.Controllers
{

    public class StudentController : BaseController
    {
        ApplicationDbContext _context;  //object decalre

        public StudentController(ApplicationDbContext database)
        {
            _context = database;


        }


        public IActionResult Create()
        {

            var abc = _context
                       .Student
                       .Where(x => x.StudentID == 100)
                       .OrderByDescending(o => o.Fullname)
                       .Take(5)
                       .ToList();
            return View();
        }


        public IActionResult Index()
        {
            DataTable dt = _context.GetDataTable("select *From users ", CommandType.Text,
                args =>
            {

            });

            List<Student> students;  // object declare
            students = new List<Student>();  // object init

            students.Add(new Student()
            {
                Fullname = "Ram",
                Email = "Ram@gmail.com",
                MobileNo = "123123",
                FatherName = "",
                MotherName = ""
            });

            students.Add(new Student()
            {
                Fullname = "Hari",
                Email = "Hari@gmail.com",
                MobileNo = "34534534",
                FatherName = "",
                MotherName = ""
            });
            students.Add(new Student()
            {
                Fullname = "Shyam",
                Email = "Shyam@gmail.com",
                MobileNo = "987987987",
                FatherName = "",
                MotherName = ""
            });

            _context.Student.AddRange(students);
            _context.SaveChanges();

            return View();
        }
    }
}
