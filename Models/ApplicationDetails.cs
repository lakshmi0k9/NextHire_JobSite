using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static NextHire_JobSite.Models.JobSearch;

namespace NextHire_JobSite.Models
{
    public class ApplicationDetails
    {
        public int JobID { get; set; }
        public int UserID { get; set; }
        public HttpPostedFileBase Resume { get; set; }

        public string ResumePath {  get; set; } 
        public string ApplicationStatus { get; set; }
        public DateTime AppliedDate { get; set; }

        //For displaying jobdetails
        public JobSearch.JobList Jobdetails {  get; set; }
        public string Message { get; set; }
    }
}