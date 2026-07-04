using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NextHire_JobSite.Models
{
    public class UserDetails
    {
        [Required(ErrorMessage="Enter your name!")]
        public string UName { get; set; }
        public string UAddress { get; set; }
        public string UGender { get; set; }

        [EmailAddress(ErrorMessage ="EmailID required!")]
        public string UEmail { get; set; }

        //qual and array- checkbox
        public string Quali { get; set; }
        public string[] selectedQual {  get; set; }
        public List<CheckBoxListHelperQual> myQualification { get; set; }

        public string Skillset { get; set; }
        public string[] selectedSkills { get; set; }
        public List<CheckBoxListHelperSkills> mySkillset { get; set; }
        //public string[] USkills { get; set; }


        public int UExp {  get; set; }
        public long UPhone { get; set; }
        public string UPhoto { get; set; }

        [Required(ErrorMessage ="UserID Required!")]
        public string UserID { get; set; }

        [Required(ErrorMessage = "Password Required!")]
        public string UPassword { get; set; }

        [Required(ErrorMessage ="Reenter your password")]
        [Compare("UPassword", ErrorMessage ="Password mismatch!")]
        public string ConfirmPswd {  get; set; }
        public string Message { get; set; }

    }

    public class CheckBoxListHelperQual
    {
        public string Value {  get; set; }  
        public string Text {  get; set; }
        public bool IsChecked { get; set; }
    }
    public class CheckBoxListHelperSkills
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool IsChecked { get; set; }
    }
}