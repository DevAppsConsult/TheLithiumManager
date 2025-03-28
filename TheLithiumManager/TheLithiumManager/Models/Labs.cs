using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace TheLithiumManager.Models
{
    [Table("MedicationDetails")]
    public class Labs
    {
        [Key]
        public int ID { get; set; }
        public string CurrentLithiumDose { get; set; }
        public string CurrentLithiumLevel { get; set; }
        public string LastDrawn { get; set; }
        public string TargetLithiumRange { get; set; }
        public string patientEmail { get; set; }
    }
}