using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace TheLithiumManager.Models
{
    [Table("LabResults")]
    public class Medication
    {
        [Key]
        public int ID { get; set; }
        public string CurrentTSHLevel { get; set; }
        public string LastDrawnTSH { get; set; }
        public string CurrentGFR { get; set; }
        public string LastDrawGFR { get; set; }
        public string ProviderComments { get; set; }
        public string patientEmail { get; set; }
    }
}