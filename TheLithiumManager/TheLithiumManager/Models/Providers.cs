using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace TheLithiumManager.Models
{
	[Table("Providers")]
	public class Providers
	{
        [Key]
        public int ID { get; set; }
        public string FirstName { get; set; }
		public string LastName { get; set; }
		public string Email { get; set; }
		public string Phone { get; set; }
		public string Speciality { get; set; }
		public int PracticeID { get; set; }
		public string Professional_Indication { get; set; }
		public string UserType { get; set; }

    }
}