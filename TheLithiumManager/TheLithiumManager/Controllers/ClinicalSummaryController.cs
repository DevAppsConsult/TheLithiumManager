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
        public JsonResult getPatientProtocol(string email)
        {
            Patients patient = usersDBContext.AllPatients.Where(x => x.Email == email).FirstOrDefault();
            Protocol meds = usersDBContext.Protocols.Where(x => x.PatientID == patient.ID.ToString()).FirstOrDefault();
            

            if (meds != null)
            {
                return Json(new { operations = "success", protocol_Data = meds,patient_Data = patient }, JsonRequestBehavior.AllowGet);
            }
            return Json(new {operations = "error",data="user not found"});
        }
    }
}
