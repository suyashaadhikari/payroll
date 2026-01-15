using BroadwayIntroduction.DAO;
using BroadwayIntroduction.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using System.Data;
using System.Diagnostics;

namespace BroadwayIntroduction.Controllers
{
    public class HomeController : BaseController
    {
        ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult AboutCompany()
        {

            UserGroup ug = new UserGroup();


            return View();
        }


       
        public IActionResult Index()
        {
            return View();
        }



        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AboutUs()
        {
            return View();
        }


        public IActionResult ContactUs()
        {
            return View();
        }

        public IActionResult Album()
        {
            return View();
        }


        [HttpGet]
        public JsonResult GetTotalAllowancePerEmployee()
        {
            string query = @"select EmployeeName,sum(Amount) as TotalAllowance from (
                                	select eai.*, e.Fullname as EmployeeName FRom EMployeeALlowanceINfo eai
                                	left outer join Employee e on eai.EmployeeID = e.EmployeeId
                                	where eai.isActive = 1
                                ) x
                                group by EmployeeName";

            DataTable dt = _context.GetDataTable(query, CommandType.Text, args =>
            {

            });

            return Json(new
            {
                success = true,
                data= JsonConvert.SerializeObject(dt)
            });


        }


        public JsonResult GetAllowanceDistribution()
        {
            string query = @"select x.allowancename,sum(x.amount) as total from
                            (select a.*,ea.amount from allowance a left outer join employeeallowanceinfo ea on 
                            a.allowanceid=ea.allowanceheadid
                            where ea.isActive=1)x
                            group by allowancename";

            DataTable dt = _context.GetDataTable(query, CommandType.Text, args =>
            {

            });

            return Json(new
            {
                success = true,
                data = JsonConvert.SerializeObject(dt)
            });


        }



    }

}
