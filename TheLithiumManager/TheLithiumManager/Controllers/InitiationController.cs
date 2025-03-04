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
                Patients = patientsList
            };

            return View(protocol);
        }

        public ActionResult AddProtocol(Protocol protocol)
        {
            UpdateModel(protocol, null, null, new string[] { "Patients" });
            if (ModelState.IsValid)
            {
                // add entry to protocol history list
                ProtocolsHistory protocolsHistory = new ProtocolsHistory
                {
                    Provider = "Test Provider",//replace with username in session
                    PatientID = protocol.PatientID,
                    PatientName = protocol.PatientName,
                    StartingLithiumDose = protocol.StartingLithiumDose,
                    Dosing = protocol.Dosing,
                    TargetLithiumRange = protocol.TargetLithiumRange,
                    FrequencyBloodDraw = protocol.FrequencyBloodDraws,
                    ChangeMedication = protocol.ChangeMedication,
                    LabWorkDone = protocol.LabWorkDone,
                    Date = DateTime.Now.ToString()
                };
                usersDBContext.Protocols.Add(protocol);
                usersDBContext.ProtocolsHistory.Add(protocolsHistory);
                usersDBContext.SaveChanges();
            }
          

            return RedirectToAction("Index", "Calendar",new { PID=protocol.PatientID});
        }
    }
}
