using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;

namespace TheLithiumManager.Controllers
{
    public class AuthenticationController : Controller
    {
        UsersDBContext usersDBContext = new UsersDBContext();
        // GET: login
        public ActionResult Index()
        {
            Session.RemoveAll();
            return View();
        }

        // GET: signup
        public ActionResult Register()
        {

            return View();
        }
        [HttpPost]
        [ActionName("Register")]
        public ActionResult Register_Post(LoginData lgd)
        {
            // check if email already in DB
            var uName = lgd.userEmail;
            lgd.password = Hash(lgd.password);
            lgd.PracticeID = 0;
            if (lgd.policy_agreed) { lgd.status = "Active"; }
         
            LoginData loginData = (LoginData)usersDBContext.UserLogins.Where(data => data.userEmail == uName).FirstOrDefault();
            
            if(loginData != null && loginData.userEmail == uName)
            {
                
                TempData["errorMessage"] = "Email already exists, use another mail";
                return View();
            }
            // if user is not found and after data input validation post to DB 
            if(lgd.userEmail == null || lgd.password == null || lgd.provider_name == null || lgd.phone_num == null || lgd.policy_agreed == false)
            {
                TempData["errorMessage"] = "All fields are required!";
                return View();
            }
           usersDBContext.UserLogins.Add(lgd);
           usersDBContext.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        // GET: forgot password
        public ActionResult ForgotPassword()
        {
            
            return View();
        }

        public ActionResult Logout() {

            Session.Clear();
            return RedirectToAction("Index", "Authentication");
        }
        [HttpPost]
        public ActionResult Login(LoginData lgd) {
            var uName = lgd.userEmail; 
            var uPassword = lgd.password;
            if(lgd.userEmail==null || lgd.password == null)
            {
                TempData["errorMessage"] = "Email/Password cannot be empty";
                return RedirectToAction("Index", "Authentication");
            }
            // sanitize data and check DB for matches 
            var loginSuccessful = false;

            LoginData loginData = (LoginData)usersDBContext.UserLogins.Where(data => data.userEmail == uName).FirstOrDefault();
           
            // check password Harsh
            if (loginData != null && loginData.userEmail == uName)
            {
                loginSuccessful = Verify(loginData.password, lgd.password);
            }
            if (loginSuccessful)
            {
                Session["loggedInUser"] = loginData.provider_name;
                Session["login_st"] = true;
                Session["PraticeID"] = loginData.PracticeID;
                Session["userEmail"] = loginData.userEmail;
                return RedirectToAction("Index", "Home");
            }
            if(loginData == null)
            {
                TempData["errorMessage"] = "user not found";
            }else if(loginSuccessful == false)
            {
                TempData["errorMessage"] = "wrong password";
            }


                return RedirectToAction("Index", "Authentication");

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


        public bool Verify(string PasswordHash, string inputPassword)
        {
            var hashPassword = PasswordHash.Split(';');
            var getSalt = Convert.FromBase64String(hashPassword[0]);
            var getHash = Convert.FromBase64String((string)hashPassword[1]);

            var pbkdf2 = new Rfc2898DeriveBytes(inputPassword, getSalt, 10000); // 10000 iterations

            byte[] hash = pbkdf2.GetBytes(20); // Generate 20 bytes of hash

            return Convert.ToBase64String(getHash) == Convert.ToBase64String(hash);
        }


    }
}
