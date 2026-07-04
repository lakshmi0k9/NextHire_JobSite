using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NextHire_JobSite.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult AdminHome()
        {
            if (Session["role"] == null)
            {
                return RedirectToAction("Login_Pageload", "Account");
            }
            return View();
        }
       
    }
}