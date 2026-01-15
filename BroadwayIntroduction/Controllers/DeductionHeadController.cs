using BroadwayIntroduction.DAO;
using Microsoft.AspNetCore.Mvc;
using BroadwayIntroduction.Models;


namespace BroadwayIntroduction.Controllers
{
    public class DeductionHeadController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DeductionHeadController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public JsonResult Create(int id, string deductionHeadName, string deductionHeadCode, int orderKey)
        {
            if (id == 0)
            {
                // Add new
                DeductionHead dh = new DeductionHead();
                dh.DeductionHeadName = deductionHeadName;
                dh.DeductionHeadCode = deductionHeadCode;
                dh.OrderKey = orderKey;
                dh.IsActive = true;
                dh.CreatedDate = DateTime.Now;

                _context.DeductionHead.Add(dh);
                _context.SaveChanges();

                return Json(new
                {
                    Success = true,
                    Message = "Deduction Head saved successfully!"
                });
            }
            else
            {
                // Edit existing
                var existing = _context
                    .DeductionHead
                    .FirstOrDefault(x => x.DeductionHeadId == id);

                if (existing == null)
                {
                    return Json(new
                    {
                        Success = false,
                        Message = "Deduction Head not found!"
                    });
                }
                existing.DeductionHeadName = deductionHeadName;
                existing.DeductionHeadCode = deductionHeadCode;
                existing.OrderKey = orderKey;

                _context.SaveChanges();

                return Json(new
                {
                    Success = true,
                    Message = "Deduction Head updated successfully!"
                });
            }
        }

        [HttpGet]
        public JsonResult GetActiveDeductionHeads(string name, string code)
        {
            List<DeductionHead> list = _context.DeductionHead
                .Where(x => x.IsActive == true &&
                            (string.IsNullOrEmpty(name) || x.DeductionHeadName.Contains(name)) &&
                            (string.IsNullOrEmpty(code) || x.DeductionHeadCode.Contains(code)))
                .ToList();

            return Json(list);
        }

        [HttpGet]
        public JsonResult GetItemById(int id)
        {
            var item = _context.DeductionHead.FirstOrDefault(x => x.DeductionHeadId == id);
            if (item == null)
            {
                return Json(new
                {
                    Success = false,
                    Message = "Data not found!"
                });
            }

            return Json(new
            {
                Success = true,
                Data = item
            });
        }

        [HttpGet]
        public JsonResult DeleteDeductionHead(int id)
        {
            var existing = _context.DeductionHead.FirstOrDefault(x => x.DeductionHeadId == id);
            if (existing == null)
            {
                return Json(new
                {
                    Success = false,
                    Message = "Data not found!"
                });
            }

            // Soft delete
            existing.IsActive = false;
            _context.SaveChanges();

            return Json(new
            {
                Success = true,
                Message = "Deduction Head deleted successfully!"
            });
        }

        [HttpGet]
        public JsonResult GetActiveDeduction()
        {
            var existing = _context.DeductionHead
                                .Where(x => x.IsActive == true)
                                .ToList();
            return Json(existing);
            
        }
    }
}
