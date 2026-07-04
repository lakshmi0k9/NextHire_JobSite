using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NextHire_JobSite.Models;

namespace NextHire_JobSite.Controllers
{
    public class CompanyController : Controller
    {
        jobportalDBEntities111 dbobj = new jobportalDBEntities111();

        //==========================
        // COMPANY REGISTRATION
        //==========================
        public ActionResult CompanyReg_Pageload()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CompanyReg_Click(CompanyDetails cmpobj)
        {
            if (ModelState.IsValid)
            {
                int mid = Convert.ToInt32(dbobj.sp_maxIDLogin().FirstOrDefault());
                int regid = 0;
                if (mid == 0)
                    regid = 1;
                else
                    regid = mid + 1;

                //Insertion
                dbobj.sp_cmpinsert(cmpobj.CName, cmpobj.CLocation, cmpobj.CWebsite, cmpobj.CEmail, cmpobj.CPhone, regid);
                dbobj.sp_loginsert(regid, cmpobj.CUserID,cmpobj.CPassword,"Company");
                cmpobj.Msg = "Registration successful!";
                return View("CompanyReg_Pageload", cmpobj);
            }
            return View("CompanyReg_Pageload",cmpobj);
        }
        //==========================
        // COMPANY HOMEPAGE
        //==========================
        public ActionResult CompanyHomePage()
        { 
            return View();
        }
        //==========================
        // COMPANY PROFILE
        //==========================
        public ActionResult CompanyProfile()
        {
            int id = Convert.ToInt32(Session["RegId"]);

            var cmp = dbobj.sp_GetCompanybyID(id).FirstOrDefault();

            return View(cmp);
        }
        
    }
}