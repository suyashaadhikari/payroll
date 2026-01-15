using BroadwayIntroduction.DAO;
using BroadwayIntroduction.Models;
using BroadwayIntroduction.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace BroadwayIntroduction.Controllers
{
    public class EmployeeAllowanceInfoController : Controller
    {
        ApplicationDbContext _context;

        public EmployeeAllowanceInfoController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult EmployeeAllowance()
        {
            return View();
        }


        public JsonResult Adddata(int mainid, int employeeid, int allowanceid, int month, int year, int amount)
        {
            if (mainid == 0)
            {
                EmployeeAllowanceInfo edi = new EmployeeAllowanceInfo();
                edi.EmployeeID = employeeid;
                edi.AllowanceHeadId = allowanceid;
                edi.AllowanceMonth = month;
                edi.AllowanceYear = year;
                edi.Amount = amount;
                edi.isActive = true;

                _context.EmployeeAllowanceInfo.Add(edi);
                _context.SaveChanges();

                return Json(new
                {
                    Success = true,
                    Message = "Data saved in database successfully!"
                });

            }
            else
            {
                var existingRow = _context
                                    .EmployeeAllowanceInfo
                                    .Where(x => x.EmployeeAllowanceID == mainid)
                                    .FirstOrDefault();
                if (existingRow == null)
                {
                    return Json(new
                    {
                        Success = false,
                        Message = "Data Not Found in Database!"
                    });
                }
                else
                {
                    existingRow.EmployeeID = employeeid;
                    existingRow.AllowanceHeadId = allowanceid;
                    existingRow.AllowanceMonth = month;
                    existingRow.AllowanceYear = year;
                    existingRow.Amount = amount;


                    _context.SaveChanges();

                    return Json(new
                    {
                        Success = true,
                        Message = "Data updated Successfully!"
                    });
                }

            }
        }

        public JsonResult deletedata(int id)
        {
            var data = _context.EmployeeAllowanceInfo.Where(x => x.EmployeeAllowanceID == id).FirstOrDefault();

            data.isActive = false;

            _context.SaveChanges();

            return Json(new
            {
                Success = true,
                Message = "Data deleted!"
            });
        }
        public JsonResult edit_req(int employeeallowanceid)
        {
            EmployeeAllowanceInfo itemdata = _context.EmployeeAllowanceInfo.Where(x => x.EmployeeAllowanceID == employeeallowanceid).FirstOrDefault();

            if (itemdata == null)
            {
                return Json(new
                {
                    success = false,
                    message = "data not found"
                });
            }
            else
            {
                return Json(new
                {
                    success = true,
                    message = "found data",
                    data = itemdata

                });
            }
        }

        public JsonResult loaddata(int employeeid, int allowanceheadid)
        {
            List<EmployeeAllowanceInfoVM> data = _context
                                                .EmployeeAllowanceInfo
                                                .Where(x =>
                                                            x.isActive == true
                                                            && (employeeid == 0 || x.EmployeeID == employeeid)
                                                            && (allowanceheadid == 0 || x.AllowanceHeadId == allowanceheadid)
                                                       )
                                                .Select(s => new EmployeeAllowanceInfoVM
                                                {
                                                    EmployeeAllowanceID = s.EmployeeAllowanceID,
                                                    EmployeeID = s.EmployeeID,
                                                    AllowanceHeadId = s.AllowanceHeadId,
                                                    AllowanceYear = s.AllowanceYear,
                                                    AllowanceMonth = s.AllowanceMonth,
                                                    Amount = s.Amount,

                                                    EmployeeFullname = s.Employee.Fullname,
                                                    AllowanceHeadName = s.Allowance.AllowanceName
                                                })
                                               .ToList();

            return Json(data);
        }

    }
}
