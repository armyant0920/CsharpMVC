using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.POIFS.Crypt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Results;
using System.Web.Mvc;

namespace Csharp_MVC_WebSite.Controllers
{
    public class PaymentController : Controller
    {
        const string TAPPAY_URL = @"https://sandbox.tappaysdk.com/tpc/payment/pay-by-prime";
        const string APIKEY= "partner_BIHDdJrd3tJc92BUOdyB6oJsRlWBQsGh41OnoZriVXQQSU7Yqd8Z1wVY";
        // GET: Payment
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [Route("TapPay")]
        public async Task<JsonResult> TapPay() {   //async Task<ActionResult>

            string orderId = Guid.NewGuid().ToString();
            var data = new
            {
                partner_key = "partner_BIHDdJrd3tJc92BUOdyB6oJsRlWBQsGh41OnoZriVXQQSU7Yqd8Z1wVY",
                prime = "ln_test_utigjeyfutj5867uyjhuty47rythfjru485768tigjfheufhtu5i6ojk",
                amount = 2,
                merchant_id = "armyant0920_LINEPAY",
                details = "linepay $2",
                order_number = orderId,
                cardholder = new
                {
                    phone_number = "+886923456789",
                    name = "kevin_a",
                    email = "kevin_a@email.com",
                    zip_code = "100",
                    address = "台北市天龍區芝麻街1號1樓",
                    national_id = "A123456789"

                },
                result_url = new
                {
                    frontend_redirect_url = "https://tappay.github.io/tappay-web-example/Line_Pay/example/index.html",
                    backend_notify_url = "https://sunbird-special-werewolf.ngrok-free.app/csharpmvc/Home/ReceiveMessage"
                }
            };
            string result=string.Empty;
            using (HttpClient client = new HttpClient()) 
            {
                try 
                {
                    // 設定請求標頭
                    client.DefaultRequestHeaders.Accept.Clear();
                    //client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                    //client.DefaultRequestHeaders.Add("x-api-key", APIKEY);
                    

                    // 建立 JSON 字串
                    //string jsonData = System.Text.Json.JsonSerializer.Serialize(data);
                    string jsonData = JsonConvert.SerializeObject(data);
                    // 建立 StringContent，設定為 JSON 格式
                    StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                    content.Headers.TryAddWithoutValidation("x-api-key", APIKEY);
                    // 發送 POST 請求
                    HttpResponseMessage response = await client.PostAsync(TAPPAY_URL, content);
                    if (!response.IsSuccessStatusCode)
                    {   
                        string errorDetails = await response.Content.ReadAsStringAsync();
                        throw new Exception($"HTTP {(int)response.StatusCode} - {response.ReasonPhrase}: {errorDetails}");
                    }
                    // 確保回應成功
                    //response.EnsureSuccessStatusCode();

                    // 讀取回應內容
                    result = await response.Content.ReadAsStringAsync();

                    var jsonObject = JObject.Parse(result);
                    string paymentUrl = jsonObject["payment_url"].ToString();

                    Console.WriteLine($"paymentUrl=:{paymentUrl}");
                    return Json( new { status = "success",payment_url=paymentUrl });
                }
                catch (Exception ex) 
                {
                    return Json(new { status = "error", message = ex.Message });
                    //return new HttpStatusCodeResult(500, ex.Message);
            
                }

                //return Json{ new { status="success"}};
                //return Content(result,"application/json");
            }
        }
    }
}