using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Web;
using System.Web.Mvc;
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
            return Json(new {data = patientRecords }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult getPatient(int PID)
        {
            var patientRecords = usersDBContext.AllPatients.Where(data => data.ID == PID).FirstOrDefault();
            return Json(patientRecords, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SyncPatients() {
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
                        Fields = new PatientBatchFieldsToReturn { Age = true, FirstName = true, LastName = true, DOB = true, Gender = true }

                    };

                    if (kareoServicesClient == null)
                    {
                        Console.WriteLine("SOAP Client is null!");
                        return Json(null);
                    }
                    //
                    var response = kareoServicesClient.GetAllPatients(reqBody).Patients.ToList();
                    Console.WriteLine(response);
                   


                    var reqBody2 = new GetAllPatientsReq
                    {
                        RequestHeader = request,
                        Filter = new PatientBatchGetFilter { PracticeID = 1 },
                        Fields = new PatientBatchFieldsToReturn {EmailAddress = true,AddressLine1 = true }

                    };
                    
                    var resp = kareoServicesClient.GetAllPatients(reqBody2).Patients.ToList();
                    Console.WriteLine(resp);
                    List<Patients> responseLists = new List<Patients>();
                    foreach (var patient in resp.Select((value, index) => new { value, index }))
                    {
                        string fingerprint = $"{response[patient.index].FirstName}-{response[patient.index].LastName}-{response[patient.index].DOB}-{patient.value.EmailAddress}".ToLower();
                        string hash = ComputeSha256Hash(fingerprint);
                        responseLists.Add(new Patients { FirstName = response[patient.index].FirstName, LastName = response[patient.index].LastName, Age = response[patient.index].Age, DOB = response[patient.index].DOB, Gender = response[patient.index].Gender, PatientID = response[patient.index].ID, Email = patient.value.EmailAddress,Address = patient.value.AddressLine1,Phone = patient.value.MobilePhone,Hashing = hash });
                    }
                    Console.WriteLine(responseLists);
                    List<Patients> responseListsFin = new List<Patients>();
                    if (saved.Count< responseLists.Count)
                    {
                        for (int k = 0; k < responseLists.Count; k++)
                        {
                           
                           var findPateint =  saved.Find(x => x.Hashing == responseLists[k].Hashing);
                            if (findPateint == null)
                            {
                                responseListsFin.Add(new Patients { FirstName = responseLists[k].FirstName, LastName = responseLists[k].LastName, Age = responseLists[k].Age, DOB = responseLists[k].DOB, Gender = responseLists[k].Gender, Email = responseLists[k].Email, Address = responseLists[k].Address, Phone = responseLists[k].Phone,Hashing = responseLists[k].Hashing });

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
                   

                  // return Json(responseLists, JsonRequestBehavior.AllowGet);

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
                Patients getPatient = usersDBContext.AllPatients.Where(data => data.ID == patients.ID).FirstOrDefault();
                if (getPatient != null) {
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
          

            return Json(new {success=false});
        }

        [HttpPost]
        public JsonResult AddPatient(Patients patient) {
            if (ModelState.IsValid)
            {
                // first get last id
                var lastPatientID = usersDBContext.AllPatients.ToArray();
                int pID = int.Parse(lastPatientID[lastPatientID.Length - 1].PatientID) + 1;
                patient.PatientID = pID.ToString();
                usersDBContext.AllPatients.Add(patient);
                usersDBContext.SaveChanges(); 
                return Json(new { success = true });
            }
            return Json(new {success = false});

        }

        public ActionResult Del(int ID)
        {
            Patients patientDetails = usersDBContext.AllPatients.Where(x => x.ID == ID).FirstOrDefault();
            if (patientDetails!=null)
            {
                usersDBContext.AllPatients.Remove(patientDetails);
                usersDBContext.SaveChanges();
                return Json(new { operation = true, data = "record deleted!" });
            }
           return Json(new { operation = false, data = "Error!" });
        }
        public ActionResult Del_All()
        {
            List<Patients> patientDetails = usersDBContext.AllPatients.ToList();
            usersDBContext.AllPatients.RemoveRange(patientDetails);
            usersDBContext.SaveChanges();
            return Json(new { operation = "success", data = "Deletion completed" });
        }

        [HttpPost]
        public JsonResult filterTable(string filters)
        {
            List<dynamic> selected = new List<dynamic>();
            List<Protocol> getList = usersDBContext.Protocols.Where(x => x.LithiumDrug !=null && x.PatientID != null).ToList();
            var patientRecords = usersDBContext.AllPatients.ToArray();
            for (int i = 0; i < getList.Count; i++)
            {
                for (int j = 0; j < patientRecords.Length;  j++)
                {
                    if (getList[i].PatientID == patientRecords[j].ID.ToString())
                    {
                        selected.Add(patientRecords[j]);
                    }
                }
                
            }
            if(filters == "All Patients")
            {
                return Json(new { data = patientRecords }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { data = selected }, JsonRequestBehavior.AllowGet);
        }
        public static string ComputeSha256Hash(string rawData)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }
        }
    }
       
}
