using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NextHire_JobSite.Models
{
    public class UserLogin
    {
        [Required(ErrorMessage ="Username required")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Enter password")]
        public string Password { get; set; }
        public string Message {  get; set; }
    }
}