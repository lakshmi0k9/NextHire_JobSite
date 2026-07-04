using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NextHire_JobSite.Models
{
    public class JobDetails
    {
        public int JobID { get; set; }
        [Required(ErrorMessage = "Required**")]
        public int CmpID { get; set; }

        [Required(ErrorMessage = "Required*")]
        public string JobTitle { get; set; }

        [Required(ErrorMessage = "Required*")]
        public string JobDescription { get; set; }

        //Requiredskillset is a checkbox
        public string RSkills { get; set; }
        public string[] selectedreqskills {  get; set; }
        public List<Reqskills> Reqskills { get; set; }
        [Required(ErrorMessage ="Select a last date")]
        public DateTime LastDateToApply { get; set; }
        public string JobLocation { get; set; }
        public int Salary { get; set; }
        public string JobStatus { get; set; }

        public string JobExperience { get; set; }
        public string Message { get; set; }

    }

    public class Reqskills
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool IsChecked { get; set; }
    }
}