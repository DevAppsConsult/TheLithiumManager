using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TheLithiumManager.Models
{
	public class Appointments
	{
		[Key]
        public int ID { get; set; }

        public string stickerName { get; set; }
        public string Email { get; set; }

        public string AppointmentDates { get; set; }

        public string PatientID { get; set; }

    }
}