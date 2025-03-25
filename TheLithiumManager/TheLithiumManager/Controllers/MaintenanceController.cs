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
                    // get calendar dates
                    DateTime dates = DateTime.Now;
                    List<Appointments> dateArr = new List<Appointments>();
                    if (protocol.FrequencyBloodDraws_GFR != null)
                    {
                        switch (protocol.FrequencyBloodDraws_GFR)
                        {
                           case "Every 3 Months":
                                dateArr.Add(new Appointments
                                {
                                    Email = userProtocol.PatientMail,
                                    stickerName = "Frequency Blood Draws(GFR)",
                                    AppointmentDates = dates.AddMonths(3).ToString("yyyy-MM-dd")
                                });
                                break;
                            case "Every 6 Months":
                                dateArr.Add(new Appointments
                                {
                                    Email = userProtocol.PatientMail,
                                    stickerName = "Frequency Blood Draws(GFR)",
                                    AppointmentDates = dates.AddMonths(6).ToString("yyyy-MM-dd")
                                });
                                break;
                        }
                    }

                    if (protocol.FrequencyBloodDraws_TSH != null)
                    {
                        switch (protocol.FrequencyBloodDraws_TSH)
                        {
                            case "Every 6 Weeks":
                                dateArr.Add(new Appointments
                                {
                                    Email = userProtocol.PatientMail,
                                    stickerName = "Frequency Blood Draws(TSH)",
                                    AppointmentDates = dates.AddDays(7 * 6).ToString("yyyy-MM-dd")
                                });
                                break;
                            case "Every 3 Months":
                                dateArr.Add(new Appointments
                                {
                                    Email = userProtocol.PatientMail,
                                    stickerName = "Frequency Blood Draws(TSH)",
                                    AppointmentDates = dates.AddMonths(3).ToString("yyyy-MM-dd")
                                });
                                break;
                            case "Every 6 Months":
                                dateArr.Add(new Appointments
                                {
                                    Email = userProtocol.PatientMail,
                                    stickerName = "Frequency Blood Draws(TSH)",
                                    AppointmentDates = dates.AddMonths(6).ToString("yyyy-MM-dd")
                                });
                                break;
                        }
                    }

                    userProtocol.LithiumDose = protocol.LithiumDose;
                    userProtocol.DosingFreq = protocol.DosingFreq;
                    userProtocol.LithiumLevel = protocol.LithiumLevel;
                    userProtocol.LithiumDrug = protocol.LithiumDrug;
                    userProtocol.LithiumLevel = protocol.LithiumLevel;
                    userProtocol.LithiumLevelDate = protocol.LithiumLevelDate;
                    userProtocol.GFRDate = protocol.GFRDate;
                    userProtocol.TSHDate = protocol.TSHDate;
                    userProtocol.TSHLevel = protocol.TSHLevel;
                    userProtocol.TSHTargetRange = protocol.TSHTargetRange;
                    userProtocol.GFRLevel = protocol.GFRLevel;
                    userProtocol.TargetLithiumRange = protocol.TargetLithiumRange;
                    userProtocol.FrequencyBloodDraws = protocol.FrequencyBloodDraws;
                    userProtocol.FrequencyBloodDraws_TSH = protocol.FrequencyBloodDraws_TSH;
                    userProtocol.FrequencyBloodDraws_GFR = protocol.FrequencyBloodDraws_GFR;
                    userProtocol.ProviderComments = protocol.ProviderComments;
                    


                    // add entry to protocol history list
                    ProtocolsHistory protocolsHistory = new ProtocolsHistory
                    {
                        Provider = Session["loggedInUser"].ToString(),//replace with username in session
                        PatientID = userProtocol.PatientID,
                        PatientName = userProtocol.PatientName,
                        LithiumDose = protocol.LithiumDose,
                        DosingFreq = protocol.DosingFreq,
                        LithiumLevel = protocol.LithiumLevel,
                        LithiumLevelDate = protocol.LithiumLevelDate,
                        LithiumDrug = protocol.LithiumDrug,
                        GFRLevel = protocol.GFRLevel,
                        GFRDate = protocol.GFRDate,
                        TSHLevel = protocol.TSHLevel,
                        TSHDate = protocol.TSHDate,
                        TSHTargetRange = protocol.TSHTargetRange,
                        ProviderComments = protocol.ProviderComments,
                        FrequencyBloodDraws = protocol.FrequencyBloodDraws,
                        FrequencyBloodDraws_TSH = protocol.FrequencyBloodDraws_TSH,
                        FrequencyBloodDraws_GFR = protocol.FrequencyBloodDraws_GFR,
                        TargetLithiumRange = protocol.TargetLithiumRange,
                        PatientDiagnosis = protocol.PatientDiagnosis,
                        ProviderName = Session["loggedInUser"].ToString()
                    };
                    Console.WriteLine(userProtocol);
                    usersDBContext.ProtocolsHistory.Add(protocolsHistory);
                    
                    usersDBContext.Appointments.AddRange(dateArr);
                    usersDBContext.SaveChanges();
                }


                return RedirectToAction("Index", "Calendar", new { PID = userProtocol.PatientID });
            }
           return View(protocol);
        }
    }
}
