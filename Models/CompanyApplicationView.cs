using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NextHire_JobSite.Models
{
    public class CompanyApplicationView
    {
        public int AppID { get; set; }
        public int JobID { get; set; }
        public string JobTitle { get; set; }

        public int UserID { get; set; }
        public string UserName { get; set; }

        public string Resume { get; set; }
        public DateTime? AppliedDate { get; set; }
        public string AppStatus { get; set; }
    }
}