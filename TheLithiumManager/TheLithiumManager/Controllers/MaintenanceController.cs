using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;

namespace TheLithiumManager.Controllers
{
    public class MaintenanceController : Controller
    {
        // GET: Maintenance
        UsersDBContext usersDBContext = new UsersDBContext();
        // GET: Initiation
        public ActionResult Index()
        {
            var patientsList = usersDBContext.AllPatients.ToList();
            Protocol protocol = new Protocol
            {
                Patients = patientsList
            };

            return View(protocol);
        }
        [HttpPost]
        public ActionResult GetProtocol(string id) {
            var userProtocol = usersDBContext.Protocols.Where(x=>x.PatientID == id).FirstOrDefault();
            if (userProtocol != null) {
               
                return Json(new { success = true,data = userProtocol });
            }

            return Json(new { success = false,errorMsg="User has no maintenance record" }, JsonRequestBehavior.AllowGet);
           
        }

        public ActionResult EditProtocol(Protocol protocol)
        {
            Protocol userProtocol = usersDBContext.Protocols.Where(x => x.PatientID == protocol.PatientID).FirstOrDefault();
            if (userProtocol != null) {
                UpdateModel(protocol, null, null, new string[] { "Patients" });
                if (ModelState.IsValid)
                {
                   userProtocol.MostRecentLabWork = protocol.MostRecentLabWork;
                   userProtocol.LabWorkDone = protocol.LabWorkDone;
                   userProtocol.StartingLithiumDose = protocol.StartingLithiumDose;
                    userProtocol.DateStarted = protocol.DateStarted;
                    userProtocol.Dosing = protocol.Dosing;
                    userProtocol.TargetLithiumRange = protocol.TargetLithiumRange;
                    userProtocol.FrequencyBloodDraws = protocol.FrequencyBloodDraws;
                    userProtocol.ChangeMedication = protocol.ChangeMedication;
                    userProtocol.NextLabWorkDate = protocol.NextLabWorkDate;
                    userProtocol.NextFollowUpApointment = protocol.NextFollowUpApointment;
                    userProtocol.ProviderComments = protocol.ProviderComments;
                    usersDBContext.SaveChanges();
                }


                return RedirectToAction("Index", "Calendar", new { PID = userProtocol.PatientID });
            }
           return View(protocol);
        }
    }
}
