using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace TheLithiumManager.Models
{
    [Table("PatientsTable")]
    public class Patients
    {
        [Key]
        public int ID { get; set; }
        public string FirstName {  get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string DOB { get; set; }
        public string Gender { get; set; }
        public string AgeRange { get; set; }
        public string Age { get; set; }
        public string Avatar { get; set; }
        public string Address { get; set; }
        public string PatientID { get; set; }
        public string ClinicalIndication { get; set; }
        public string Hashing { get; set; }
        [NotMapped]
        public string protocolType { get; set; }

    }
}