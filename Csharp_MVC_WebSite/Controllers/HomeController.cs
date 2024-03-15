using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Csharp_MVC_WebSite.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            if (User.Identity.IsAuthenticated)
            {
                ViewBag.Status = "authorized";

                ViewBag.Name=User.Identity.Name;

            }
            else
            {

                ViewBag.Status = "unauthorized";
            }
            return View();
        }

        public ActionResult Contact()
        {
   
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}