using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TheLithiumManager.Models
{
    public class ReqHeaders
    {
        public string CustomerKey { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public string AppointmentID {  get; set; }
    }
}