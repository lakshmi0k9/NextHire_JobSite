using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using NextHire_JobSite.Models;

namespace NextHire_JobSite.Controllers
{
    public class AccountController : Controller
    {
        
        jobportalDBEntities111 dbobj = new jobportalDBEntities111();
        // GET: Account
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult Logout_Pageload() {
            Session.Clear();
            return RedirectToAction("Login_Pageload");
        }
        [HttpPost]
        public ActionResult Login_Click(UserLogin login) {
            if(ModelState.IsValid)
            {
                var val = dbobj.sp_login(login.UserName, login.Password).FirstOrDefault();
                if (val == 1) {
                    var regid = dbobj.sp_GetRegId(login.UserName, login.Password).FirstOrDefault();
                    string logtype = dbobj.sp_GetLogType(login.UserName, login.Password).FirstOrDefault();
                    Session["RegId"] = regid;
                    Session["logtype"] = logtype;
                    Session["uname"] = login.UserName;

                   
                    if (logtype == "User")
                    {
                        return RedirectToAction("UserHomePage", "User");
                    }
                    if (logtype == "Company")
                    {
                        return RedirectToAction("CompanyHomePage", "Company");
                    }
                }
                else
                {
                    ModelState.Clear();
                    login.Message = "Invalid Username and PAssword";
                    return View("Login_Pageload", login);
                }
            }
            else
            {
                ModelState.Clear();
                login.Message = "Invalid Username and PAssword";
                return View("Login_Pageload", login);
            }
            return View("Login_Pageload", login);
        }

    }
}