using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TheLithiumManager.Models;

namespace TheLithiumManager.Controllers
{
    public class BaseController:Controller
    {
        public BaseController()
        {
            UsersDBContext usersDBContext = new UsersDBContext();
        }
    }
}