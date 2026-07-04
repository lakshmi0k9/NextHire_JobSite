using NextHire_JobSite.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NextHire_JobSite.Controllers
{
    public class ApplicationController : Controller
    {
        jobportalDBEntities111 dbobj = new jobportalDBEntities111();

        //GET
        public ActionResult Application_Pageload(int jobId)
        {
            ApplicationDetails app = new ApplicationDetails();

            var job = dbobj.sp_GetJobById(jobId).FirstOrDefault();

            //if (job != null)
            //{
                app.JobID = job.JobID;

                app.Jobdetails = new JobSearch.JobList
                {
                    JobID = job.JobID,
                    JobTitle = job.JobTitle,
                    JobDescription = job.JobDesc,
                    RequiredSkills = job.ReqSkills,
                    RequiredExp = job.JobExperience,
                    JobLocation = job.JobLocation,
                    Salary = job.Salary,
                    LastDateToApply = job.LastDateToApply
                };
            //}

            return View(app);
        }

        [HttpPost]
        public ActionResult Apply_Click(ApplicationDetails app, HttpPostedFileBase Resume)
        {
            try
            {
                int uid = Convert.ToInt32(Session["uid"]);

                string resumepath = "";

                if (Resume != null && Resume.ContentLength > 0)
                {
                    string folder =
                        Server.MapPath("~/Resumes/");

                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string filename =
                        Path.GetFileName(Resume.FileName);

                    string fullpath =
                        Path.Combine(folder, filename);

                    Resume.SaveAs(fullpath);

                    resumepath = fullpath;
                }

                dbobj.sp_applicationinsert(
                    app.JobID,
                    uid,
                    resumepath,
                    "Applied",
                    DateTime.Now);

                TempData["msg"] =
                    "Application submitted successfully";

                return RedirectToAction(
                    "UserHomePage",
                    "UserHomePage");
            }
            catch (Exception ex)
            {
                ViewBag.msg = ex.Message;
                return View("Application_Pageload", app);
            }
        }


        //The ApplyNow page redirection
        [HttpPost]
        public ActionResult Application_Click(ApplicationDetails app, HttpPostedFileBase Resume)
        {
            int regid = Convert.ToInt32(Session["RegID"]);

            // get actual UserID from UserTab using RegId
            var user = dbobj.UserTabs.FirstOrDefault(u => u.RegId == regid);

            if (user == null)
            {
                app.Message = "User not found.";

                var job = dbobj.sp_GetJobById(app.JobID).FirstOrDefault();
                app.Jobdetails = new JobSearch.JobList
                {
                    JobID = job.JobID,
                    JobTitle = job.JobTitle,
                    JobDescription = job.JobDesc,
                    RequiredSkills = job.ReqSkills,
                    RequiredExp = job.JobExperience,
                    JobLocation = job.JobLocation,
                    Salary = job.Salary,
                    LastDateToApply = job.LastDateToApply
                };

                return View("Application_Pageload", app);
            }

            int userid = user.UserID;

            // check duplicate application
            int count = Convert.ToInt32(dbobj.sp_applicationcheck(app.JobID, userid).FirstOrDefault());

            if (count > 0)
            {
                var job = dbobj.sp_GetJobById(app.JobID).FirstOrDefault();

                app.Jobdetails = new JobSearch.JobList
                {
                    JobID = job.JobID,
                    JobTitle = job.JobTitle,
                    JobDescription = job.JobDesc,
                    RequiredSkills = job.ReqSkills,
                    RequiredExp = job.JobExperience,
                    JobLocation = job.JobLocation,
                    Salary = job.Salary,
                    LastDateToApply = job.LastDateToApply
                };

                app.Message = "You have already applied for this job.";
                return View("Application_Pageload", app);
            }

            string filename = "";

            if (Resume != null && Resume.ContentLength > 0)
            {
                filename = Path.GetFileName(Resume.FileName);

                string folder = Server.MapPath("~/Resumes/");
                   
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                Resume.SaveAs(Path.Combine(folder, filename));
            }

            dbobj.sp_applicationinsert(
                app.JobID,
                userid,
                filename,
                "Applied",
                DateTime.Now
            );

            TempData["msg"] = "Application submitted successfully!";
            return RedirectToAction("UserHomePage", "User");
        }

        //To view MyApplications - userside
        public ActionResult MyApplications()
        {
            int regid = Convert.ToInt32(Session["RegID"]);

            var user = dbobj.UserTabs.FirstOrDefault(u => u.RegId == regid);

            if (user == null)
            {
                return View(new List<MyApplicationView>());
            }

            int userid = user.UserID;

            var applications = (from a in dbobj.ApplicationTabs
                                join j in dbobj.JobDetailsTabs on a.JobID equals j.JobID
                                join c in dbobj.CompanyTabs on j.CmpID equals c.CmpID
                                where a.UserID == userid
                                select new MyApplicationView
                                {
                                    AppID = a.AppID,
                                    JobID = a.JobID,
                                    JobTitle = j.JobTitle,
                                    CompanyName = c.CName,
                                    Resume = a.Resume,
                                    AppliedDate = a.AppliedDate,
                                    AppStatus = a.AppStatus
                                }).ToList();

            return View(applications);
        }

        //To view Applications from company
        public ActionResult ViewApplications()
        {
            int regid = Convert.ToInt32(Session["RegID"]);

            var company = dbobj.CompanyTabs.FirstOrDefault(c => c.RegId == regid);

            if (company == null)
            {
                return View(new List<CompanyApplicationView>());
            }

            int cmpid = company.CmpID;

            var applications = (from a in dbobj.ApplicationTabs
                                join j in dbobj.JobDetailsTabs on a.JobID equals j.JobID
                                join u in dbobj.UserTabs on a.UserID equals u.UserID
                                where j.CmpID == cmpid
                                select new CompanyApplicationView
                                {
                                    AppID = a.AppID,
                                    JobID = a.JobID,
                                    JobTitle = j.JobTitle,
                                    UserID = u.UserID,
                                    UserName = u.UName,
                                    Resume = a.Resume,
                                    AppliedDate = a.AppliedDate,
                                    AppStatus = a.AppStatus
                                }).ToList();

            return View(applications);
        }

        public ActionResult UpdateApplicationStatus(int appid, string status)
        {
            var application = dbobj.ApplicationTabs.FirstOrDefault(a => a.AppID == appid);

            if (application != null)
            {
                application.AppStatus = status;
                dbobj.SaveChanges();
            }

            return RedirectToAction("ViewApplications");
        }
    }
}