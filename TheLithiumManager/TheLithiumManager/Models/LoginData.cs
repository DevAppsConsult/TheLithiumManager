using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace TheLithiumManager.Models
{
    [Table("StaffLogins")]
    public class LoginData
    {
        public int ID { get; set; }
        public string userEmail { get; set; }
        public string password { get; set; }

        public string phone_num { get; set; }

        public string provider_name { get; set; }
        public string status { get; set; } 
        public bool policy_agreed { get; set; }
        public string Role { get; set; }
        public int ProviderID { get; set; }
        public int PracticeID { get; set; }

        public string DoB { get; set; }
        public string Address { get; set; }

        public string Specialization { get; set; }
    }
}