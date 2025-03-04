using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using System.Web.DynamicData;

namespace TheLithiumManager.Models
{
    [Table("ProtocolHistory")]
    public class ProtocolsHistory
    {
        [Key]
        public int ID { get; set; }
        public List<dynamic> Patients { get; set; }
        public string PatientID { get; set; }
        public string Provider { get; set; }

        public string PatientName { get; set; }

        public string LabWorkDone { get; set; }

        public string StartingLithiumDose { get; set; }

        public string Date { get; set; }

        public string Dosing { get; set; }

        public string TargetLithiumRange { get; set; }

        public string FrequencyBloodDraw { get; set; }

        public string ChangeMedication { get; set; }

    }
}