using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;

namespace TheLithiumManager.Controllers
{
    public class ClinicalSummaryController : Controller
    {
        UsersDBContext usersDBContext = new UsersDBContext();
        // GET: ClinicalSummary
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
            List<Patients> login = usersDBContext.AllPatients.ToList();
            ClinicalSummary clinical = new ClinicalSummary
            {
                getPatient = login
            };
            return View(clinical);
        }
        [HttpPost]
        public JsonResult getPatientProtocol(string ID)
        {
            Patients patient = usersDBContext.AllPatients.Where(x => x.PatientID == ID).FirstOrDefault();
            Protocol meds = usersDBContext.Protocols.Where(x => x.PatientID == patient.PatientID).FirstOrDefault();


            if (meds != null)
            {
                return Json(new { operations = "success", protocol_Data = meds, patient_Data = patient }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { operations = "error", data = "user not found" });
        }

        [HttpPost]
        public ActionResult AddAllergy(string Allergies, int pID)
        {
            Patients patient = usersDBContext.AllPatients.Where(x => x.PatientID == pID.ToString()).FirstOrDefault();
            if (patient != null)
            {
                Protocol meds = usersDBContext.Protocols.Where(x => x.PatientID == patient.PatientID).FirstOrDefault();
                meds.Allergies = Allergies;
                usersDBContext.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false });

        }
    }
}
