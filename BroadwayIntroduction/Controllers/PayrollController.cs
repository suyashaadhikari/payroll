using BroadwayIntroduction.DAO;
using BroadwayIntroduction.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace BroadwayIntroduction.Controllers
{
    public class PayrollController : BaseController
    {

        ApplicationDbContext _context;
        public PayrollController(ApplicationDbContext context)
        {
            _context = context;
        }


        public IActionResult Generate()
        {
            return View();
        }


        [HttpGet]
        public JsonResult GetPayrollTable(int yearId, int monthId)
        {
            List<MonthlyPayrollVM> data = new List<MonthlyPayrollVM>();



            string query = @"select *, (BasicSalary + TotalAllowance - TotalDeduction) as MonthlySalary
								FRom (
									select e.EmployeeId, e.Fullname,e.BasicSalary 
												,isnull(al.TotalAllowance,0) as TotalAllowance, isnull(de.TotalDeduction,0) as TotalDeduction
									From Employee e
									left outer join (select EmployeeID, sum(Amount) as TotalAllowance 
														From EMployeeAllowanceInfo eai
														where eai.isActive = 1
														and AllowanceYear= @yearId
														and AllowanceMonth = @monthId
														group by EmployeeID
													) al on e.EmployeeId = al.EmployeeID
									
									left outer join (select EmployeeID, sum(Amount) as TotalDeduction
														From EmployeeDeductionInfo eai
														where eai.isActive = 1
														and DeductionYear= @yearId
														and DeductionMonth= @monthId
														group by EmployeeID
													) de on e.EmployeeId = de.EmployeeID
									
									where e.IsActive = 1
								) x";


            _context.ExecuteDataReader(query, CommandType.Text, args =>
            {
                args.Add("@yearId", yearId);
                args.Add("@monthId", monthId);
            }, rdr =>
            {
                while (rdr.Read())
                {
                    data.Add(new MonthlyPayrollVM
                    {
                        EmployeeId = rdr.GetInt32(0),
                        Fullname = rdr.GetString(1),
                        BasicSalary = rdr.GetDecimal(2),
                        TotalAllowance = rdr.GetInt32(3),
                        TotalDeduction = rdr.GetInt32(4),
                        MonthlySalary = rdr.GetDecimal(5),
                       

                    });
                }
            }); 

            return Json(new
            {
                Success = true,
                Data = data
            });
        }
    }
}
