using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto.Agreement.Srp;
using System.IO;
using System.Web.Mvc;




namespace Csharp_MVC_WebSite.Controllers
{

    public class OrderController:Controller
    {

		[HttpPost]
		public ActionResult OrderTest()
		{
			string jsonString=string.Empty;
			using (var reader = new StreamReader(Request.InputStream)) { 
				jsonString = reader.ReadToEnd();
			}
				
			var jsonData= JObject.Parse(jsonString);
			string orderID=(string)jsonData["OrderID"];
			string customer = (string)jsonData["Customer"];
			return Json("OK");
		}
	}
}
