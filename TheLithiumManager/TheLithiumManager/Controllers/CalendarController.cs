using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;

namespace TheLithiumManager.Controllers
{
    public class CalendarController : Controller
    {
        // GET: Calendar
        UsersDBContext usersDBContext = new UsersDBContext();
        public ActionResult Index(int PID)
        {

            var patientsList = usersDBContext.AllPatients.ToList();
            Protocol protocol = new Protocol
            {
                Patients = patientsList,
                PatientID = PID.ToString(),
            };

            return View(protocol);
        }

       
        public ActionResult GetEventsAll(int PID)
        {
            var pID = PID.ToString();
            var events = usersDBContext.Protocols.Where(x=>x.PatientID == pID).ToArray();
            List<Schedules> schedules = new List<Schedules>();
            foreach (var schedule in events)
            {
                schedules.Add(new Schedules
                {
                    title = "Next Lab Work Date:\n" + schedule.PatientName + "(" + schedule.PatientID + ")",
                    start = schedule.NextLabWorkDate,

                });
                schedules.Add(new Schedules
                {
                    title = "Next follow up Appoint:\n" + schedule.PatientName + "(" + schedule.PatientID + ")",
                    start = schedule.NextFollowUpApointment,

                });
            }
            return Json(schedules, JsonRequestBehavior.AllowGet);
        }

    }
}
