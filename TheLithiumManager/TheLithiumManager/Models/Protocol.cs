using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TheLithiumManager.Models
{
    public class Protocol
    {
       [Key]
       public int ID { get; set; }  
       public List<Patients> Patients {  get; set; }
       public string PatientID { get; set; }

       public string PatientName { get; set;}
       
       public string PatientMail { get; set; }

       public string MostRecentLabWork { get; set;}

       public string LabWorkDone { get; set; }

       public string StartingLithiumDose { get; set; }

       public string DateStarted { get; set; }

       public string Dosing { get; set; }

       public string TargetLithiumRange { get; set; }

       public string FrequencyBloodDraws { get; set; }

       public string ChangeMedication {  get; set; }

      public string NextLabWorkDate { get; set; }

      public string NextFollowUpApointment { get; set; }

      public string ProviderComments { get; set; }
    }
}