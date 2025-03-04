using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TheLithiumManager.Controllers
{
    public class ProvidersResourceController : Controller
    {
        // GET: ProvidersResource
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

            return View();
        }
    }
}
