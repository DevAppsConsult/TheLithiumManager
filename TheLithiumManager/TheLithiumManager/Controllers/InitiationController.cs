using Newtonsoft.Json;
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
            // generate next appointments on calendar 
            string json = JsonConvert.SerializeObject(protocol.SelectedItems);
            protocol.Potential_Drug_Indication = json;
            DateTime dates = DateTime.Now;
            protocol.PatientID = protocol.ID.ToString();
            List<Appointments> dateArr = new List<Appointments>();
            if (protocol.FrequencyBloodDraws != null)
            {
                switch (protocol.FrequencyBloodDraws)
                {
                    case "Weekly":
                        for (int i = 0; i < protocol.Times; i++)
                        {
                            dateArr.Add(new Appointments
                            {
                                Email = protocol.PatientMail,
                                stickerName = "Next Lithium level is due \n",
                                AppointmentDates = dates.AddDays(7 * 1 * (i + 1)).ToString("yyyy-MM-dd"),
                                PatientID = protocol.PatientID.ToString()
                            });
                        }

                        break;
                    case "Every 2 Weeks":
                        for (int i = 0; i < protocol.Times; i++)
                        {
                            dateArr.Add(new Appointments
                            {
                                Email = protocol.PatientMail,
                                stickerName = "Next Lithium level is due \n",
                                AppointmentDates = dates.AddDays(7 * 2 * (i + 1)).ToString("yyyy-MM-dd"),
                                PatientID = protocol.PatientID.ToString()
                            });
                        }

                        break;
                }

            }

            // add entry to protocol history list
            ProtocolsHistory protocolsHistory = new ProtocolsHistory
            {
                Provider = Session["loggedInUser"].ToString(),//replace with username in session
                PatientID = protocol.ID.ToString(),
                PatientName = protocol.PatientName,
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
                Allergies = protocol.Allergies,
                Potential_Drug_Indication = protocol.Potential_Drug_Indication

            };

            usersDBContext.Protocols.Add(protocol);
            usersDBContext.Appointments.AddRange(dateArr);
            usersDBContext.ProtocolsHistory.Add(protocolsHistory);
            usersDBContext.SaveChanges();




            return RedirectToAction("Index", "Calendar", new { PID = protocol.PatientID });
        }
    }
}
