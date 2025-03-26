using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;

namespace TheLithiumManager.Controllers
{
    public class ProfileController : Controller
    {
        UsersDBContext usersDBContext = new UsersDBContext();
        // GET: Profile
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

            var userMail = Session["userEmail"].ToString();
            LoginData user = usersDBContext.UserLogins.Where(x => x.userEmail == userMail).FirstOrDefault();

            if(user == null)
            {
                TempData["Error"] = "No record found!";
            }

            return View(user);
        }
        
        public ActionResult Update(LoginData login)
        {
            LoginData loginData = usersDBContext.UserLogins.Where(x => x.userEmail == login.userEmail).FirstOrDefault();
            loginData.Address = login.Address;
            loginData.phone_num = login.phone_num;
            loginData.DoB = login.DoB;
            loginData.provider_name = login.provider_name;
            loginData.userEmail = login.userEmail;
            loginData.Specialization = login.Specialization;

            usersDBContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
