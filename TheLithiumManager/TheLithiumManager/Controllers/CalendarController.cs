using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;
using System.Text.Json;
namespace TheLithiumManager.Controllers
{
    public class CalendarController : Controller
    {
        // GET: Calendar
        UsersDBContext usersDBContext = new UsersDBContext();
        public ActionResult Index(string PID)
        {
            if (Session["login_st"] == null)
            {
                Session["login_st"] = false;
            }
            var loginState = Session["login_st"].ToString();
            if (loginState == "False")
            {
                return RedirectToAction("Index", "Authentication");
            }
            TempData["Name"] = Session["loggedInUser"];
            var patientsList = usersDBContext.AllPatients.ToList();
            Protocol protocol = new Protocol
            {
                Patients = patientsList,
                PatientID = PID.ToString(),
            };

            return View(protocol);
        }

       
        public ActionResult GetEventsAll(string PID)
        {
            var pID = PID.ToString();
            var events = usersDBContext.Protocols.Where(x=>x.PatientID == pID).FirstOrDefault();
            // convert string array to json array
            List<Schedules> schedules = new List<Schedules>();
            if (PID == null)
            {
                return Json(schedules, JsonRequestBehavior.AllowGet);
            }
            if (events == null)
            {
                return Json(schedules, JsonRequestBehavior.AllowGet);
            }
            List<Appointments> appointments = usersDBContext.Appointments.Where(x => x.PatientID == events.PatientID).ToList();

            foreach (var schedule in appointments)
            {
                schedules.Add(new Schedules
                {
                    title = schedule.stickerName,
                    start = schedule.AppointmentDates,

                });
                
            }
            return Json(schedules, JsonRequestBehavior.AllowGet);
        }

    }
}
