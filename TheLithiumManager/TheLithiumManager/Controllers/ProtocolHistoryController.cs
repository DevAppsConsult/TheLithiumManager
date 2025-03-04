using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;

namespace TheLithiumManager.Controllers
{
    public class ProtocolHistoryController : Controller
    {
        // GET: ProtocolHistory
        UsersDBContext usersDBContext = new UsersDBContext();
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

            var patientList = usersDBContext.AllPatients.ToList();
            Protocol protocol = new Protocol
            {
                Patients = patientList
            };
            return View(protocol);
        }

        [HttpPost]
        public ActionResult GetProtocols(string id)
        {
            var userProtocol = usersDBContext.ProtocolsHistory.Where(x => x.PatientID == id).ToList();
            if (userProtocol != null)
            {

                return Json(new { success = true, data = userProtocol });
            }

            return Json(new { success = false, errorMsg = "User has no maintenance record" }, JsonRequestBehavior.AllowGet);

        }

    }
}