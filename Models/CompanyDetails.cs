using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NextHire_JobSite.Models
{
    public class CompanyDetails
    {
        public string CName { get; set; }
        public string CLocation { get; set; }
        public string CWebsite { get; set; }
        public string CEmail { get; set; }
        public long CPhone { get; set; }


        [Required(ErrorMessage = "UserID Required!")]
        public string CUserID { get; set; }

        [Required(ErrorMessage = "Password Required!")]
        public string CPassword { get; set; }

        [Required(ErrorMessage = "Reenter your password")]
        [Compare("CPassword", ErrorMessage = "Password mismatch!")]
        public string ConfrmPswd { get; set; }
        public string Msg { get; set; }
    }
}