using BroadwayIntroduction.DAO;
using BroadwayIntroduction.Models;
using BroadwayIntroduction.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace BroadwayIntroduction.Controllers
{
    public class EmployeeDeductionInfoController : Controller
    {
        ApplicationDbContext _context;

        public EmployeeDeductionInfoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult EmployeeDeduction()
        {
            return View();
        }


        //this is for adddata code 
        [HttpGet]
        public JsonResult Adddata(int mainid, int employeeid, int deductionid, int month, int year, int amount)
        {
            if (mainid == 0)
            {
                EmployeeDeductionInfo edi = new EmployeeDeductionInfo();
                edi.EmployeeID = employeeid;
                edi.DeductionHeadId = deductionid;
                edi.DeductionMonth = month;
                edi.DeductionYear = year;
                edi.Amount = amount;
                edi.isActive = true;

                _context.EmployeeDeductionInfo.Add(edi);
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
                                    .EmployeeDeductionInfo
                                    .Where(x => x.EmployeeDeductionId == mainid)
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
                    existingRow.DeductionHeadId = deductionid;
                    existingRow.DeductionMonth = month;
                    existingRow.DeductionYear = year;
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

        //-------this is for end adddata code

        //this is for delete function 

        [HttpGet]
        public JsonResult deletedata(int id)
        {
            var data = _context.EmployeeDeductionInfo.Where(x => x.EmployeeDeductionId == id).FirstOrDefault();

            if (data != null)
            {
                data.isActive = false;
                _context.SaveChanges();

                return Json(new
                {
                    Success = true,
                    Message = "Data deleted!"
                });
            }
            else
            {
                return Json(new
                {
                    Success = false,
                    Message = "Deduction Info Not Found!"
                });
            }
          
        }

        //end delete button function


        //this is for edit button-------

        [HttpGet]
        public JsonResult edit_req(int employeedeductionid)
        {
            EmployeeDeductionInfo itemdata = _context.EmployeeDeductionInfo
                                                     .Where(x => x.EmployeeDeductionId == employeedeductionid)
                                                     .FirstOrDefault();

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
        //end delete button code 


        public JsonResult loaddata(int employeeid, int deductionheadid)
        {
            List<EmployeeDeductionInfoVM> data = _context
                                                .EmployeeDeductionInfo
                                                .Where(x =>
                                                    x.isActive == true &&
                                                    (employeeid == 0 || x.EmployeeID == employeeid) &&
                                                    (deductionheadid == 0 || x.DeductionHeadId == deductionheadid)
                                                )
                                                .Select(s => new EmployeeDeductionInfoVM
                                                {
                                                    EmployeeDeductionId = s.EmployeeDeductionId,
                                                    EmployeeID = s.EmployeeID,
                                                    DeductionHeadId = s.DeductionHeadId,
                                                    DeductionYear = s.DeductionYear,
                                                    DeductionMonth = s.DeductionMonth,
                                                    Amount = s.Amount,
                                                    EmployeeFullname = s.Employee.Fullname,
                                                    DeductionHeadName = s.DeductionHead.DeductionHeadName
                                                })
                                                .ToList();

            return Json(data);
        }
    }
}
