using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TheLithiumManager.Controllers
{
    public class AuthenticationController : Controller
    {
        // GET: login
        public ActionResult Index()
        {
            return View();
        }

        // GET: signup
        public ActionResult Register()
        {

            return View();
        }

        // GET: forgot password
        public ActionResult ForgotPassword()
        {

            return View();
        }
    }
}
