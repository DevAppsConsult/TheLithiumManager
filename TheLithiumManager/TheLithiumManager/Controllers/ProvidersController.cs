using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;

namespace TheLithiumManager.Controllers
{
    public class ProvidersController : Controller
    {
        UsersDBContext usersDBContext = new UsersDBContext();
        // GET: Providers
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

            var providers = usersDBContext.Providers.ToArray();

            return View(providers);
        }

        public ActionResult AddProvider(Providers providers)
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
            var providerNum = usersDBContext.Providers.ToArray();
            var uservalidation = usersDBContext.UserLogins.Where(x => x.userEmail == providers.Email).FirstOrDefault();
            if (uservalidation != null)
            {
                return Json(new { operation = "error", data = "similar user exists" });
            }
            var praticeIDs = int.Parse(Session["PraticeID"].ToString());
            providers.PracticeID = praticeIDs;
            usersDBContext.Providers.Add(providers);
            usersDBContext.SaveChanges();
            // insert into logins table
            // check if user exists in login table first
            
            LoginData login = new LoginData
            {
                userEmail = providers.Email,
                phone_num = providers.Phone,
                provider_name = providers.FirstName + " " + providers.LastName,
                status = "Active",
                policy_agreed = true,
                PracticeID = praticeIDs,
                ProviderID = providers.ID,
                password = Hash(providers.Phone),
                Role=providers.UserType 

            };
            usersDBContext.UserLogins.Add(login);
            usersDBContext.SaveChanges();
            return Json(new {operation="success",data=providers });
        }

        public string Hash(string Password)
        {
            byte[] salt = new byte[16]; // 16 bytes of salt

            using (var rng = RandomNumberGenerator.Create())

            {

                rng.GetBytes(salt);

            }

            var pbkdf2 = new Rfc2898DeriveBytes(Password, salt, 10000); // 10000 iterations

            byte[] hash = pbkdf2.GetBytes(20); // Generate 20 bytes of hash

            return string.Join(";", Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }
        public ActionResult EditProvider(Providers providers)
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
            // fetch provider by ID
            Providers selectedProvider = usersDBContext.Providers.Where(x => x.ID == providers.ID).FirstOrDefault();
            if (selectedProvider != null)
            {
                selectedProvider.FirstName = providers.FirstName;
                selectedProvider.LastName = providers.LastName;
                selectedProvider.Phone = providers.Phone;
                selectedProvider.Speciality = providers.Speciality;
                selectedProvider.Email = providers.Email;
                selectedProvider.Professional_Indication = providers.Professional_Indication;
                selectedProvider.UserType = providers.UserType;
                usersDBContext.SaveChanges();

                return Json(new { operation = "true",data= "update successful" });
            }

            return Json(new { operation = "false",data="user has no record to update!" });
        }
    }
}