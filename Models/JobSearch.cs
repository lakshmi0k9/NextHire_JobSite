using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NextHire_JobSite.Models
{
    public class JobSearch
    {
        //to avoid null values - prevents NullReferenceException
        public JobSearch() {
            selectjob = new List<JobList>();
            insertse = new JobList();
        }


        public List<JobList> selectjob { get; set; }
        public JobList insertse { get; set; }
        public string SearchText { get; set; }

        public class JobList
        {
            public int JobID { get; set; }
            public int CmpID { get; set; }
            public string JobTitle { get; set; }
            public string JobDescription { get; set; }
            public string RequiredSkills { get; set; }
            public string RequiredExp { get; set; }
            public DateTime LastDateToApply { get; set; }
            public string JobLocation { get; set; }
            public int Salary { get; set; }
            public string JobStatus { get; set; }

            public string JobExperience { get; set; }
            public string Message { get; set; }

        }
    }
}