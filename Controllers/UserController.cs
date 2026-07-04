using NextHire_JobSite.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NextHire_JobSite.Controllers
{
    public class UserController : Controller
    {
        jobportalDBEntities111 dbobj = new jobportalDBEntities111();

        //==========================
        // USER REGISTRATION
        //==========================
        public ActionResult UserReg_Pageload()
        {
            UserDetails user = new UserDetails();
            user.myQualification = GetQualification();
            user.mySkillset = GetSkillSet();
            return View(user);
        }

        public ActionResult UserReg_Click(UserDetails userobj, HttpPostedFileBase file, FormCollection form)
        {
            if (ModelState.IsValid)
            {
                userobj.myQualification = GetQualification();
                userobj.mySkillset = GetSkillSet();
                string qualifications = userobj.selectedQual != null ? string.Join(",", userobj.selectedQual) : "";
                string skillset = userobj.selectedSkills != null ? string.Join(",", userobj.selectedSkills) : "";
                
                //Photo upload
                if (file != null && file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS/");
                    if (!Directory.Exists(s))
                    {
                        Directory.CreateDirectory(s);
                    }
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine(s, fname);
                    userobj.UPhoto = fullpath;
                }

                //RegID calculation 
                int mid = Convert.ToInt32( dbobj.sp_maxIDLogin().FirstOrDefault());
                int regid = 0;
                if (mid == 0)
                    regid = 1;
                else
                    regid = mid + 1;

                userobj.Quali = string.Join(",", userobj.selectedQual ?? new string[0]);
                userobj.Skillset = string.Join(",", userobj.selectedSkills ?? new string[0]);

                //Insertion
                dbobj.sp_userinsert(userobj.UName, userobj.UAddress, userobj.UGender, 
                    userobj.UEmail, userobj.Quali, userobj.Skillset, userobj.UExp, userobj.UPhone, userobj.UPhoto,regid);
                dbobj.sp_loginsert(regid, userobj.UserID, userobj.UPassword, "User");
                userobj.Message = "Registration successful!";
                //return View("UserReg_Pageload", userobj);
                return RedirectToAction("Login_Pageload","Account");
            }
            else
            {
                userobj.myQualification = GetQualification();
                userobj.mySkillset = GetSkillSet();
                return View("UserReg_Pageload", userobj);
            }
        }

        //==========================
        // USER HOMEPAGE
        //==========================

        //public ActionResult UserHomePage()
        //{
        //    JobSearch obj = new JobSearch();
        //    string qry = "";
        //    JobSearch result = getdata(qry);
        //    return View(result);
        //}
        public ActionResult UserHomePage()
        {
            JobSearch model = new JobSearch();

            model.selectjob = dbobj.JobDetailsTabs
                .Select(j => new JobSearch.JobList
                {
                    JobID = j.JobID,
                    CmpID = j.CmpID,
                    JobTitle = j.JobTitle,
                    JobDescription = j.JobDesc,
                    RequiredSkills = j.ReqSkills,
                    RequiredExp = j.JobExperience,
                    JobLocation = j.JobLocation,
                    Salary = j.Salary,
                    LastDateToApply = j.LastDateToApply,
                    JobStatus = j.JobStatus
                }).ToList();

            return View(model);
        }

        //==========================
        // USER PROFILE
        //==========================
        public ActionResult UserProfile()
        {
            int id = Convert.ToInt32(Session["RegId"]);

            var emp = dbobj.sp_GetUserByRegID(id).FirstOrDefault();

            return View(emp);
        }

        

        private JobSearch getdata(string qry)
        {
            JobSearch model = new JobSearch();

            var jobs = dbobj.sp_searchjobs(qry).ToList();

            foreach (var item in jobs)
            {
                JobSearch.JobList job = new JobSearch.JobList();

                job.JobID = item.JobID;
                job.CmpID = item.CmpID;
                job.JobTitle = item.JobTitle;
                job.JobDescription = item.JobDesc;
                job.RequiredSkills = item.ReqSkills;
                job.RequiredExp = item.JobExperience;
                job.JobLocation = item.JobLocation;
                job.Salary = item.Salary;
                job.LastDateToApply = item.LastDateToApply;
                job.JobStatus = item.JobStatus;

                model.selectjob.Add(job);
            }

            return model;
        }

        [HttpPost]
        public ActionResult Search_Click(JobSearch model)
        {
            var jobs = dbobj.JobDetailsTabs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.insertse.JobTitle))
            {
                jobs = jobs.Where(j => j.JobTitle.Contains(model.insertse.JobTitle));
            }

            if (!string.IsNullOrWhiteSpace(model.insertse.RequiredSkills))
            {
                jobs = jobs.Where(j => j.ReqSkills.Contains(model.insertse.RequiredSkills));
            }

            if (!string.IsNullOrWhiteSpace(model.insertse.JobLocation))
            {
                jobs = jobs.Where(j => j.JobLocation.Contains(model.insertse.JobLocation));
            }

            if (!string.IsNullOrWhiteSpace(model.insertse.RequiredExp))
            {
                jobs = jobs.Where(j => j.JobExperience.Contains(model.insertse.RequiredExp));
            }

            JobSearch result = new JobSearch();

            result.selectjob = jobs.Select(j => new JobSearch.JobList
            {
                JobID = j.JobID,
                CmpID = j.CmpID,
                JobTitle = j.JobTitle,
                JobDescription = j.JobDesc,
                RequiredSkills = j.ReqSkills,
                RequiredExp = j.JobExperience,
                JobLocation = j.JobLocation,
                Salary = j.Salary,
                LastDateToApply = j.LastDateToApply,
                JobStatus = j.JobStatus
            }).ToList();

            // keep typed values in the search boxes after search
            result.insertse = model.insertse;

            return View("UserHomePage", result);
        }
        //public ActionResult Search_Click(JobSearch model)
        //{
        //    string qry = "";

        //    if (!string.IsNullOrWhiteSpace(model.insertse.JobTitle))
        //    {
        //        qry += " AND JobTitle LIKE '%" + model.insertse.JobTitle + "%'";
        //    }

        //    if (!string.IsNullOrWhiteSpace(model.insertse.RequiredSkills))
        //    {
        //        qry += " AND ReqSkills LIKE '%" + model.insertse.RequiredSkills + "%'";
        //    }

        //    if (!string.IsNullOrWhiteSpace(model.insertse.JobLocation))
        //    {
        //        qry += " AND JobLocation LIKE '%" + model.insertse.JobLocation + "%'";
        //    }

        //    if (!string.IsNullOrWhiteSpace(model.insertse.RequiredExp))
        //    {
        //        qry += " AND JobExperience LIKE '%" + model.insertse.RequiredExp + "%'";
        //    }

        //    return View("UserHomePage", getdata(qry));
        //}

        public List<CheckBoxListHelperQual> GetQualification()  //wrote as a separate fn for checkboxlist
        {
            List<CheckBoxListHelperQual> sts = new List<CheckBoxListHelperQual>()
            {
                new CheckBoxListHelperQual{Value="B.Tech Computer Science",Text="B.Tech Computer Science",IsChecked=false},
                new CheckBoxListHelperQual{Value="M.Tech Computer Science",Text="M.Tech Computer Science",IsChecked=false},
                new CheckBoxListHelperQual{Value="B.Sc Computer Science",Text="B.Sc Computer Science",IsChecked=false},
                new CheckBoxListHelperQual{Value="M.Sc Computer Science",Text="M.Sc Computer Science",IsChecked=false},
                new CheckBoxListHelperQual{Value="Bachelor of Computer Applications",Text="Bachelor of Computer Applications",IsChecked=false},
                new CheckBoxListHelperQual{Value="Master of Computer Applications",Text="Master of Computer Applications",IsChecked=false},
                new CheckBoxListHelperQual{Value="Diploma in Computer Engineering",Text="Diploma in Computer Engineering",IsChecked=false},
                new CheckBoxListHelperQual{Value="Other Degree",Text="Other Degree",IsChecked=false}
            };
            return sts;
        }
        public List<CheckBoxListHelperSkills> GetSkillSet()  //wrote as a separate fn for checkboxlist for skills
        {
            List<CheckBoxListHelperSkills> sts = new List<CheckBoxListHelperSkills>()
            {
                new CheckBoxListHelperSkills{Value="HTML/CSS",Text="HTML/CSS",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Bootstrap",Text="Bootstrap",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Angular",Text="Angular",IsChecked=false},
                new CheckBoxListHelperSkills{Value="React",Text="React",IsChecked=false},
                new CheckBoxListHelperSkills{Value="ASP.NET",Text="ASP.NET",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Python",Text="Python",IsChecked=false},
                new CheckBoxListHelperSkills{Value="JavaScript",Text="JavaScript",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Java",Text="Java",IsChecked=false},
                new CheckBoxListHelperSkills{Value="C#",Text="C#",IsChecked=false},
                new CheckBoxListHelperSkills{Value="C++",Text="C++",IsChecked=false},
                new CheckBoxListHelperSkills{Value="SQL",Text="SQL",IsChecked=false},
                new CheckBoxListHelperSkills{Value="MongoDB",Text="MongoDB",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Data Analysis",Text="Data Analysis",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Power BI",Text="Power BI",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Machine Learning",Text="Machine Learning",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Data Entry",Text="Data Entry",IsChecked=false},
                new CheckBoxListHelperSkills{Value="AI",Text="AI",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Cloud",Text="Cloud",IsChecked=false},
                new CheckBoxListHelperSkills{Value="DevOps",Text="DevOps",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Manual Testing",Text="Manual Testing",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Unit Testing",Text="Unit Testing",IsChecked=false},
                new CheckBoxListHelperSkills{Value="Automation",Text="Automation",IsChecked=false},

            };
            return sts;
        }
    }
}