using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;

namespace TheLithiumManager.Controllers
{
    public class InitiationController : Controller
    {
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

        public ActionResult AddProtocol(Protocol protocol)
        {
            UpdateModel(protocol, null, null, new string[] { "Patients" });
            if (ModelState.IsValid)
            {
                usersDBContext.Protocols.Add(protocol);
                usersDBContext.SaveChanges();
            }
          

            return RedirectToAction("Index", "Calendar",new { PID=protocol.PatientID});
        }
    }
}
