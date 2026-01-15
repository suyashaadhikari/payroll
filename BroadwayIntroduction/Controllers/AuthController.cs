using BroadwayIntroduction.DAO;
using BroadwayIntroduction.Models;
using BroadwayIntroduction.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BroadwayIntroduction.Controllers
{
    public class AuthController : Controller
    {
        ApplicationDbContext _context;
        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }



        public IActionResult Login()
        {
            HttpContext.Session.SetString("USER_ID", "");
            return View();
        }


        [HttpGet]
        public JsonResult SignIn([FromQuery] LoginVM vm)
        {
            try
            {
                var usr = _context
                                .Users
                                 .Where(x => x.IsActive == true
                                  && x.UserName == vm.Username
                                 )
                                 .FirstOrDefault();
                if (usr == null)
                {
                    return Json(new
                    {
                        Success = false,
                        Message = "User Not Found"
                    });
                }
                if (usr.Password != vm.Password)
                {
                    return Json(new
                    {
                        Success = false,
                        Message = "Password Not Matched"
                    });
                }
                else
                {
                    HttpContext.Session.SetString("USER_ID", usr.UserID.ToString());

                    return Json(new
                    {
                        Success = true,
                        Message = "User Authenticated Successfully"
                    });
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
