using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Xml.Linq;
using TheLithiumManager.Models;
using TheLithiumManager.TebraServiceRef;

namespace TheLithiumManager.Controllers
{
    public class PatientsController : Controller
    {
        UsersDBContext usersDBContext = new UsersDBContext();

        // GET: Patients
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

            // get data from DB 
            /*   var patientRecords = usersDBContext.AllPatients.ToArray();
               Console.WriteLine(patientRecords.Length);

              TempData["PatientRecords"] = patientRecords; */

            return View();
        }

        public JsonResult getPatients()
        {
            var patientRecords = usersDBContext.AllPatients.ToArray();
            return Json(new { data = patientRecords }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult getPatient(string PID)
        {
            var patientRecords = usersDBContext.AllPatients.Where(data => data.PatientID == PID).FirstOrDefault();
            return Json(patientRecords, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SyncPatients()
        {
            KareoServicesClient kareoServicesClient = new KareoServicesClient();


            try
            {

                using (OperationContextScope scope = new OperationContextScope(kareoServicesClient.InnerChannel))
                {
                    // Create a new HTTP header object
                    // check length of table data
                    var saved = usersDBContext.AllPatients.ToList(); ;
                    var request = new RequestHeader
                    {
                        CustomerKey = "w96fr24dn37j", // Example API key
                        User = "kwanka55@gmail.com", // Optional extra headers
                        Password = "Tech2025@!" // Optional extra headers
                    };

                    var reqBody = new GetAllPatientsReq
                    {
                        RequestHeader = request,
                        Filter = new PatientBatchGetFilter { PracticeID = 1 },
                        Fields = new PatientBatchFieldsToReturn { Age = true, FirstName = true, LastName = true, DOB = true, Gender = true,EmailAddress = true,ID=true,AddressLine1=true,LastDiagnosis=true }

                    };

                    if (kareoServicesClient == null)
                    {
                        Console.WriteLine("SOAP Client is null!");
                        return Json(null);
                    }
                    //
                    var response = kareoServicesClient.GetAllPatients(reqBody).Patients.ToList();
                    Console.WriteLine(response);



                    

                    
                    List<Patients> responseLists = new List<Patients>();
                    foreach (var patient in response)
                    {
                        string name = $"{patient.FirstName}-{patient.LastName}".ToLower();
                        DateTime date = DateTime.ParseExact(patient.DOB, "MM/dd/yyyy", CultureInfo.InvariantCulture).Date;
                        string email = patient.EmailAddress.ToLower();
                        string hash = ComputeSha256Hash(name, date, email);
                        responseLists.Add(new Patients { FirstName = patient.FirstName, LastName = patient.LastName, Age = patient.Age, DOB = patient.DOB, Gender = patient.Gender, PatientID = patient.ID, Email = patient.EmailAddress, Address = patient.AddressLine1, Phone = patient.MobilePhone, Hashing = hash });
                    }
                    Console.WriteLine(responseLists);
                    List<Patients> responseListsFin = new List<Patients>();
                    if (saved.Count < responseLists.Count)
                    {
                        for (int k = 0; k < responseLists.Count; k++)
                        {
                            string name = $"{responseLists[k].FirstName}-{responseLists[k].LastName}".ToLower();
                            DateTime date = DateTime.ParseExact(responseLists[k].DOB, "MM/dd/yyyy", CultureInfo.InvariantCulture).Date;
                            string email = responseLists[k].Email.ToLower();

                            string hash = ComputeSha256Hash(name, date, email);

                            var findPateint = saved.Where(x => x.PatientID == responseLists[k].PatientID).FirstOrDefault();
                            if (findPateint == null)
                            {
                                responseListsFin.Add(new Patients { FirstName = responseLists[k].FirstName, LastName = responseLists[k].LastName, Age = responseLists[k].Age, DOB = responseLists[k].DOB, Gender = responseLists[k].Gender, Email = responseLists[k].Email, Address = responseLists[k].Address, Phone = responseLists[k].Phone, Hashing = responseLists[k].Hashing, PatientID = responseLists[k].PatientID });

                            }

                        }
                    }
                    if (saved.Count < responseLists.Count)
                    {
                        if (saved.Count == 0)
                        {
                            responseLists.ForEach(n => usersDBContext.AllPatients.Add(n));
                            usersDBContext.SaveChanges();
                            return Json(responseLists, JsonRequestBehavior.AllowGet);
                        }
                        responseListsFin.ForEach(n => usersDBContext.AllPatients.Add(n));
                        usersDBContext.SaveChanges();
                        return Json(responseListsFin, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(responseLists, JsonRequestBehavior.AllowGet);
                    }


                    

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
            }


            return Json(null);

        }

        [HttpPost]
        public JsonResult EditPatient(Patients patients)
        {
            if (ModelState.IsValid)
            {
                Patients getPatient = usersDBContext.AllPatients.Where(data => data.PatientID == patients.PatientID).FirstOrDefault();
                if (getPatient != null)
                {
                    getPatient.Age = patients.Age;
                    getPatient.FirstName = patients.FirstName;
                    getPatient.LastName = patients.LastName;
                    getPatient.Phone = patients.Phone;
                    getPatient.Email = patients.Email;
                    getPatient.Address = patients.Address;
                    getPatient.DOB = patients.DOB;
                    getPatient.Email = patients.Email.ToString();
                    getPatient.Gender = patients.Gender;
                    getPatient.ClinicalIndication = patients.ClinicalIndication;
                    usersDBContext.SaveChanges();
                    return Json(new { success = true });
                }

                Console.WriteLine(getPatient);
            }


            return Json(new { success = false });
        }

        [HttpPost]
        public JsonResult AddPatient(Patients patient)
        {
            if (ModelState.IsValid)
            {
                string name = $"{patient.FirstName}-{patient.LastName}".ToLower();
                string email = patient.Email?.ToLower() ?? string.Empty;

                // Safe DOB parsing with null and format checks
                DateTime date;
                if (!string.IsNullOrWhiteSpace(patient.DOB))
                {
                    string[] formats = { "dd/MM/yyyy", "yyyy-MM-dd", "MM/dd/yyyy" }; // support multiple formats if needed
                    if (!DateTime.TryParseExact(patient.DOB, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                    {
                        // If parsing fails, return error or set a default
                        return Json(new { success = false, message = "Invalid date format for DOB." });
                    }
                }
                else
                {
                    return Json(new { success = false, message = "DOB is required." });
                }

                // Generate PatientID hash
                string hash = ComputeSha256Hash(name, date, email);
                patient.PatientID = hash;

                // Optional: Ensure phone is preserved
                patient.Phone = patient.Phone;

                // Save patient
                usersDBContext.AllPatients.Add(patient);

                // If protocol is Initiation or Maintenance, create protocol entry
                if (patient.protocolType == "Initiation" || patient.protocolType == "Maintenance")
                {
                    Protocol userProtocol = new Protocol
                    {
                        PatientID = patient.PatientID,
                        PatientName = name,
                        PatientMail = email,
                        PatientDiagnosis = patient.ClinicalIndication
                    };
                    usersDBContext.Protocols.Add(userProtocol);
                }

                usersDBContext.SaveChanges();
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Invalid model state." });
        }


        public ActionResult Del(int ID)
        {
            Patients patientDetails = usersDBContext.AllPatients.Where(x => x.ID == ID).FirstOrDefault();
            if (patientDetails != null)
            {
                // delete appointments and protocols
                List<Appointments> userAppointments = usersDBContext.Appointments.Where(x => x.PatientID == patientDetails.PatientID).ToList();
                Protocol userProtocol = usersDBContext.Protocols.Where(x => x.PatientID == patientDetails.PatientID).FirstOrDefault();
                List<ProtocolsHistory> userProtocolHistory = usersDBContext.ProtocolsHistory.Where(x => x.PatientID == patientDetails.PatientID).ToList();
                if (userProtocol != null)
                {
                    usersDBContext.Protocols.Remove(userProtocol);
                }
                if (userAppointments != null)
                {
                    usersDBContext.Appointments.RemoveRange(userAppointments);
                }
                if (userProtocolHistory != null)
                {
                    usersDBContext.ProtocolsHistory.RemoveRange(userProtocolHistory);
                }

                usersDBContext.AllPatients.Remove(patientDetails);
                usersDBContext.SaveChanges();
                return Json(new { operation = true, data = "record deleted!" });
            }
            return Json(new { operation = false, data = "Error!" });
        }
        public ActionResult Del_All()
        {
            List<Patients> patientDetails = usersDBContext.AllPatients.ToList();
            List<Protocol> allProtocols = usersDBContext.Protocols.ToList();
            List<ProtocolsHistory> protocolHistory = usersDBContext.ProtocolsHistory.ToList();
            List<Appointments> appointments = usersDBContext.Appointments.ToList();
            usersDBContext.AllPatients.RemoveRange(patientDetails);
            usersDBContext.Protocols.RemoveRange(allProtocols);
            usersDBContext.ProtocolsHistory.RemoveRange(protocolHistory);
            usersDBContext.Appointments.RemoveRange(appointments);
            usersDBContext.SaveChanges();
            return Json(new { operation = "success", data = "Deletion completed" });
        }

        [HttpPost]
        public JsonResult filterTable(string filters)
        {
            List<dynamic> selected = new List<dynamic>();
            List<Protocol> getList = usersDBContext.Protocols.Where(x => x.LithiumDrug != null && x.PatientID != null).ToList();
            var patientRecords = usersDBContext.AllPatients.ToArray();
            for (int i = 0; i < getList.Count; i++)
            {
                for (int j = 0; j < patientRecords.Length; j++)
                {
                    if (getList[i].PatientID == patientRecords[j].PatientID)
                    {
                        selected.Add(patientRecords[j]);
                    }
                }

            }
            if (filters == "All Patients")
            {
                List<Patients> allUsers = usersDBContext.AllPatients.Where(x =>x.PatientID != null).ToList();
                return Json(new { data = allUsers }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { data = selected }, JsonRequestBehavior.AllowGet);
        }

       
        public JsonResult filterLitTable()
        {
            List<dynamic> selected = new List<dynamic>();
            List<Protocol> getList = usersDBContext.Protocols.Where(x => x.LithiumDrug != null && x.PatientID != null).ToList();
            var patientRecords = usersDBContext.AllPatients.ToArray();
            for (int i = 0; i < getList.Count; i++)
            {
                for (int j = 0; j < patientRecords.Length; j++)
                {
                    if (getList[i].PatientID == patientRecords[j].PatientID)
                    {
                        selected.Add(patientRecords[j]);
                    }
                }

            }
            
            return Json(new { data = selected }, JsonRequestBehavior.AllowGet);
        }

        public static string ComputeSha256Hash(string name, DateTime dob, string email)
        {
            // Combine all input variables into a single string with a delimiter
            string combinedInput = $"{name.ToLowerInvariant()}|{dob:yyyy-MM-dd}|{email.ToLowerInvariant()}";

            // Use SHA256 to create the hash
            using (SHA256 sha256 = SHA256.Create())
            {
                // Convert the combined string to a byte array
                byte[] bytes = Encoding.UTF8.GetBytes(combinedInput);

                // Compute the hash
                byte[] hashBytes = sha256.ComputeHash(bytes);

                // Convert the byte array to a hexadecimal string
                StringBuilder builder = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    builder.Append(b.ToString("x2")); // x2 formats as two lowercase hex digits
                }

                return builder.ToString();
            }
        }

    }
}
