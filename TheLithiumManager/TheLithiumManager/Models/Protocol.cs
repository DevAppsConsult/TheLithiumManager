using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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

       public string LithiumDrug { get; set; }

       public string LithiumDose { get; set; }

       public string DosingFreq { get; set; }

       public string LithiumLevel { get; set; }

       public string LithiumLevelDate { get; set; }

       public string GFRLevel { get; set; }

       public string GFRDate {  get; set; }

      public string TSHLevel { get; set; }

      public string TSHDate { get; set; }

      public string TSHTargetRange { get; set; }
      
      public String[] NextFollowUpApointment { get; set; }
      public string ProviderName { get; set; }
      public string ProviderComments { get; set; }
      public string TargetLithiumRange { get; set; }
      public string FrequencyBloodDraws { get; set; }
      
      public string FrequencyBloodDraws_TSH { get; set; }

      public string FrequencyBloodDraws_GFR { get; set; }
      public string PatientDiagnosis { get; set; }

     public string Allergies { get; set; }
     public string Potential_Drug_Indication { get; set; }
     [NotMapped]
     public int Times { get; set; }
    [NotMapped]
    public List<string> SelectedItems { get; set; }
    }
}