using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;

namespace TheLithiumManager.Controllers
{
    public class HomeController : Controller
    {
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
            // get information from DB
            var totalPatients = usersDBContext.AllPatients.ToArray();
            var totalProviders = usersDBContext.Providers.ToArray();
            var protocols = usersDBContext.Protocols.ToArray();
            List<Protocol> list = new List<Protocol>();
            DateTime now = DateTime.Now;
            foreach (var item in protocols)
            {
                DateTime enteredDate = DateTime.Parse(item.NextLabWorkDate, new CultureInfo("en-US", true));
                if (enteredDate>now)
                {
                    list.Add(new Protocol { NextLabWorkDate = item.NextLabWorkDate });
                }
            }
            Home homeData = new Home
            {
                NumberPatients = totalPatients.Length,
                totalProvider = totalProviders.Length,
                overDue = list.Count
            };
            return View(homeData);
        }
    }
}