using NextHire_JobSite.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NextHire_JobSite.Controllers
{
    public class JobController : Controller
    {
        jobportalDBEntities111 dbobj = new jobportalDBEntities111();
        // GET: Job
        public ActionResult JobInsert_Pageload()
        {
            JobDetails job = new JobDetails();
            job.Reqskills = GetSkillSet();

            return View(job);
        }

        [HttpPost]
        public ActionResult JobInsert_Click(JobDetails jobobj)
        {
            if (ModelState.IsValid)
            {
                //Load checkboxlist again
                jobobj.Reqskills = GetSkillSet();
                //Convert skills to a single string
                string skills = string.Join(",", jobobj.selectedreqskills ?? new string[0]);
                //Get regid from session
                int regid = Convert.ToInt32(Session["RegID"]);
                //Get companyID 
                var company = dbobj.CompanyTabs.FirstOrDefault(c => c.RegId == regid);
                if (company == null)
                {
                    jobobj.Message = "Company not Found";
                    jobobj.Reqskills = GetSkillSet();
                    return View("JobInsert_pageload", jobobj);
                }
                int cmpid = company.CmpID;
                //Insert Job
                dbobj.sp_jobinsert(cmpid, jobobj.JobTitle, jobobj.JobDescription, skills, jobobj.LastDateToApply, jobobj.JobLocation, jobobj.Salary, "Active", jobobj.JobExperience);
                jobobj.Message = "Job posted successfully!";
                ModelState.Clear();

                JobDetails job = new JobDetails();
                job.Reqskills = GetSkillSet();

                return View("JobInsert_Pageload",jobobj);
            }
            jobobj.Reqskills = GetSkillSet();

            return View("JobInsert_Pageload", jobobj);
        }

        public List<Reqskills> GetSkillSet()  //wrote as a separate fn for checkboxlist for skills
        {
            List<Reqskills> sts = new List<Reqskills>()
            {
                new Reqskills{Value="HTML/CSS",Text="HTML/CSS",IsChecked=false},
                new Reqskills{Value="Bootstrap",Text="Bootstrap",IsChecked=false},
                new Reqskills{Value="Angular",Text="Angular",IsChecked=false},
                new Reqskills{Value="React",Text="React",IsChecked=false},
                new Reqskills{Value="ASP.NET",Text="ASP.NET",IsChecked=false},
                new Reqskills{Value="Python",Text="Python",IsChecked=false},
                new Reqskills{Value="JavaScript",Text="JavaScript",IsChecked=false},
                new Reqskills{Value="Java",Text="Java",IsChecked=false},
                new Reqskills{Value="C#",Text="C#",IsChecked=false},
                new Reqskills{Value="C++",Text="C++",IsChecked=false},
                new Reqskills{Value="SQL",Text="SQL",IsChecked=false},
                new Reqskills{Value="MongoDB",Text="MongoDB",IsChecked=false},
                new Reqskills{Value="Data Analysis",Text="Data Analysis",IsChecked=false},
                new Reqskills{Value="Power BI",Text="Power BI",IsChecked=false},
                new Reqskills{Value="Machine Learning",Text="Machine Learning",IsChecked=false},
                new Reqskills{Value="Data Entry",Text="Data Entry",IsChecked=false},
                new Reqskills{Value="AI",Text="AI",IsChecked=false},
                new Reqskills{Value="Cloud",Text="Cloud",IsChecked=false},
                new Reqskills{Value="DevOps",Text="DevOps",IsChecked=false},
                new Reqskills{Value="Manual Testing",Text="Manual Testing",IsChecked=false},
                new Reqskills{Value="Unit Testing",Text="Unit Testing",IsChecked=false},
                new Reqskills{Value="Automation",Text="Automation",IsChecked=false},

            };
            return sts;
        }
    }
}