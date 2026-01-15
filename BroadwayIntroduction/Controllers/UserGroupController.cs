using BroadwayIntroduction.DAO;
using BroadwayIntroduction.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;

namespace BroadwayIntroduction.Controllers
{
    public class UserGroupController :Controller
    {
        ApplicationDbContext _context;  // object declare

        public UserGroupController(ApplicationDbContext db)
        {
            _context = db;
        }

        //UserGroup/Index

        public IActionResult Index()
        {
            return View();
        }



        [HttpGet]
        public JsonResult Create(int id, string userGroupName, string userGroupCode)
        {
            int loggedInUserID = Convert.ToInt32(HttpContext.Session.GetString("USER_ID"));

            if (id == 0)
            {
                // ADD NEW ROW
                UserGroup ug;  //object declare
                ug = new UserGroup();   // object init

                ug.UserGroupName = userGroupName;
                ug.UserGroupCode = userGroupCode;
                ug.IsActive = true;
                ug.CreatedDate = DateTime.Now;
                ug.CreatedBy = loggedInUserID;

                _context.UserGroup.Add(ug);
                _context.SaveChanges();

                return Json(new
                {
                    Success = true,
                    Message = "Dave saved in database successfully!"
                });
            }
            else
            {
                // ID > 0
                // Edit Existing Row
                var existingRow = _context
                                    .UserGroup
                                    .Where(x => x.UserGroupID == id)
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
                    existingRow.UserGroupName = userGroupName;
                    existingRow.UserGroupCode = userGroupCode;

                    _context.SaveChanges();

                    return Json(new
                    {
                        Success = true,
                        Message = "Data updated Successfully!"
                    });
                }



            }

        }


        [HttpGet]
        public JsonResult GetActiveUserGroups(string groupName,string groupCode, int userGroupId)
        {
            List<UserGroup> ug = _context
                                    .UserGroup
                                    .Where(x => x.IsActive == true
                                    && (userGroupId == 0 || x.UserGroupID == userGroupId)
                                    && (string.IsNullOrEmpty(groupName) || x.UserGroupName.Contains(groupName))
                                    && (string.IsNullOrEmpty(groupCode) || x.UserGroupCode.Contains(groupCode))
                                    )
                                    .ToList();

            return Json(ug);
        }


        [HttpGet]
        public JsonResult GetItemById(int id)
        {
            UserGroup row = _context
                        .UserGroup
                        .Where(x => x.UserGroupID == id)
                        .FirstOrDefault();
            if (row == null)
            {
                return Json(new
                {
                    Success = false,
                    Message = "Data not found in Database!!!"
                });
            }
            else
            {
                return Json(new
                {
                    Success = true,
                    Message = "",
                    Data = row
                });
            }
        }




        [HttpGet]
        public JsonResult DeleteUserGroup(int id)
        {
            var existingRow = _context
                                .UserGroup
                                .Where(x => x.UserGroupID == id)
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
                //HARD DELETE
                //_context.UserGroup.Remove(existingRow);
                //_context.SaveChanges();


                //SOFT DELETE
                existingRow.IsActive = false;
                _context.SaveChanges();

                return Json(new
                {
                    Success = true,
                    Message = "Data Deleted Successfully"
                });
            }
        }
    }
}
