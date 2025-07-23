using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;

namespace TheLithiumManager.Controllers
{
    public class PatientProtocolController : Controller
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
                Patients = patientsList,
                Times = 1
            };

            return View(protocol);
        }

        public ActionResult AddProtocol(Protocol protocol)
        {
            // generate next appointments on calendar 
            string json = JsonConvert.SerializeObject(protocol.SelectedItems);
            protocol.Potential_Drug_Indication = json;
            DateTime dates = DateTime.Now;
           // protocol.PatientID = protocol.ID.ToString();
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
                PatientID = protocol.PatientID,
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


            TempData["userData"] = protocol.PatientID;
            TempData["patientNamed"] = protocol.PatientName;
            return RedirectToAction("Index", "PatientProtocol");
        }

        public ActionResult EditProtocol(Protocol protocol)
        {
            Protocol userProtocol = usersDBContext.Protocols.Where(x => x.PatientID == protocol.PatientID).FirstOrDefault();
            if (userProtocol != null)
            {
                UpdateModel(protocol, null, null, new string[] { "Patients" });
                if (ModelState.IsValid)
                {
                    string json = JsonConvert.SerializeObject(protocol.SelectedItems);
                    userProtocol.Potential_Drug_Indication = json;
                    // get all appointments 
                    List<Appointments> getUserDates = usersDBContext.Appointments.Where(x => x.PatientID == userProtocol.PatientID).ToList();
                    if (getUserDates.Count > 0)
                    {
                        usersDBContext.Appointments.RemoveRange(getUserDates);
                        usersDBContext.SaveChanges();
                    }
                    // get calendar dates
                    DateTime dates = DateTime.Now;
                    List<Appointments> dateArr = new List<Appointments>();
                    if (protocol.FrequencyBloodDraws_GFR != null)
                    {
                        for (int i = 0; i < protocol.Times; i++)
                        {
                            switch (protocol.FrequencyBloodDraws_GFR)
                            {
                                case "Every 3 Months":
                                    dateArr.Add(new Appointments
                                    {
                                        Email = userProtocol.PatientMail,
                                        stickerName = "Next GFR Blood Draw is due \n",
                                        AppointmentDates = dates.AddMonths(3 * (i + 1)).ToString("yyyy-MM-dd"),
                                        PatientID = protocol.PatientID.ToString()
                                    });
                                    break;
                                case "Every 6 Months":
                                    dateArr.Add(new Appointments
                                    {
                                        Email = userProtocol.PatientMail,
                                        stickerName = "Next GFR Blood Draw is due \n",
                                        AppointmentDates = dates.AddMonths(6 * (i + 1)).ToString("yyyy-MM-dd"),
                                        PatientID = protocol.PatientID.ToString()
                                    });
                                    break;
                            }
                        }

                    }

                    if (protocol.FrequencyBloodDraws_TSH != null)
                    {
                        for (int i = 0; i < protocol.Times; i++)
                        {
                            switch (protocol.FrequencyBloodDraws_TSH)
                            {
                                case "Every 6 Weeks":
                                    dateArr.Add(new Appointments
                                    {
                                        Email = userProtocol.PatientMail,
                                        stickerName = "Next TSH Blood Draw is due \n",
                                        AppointmentDates = dates.AddDays(7 * 6 * (i + 1)).ToString("yyyy-MM-dd"),
                                        PatientID = protocol.PatientID.ToString()
                                    });
                                    break;
                                case "Every 3 Months":
                                    dateArr.Add(new Appointments
                                    {
                                        Email = userProtocol.PatientMail,
                                        stickerName = "Next TSH Blood Draw is due \n",
                                        AppointmentDates = dates.AddMonths(3 * (i + 1)).ToString("yyyy-MM-dd"),
                                        PatientID = protocol.PatientID.ToString()
                                    });
                                    break;
                                case "Every 6 Months":
                                    dateArr.Add(new Appointments
                                    {
                                        Email = userProtocol.PatientMail,
                                        stickerName = "Next TSH Blood Draw is due \n",
                                        AppointmentDates = dates.AddMonths(6 * (i + 1)).ToString("yyyy-MM-dd"),
                                        PatientID = protocol.PatientID.ToString()
                                    });
                                    break;
                            }
                        }

                    }

                    if (protocol.FrequencyBloodDraws != null)
                    {
                        switch (protocol.FrequencyBloodDraws)
                        {
                            case "Weekly":
                                for (int i = 0; i < protocol.Times; i++)
                                {
                                    dateArr.Add(new Appointments
                                    {
                                        Email = userProtocol.PatientMail,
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
                                        Email = userProtocol.PatientMail,
                                        stickerName = "Next Lithium level is due \n",
                                        AppointmentDates = dates.AddDays(7 * 2 * (i + 1)).ToString("yyyy-MM-dd"),
                                        PatientID = protocol.PatientID.ToString()
                                    });
                                }

                                break;
                            case "Every 2 Months":
                                for (int i = 0; i < protocol.Times; i++)
                                {
                                    dateArr.Add(new Appointments
                                    {
                                        Email = userProtocol.PatientMail,
                                        stickerName = "Next Lithium level is due \n",
                                        AppointmentDates = dates.AddMonths(2 * (i + 1)).ToString("yyyy-MM-dd"),
                                        PatientID = protocol.PatientID.ToString()
                                    });
                                }

                                break;
                            case "Every 3 Months":
                                for (int i = 0; i < protocol.Times; i++)
                                {
                                    dateArr.Add(new Appointments
                                    {
                                        Email = userProtocol.PatientMail,
                                        stickerName = "Next Lithium level is due \n",
                                        AppointmentDates = dates.AddMonths(3 * (i + 1)).ToString("yyyy-MM-dd"),
                                        PatientID = protocol.PatientID.ToString()
                                    });
                                }

                                break;
                            case "Every 6 Months":
                                for (int i = 0; i < protocol.Times; i++)
                                {
                                    dateArr.Add(new Appointments
                                    {
                                        Email = userProtocol.PatientMail,
                                        stickerName = "Next Lithium level is due \n",
                                        AppointmentDates = dates.AddMonths(6 * (i + 1)).ToString("yyyy-MM-dd"),
                                        PatientID = protocol.PatientID.ToString()
                                    });
                                }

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
                        ProviderName = Session["loggedInUser"].ToString(),
                        Potential_Drug_Indication = json
                    };
                    Console.WriteLine(userProtocol);
                    usersDBContext.ProtocolsHistory.Add(protocolsHistory);

                    usersDBContext.Appointments.AddRange(dateArr);
                    usersDBContext.SaveChanges();
                }

                TempData["userData"] = userProtocol.PatientID;
                TempData["patientNamed"] = userProtocol.PatientName;
                return RedirectToAction("Index", "PatientProtocol");
            }
            return View(protocol);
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
