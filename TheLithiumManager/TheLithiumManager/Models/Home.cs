using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TheLithiumManager.Models
{
	public class Home
	{
		public int NumberPatients { get; set; }
		public int overDue { get; set; }
		public int totalProvider { get; set; }
		public int critalValues { get; set; }
	}
}