using Csharp_MVC_WebSite.DBTool;
using Csharp_MVC_WebSite.EF;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Csharp_MVC_WebSite.Controllers
{
    public class HomeController : Controller
    {
        public async Task<ActionResult> Index()
        {
            SqlDbHelper _dbhelper = new SqlDbHelper();

            List<Product> list = new List<Product>();
            string sql = @"select * from product where productno in 
            (SELECT top 5 productNo FROM OrderItems group by productNo order by sum(quantity) Desc)";
            DataTable dt = await _dbhelper.getDataTableAsync(sql);

           
            //DataTable dt = _dbhelper.getDataTable(sql, null);
            foreach (DataRow dr in dt.Rows) { 
                Product product = new Product();
                product.SetValueFromDataRow(dr);
                list.Add(product);  
            }

            ViewBag.productlist = list;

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

        public ActionResult ChangeLanguage(string lang) {
            Session["lang"] = lang;
            return RedirectToAction("Index","Home",new  {language=lang });
        }
    }
}