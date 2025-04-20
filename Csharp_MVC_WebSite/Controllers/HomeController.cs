using Azure;
using Azure.AI.DocumentIntelligence;
using Csharp_MVC_WebSite.CacheTool;
using Csharp_MVC_WebSite.DBTool;
using Csharp_MVC_WebSite.EF;
using Csharp_MVC_WebSite.Filter;
using Csharp_MVC_WebSite.Models;
using Csharp_MVC_WebSite.Tool;
using Google.Apis.Auth;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NPOI.POIFS.Crypt.Dsig;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using OfficeOpenXml;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web;

using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Windows.Documents;
using static System.Net.Mime.MediaTypeNames;
using DocumentPage = Azure.AI.DocumentIntelligence.DocumentPage;

namespace Csharp_MVC_WebSite.Controllers
{
    [LogActionFilter]
    public class HomeController : Controller
    {
        SqlDbHelper _dbhelper = new SqlDbHelper();

        IDatabase db;

        public static string MY_MSG = string.Empty;

        public HomeController() {
            if (MvcApplication.isRedisOn) 
            {
              db  = MvcApplication.RedisConnection.GetDatabase();
            }
            
        }
        [Cached(DurationSeconds = 240,SlidingSeconds =120, Prefix = "HomeIndex")]
        public async Task<ActionResult> Index()
        {
            //Trace.WriteLine("this is trace");
            //Trace.WriteIf(2 > 1, "2>1");
            //Trace.TraceInformation("info");
            //Trace.TraceError("Error");
            //Trace.TraceWarning("warn");
            //Debug.Assert(false, "this is debug");
            //Trace.Assert(false,"this is trace");

            string sql = @"select * from product where productno in 
            (SELECT top 5 productNo FROM OrderItems group by productNo order by sum(quantity) Desc)";

            DataTable dt = null;
           
            //string cacheKey = $"5Products";

            //string cacheData = await db.StringGetAsync(cacheKey);
            //if (!string.IsNullOrEmpty(cacheData))
            //{
            //    dt = JsonConvert.DeserializeObject<DataTable>(cacheData);

            //}
            //else {
                
            //    dt = await _dbhelper.getDataTableAsync(sql);
            //    string json = JsonConvert.SerializeObject(dt);
            //    await db.StringSetAsync(cacheKey, json);
            //}

            List<Product> list = new List<Product>();
            dt = await _dbhelper.getDataTableAsync(sql);
           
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

        [HttpPost]
        public ActionResult DownloadExcel() {
            try 
            {
                string dirPath = Server.MapPath("~/Uploads/");
                string filePath = Path.Combine(dirPath, "Export2.xlsx");
                if (!System.IO.File.Exists(filePath))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.NotFound, "File Not Found");
                }

                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                // 回傳檔案
                return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            }
            catch (Exception ex) 
            {
                return new HttpStatusCodeResult(500, "Error: " + ex.Message);
            }

        }

        [HttpPost]
        public ActionResult UploadExcel(HttpPostedFileBase file) {
            try 
            {
                //List<SomeClass> list = ExcelConvertToList<SomeClass>(file);
                //List<SomeClass> list = NPOIConvert<SomeClass>(file);
                DataTable dataTable = null;
                if (file == null  || file.ContentLength <= 0) 
                { 
                    throw new NullReferenceException("file is empty");
                }

          
                using (var stream = file.InputStream)
                {
                    // 調用新的方法進行轉換
                    dataTable= ConvertStreamToDataTable(stream);
                }

                var table = new TagBuilder("table");
                var header = new TagBuilder("tr");
                foreach (DataColumn col in dataTable.Columns)
                {
                    var headerCell = new TagBuilder("th")
                    {
                        InnerHtml = col.ColumnName
                    };
                    header.InnerHtml += headerCell.ToString();
                }
                foreach (DataRow dr in dataTable.Rows)
                {
                    var row = new TagBuilder("tr");
                    foreach (var col in dr.ItemArray)
                    {
                        var cell = new TagBuilder("td")
                        {
                            InnerHtml = col.ToString()
                        };
                        row.InnerHtml += cell.ToString();
                    }
                    table.InnerHtml += row.ToString();
                }
                var htmlString= MvcHtmlString.Create(table.ToString());
                return Content(htmlString.ToString(), "text/html");
                

                //return new HttpStatusCodeResult(HttpStatusCode.OK, "File uploaded successfully.");
            } 
            catch(Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, "Error: " + ex.Message);
            }

         
        }

        
        public DataTable ConvertStreamToDataTable(Stream stream)
        {
            DataTable dataTable = new DataTable();  
            try 
            {
                // 使用NPOI來讀取Excel
                IWorkbook workbook = new XSSFWorkbook(stream);
                ISheet sheet = workbook.GetSheetAt(0);

                // 獲取首行作為表頭
                IRow headerRow = sheet.GetRow(0);
                int cellCount = headerRow.LastCellNum;

                // 將表頭添加為DataTable的列
                for (int i = 0; i < cellCount; i++)
                {
                    string columnName = headerRow.GetCell(i).ToString();
                    dataTable.Columns.Add(columnName);
                }

                // 迭代每一行並將數據添加到DataTable中
                for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                {
                    IRow row = sheet.GetRow(i);

                    // 忽略空行
                    if (row == null || row.Cells.All(cell => cell.CellType == CellType.Blank))
                        continue;

                    DataRow dataRow = dataTable.NewRow();
                    for (int j = row.FirstCellNum; j < cellCount; j++)
                    {
                        if (row.GetCell(j) != null)
                        {
                            dataRow[j] = row.GetCell(j).ToString();
                        }
                    }
                    dataTable.Rows.Add(dataRow);
                }

                
            }
            catch(Exception ex) 
            { 
                Console.WriteLine(ex.Message);
            }
            return dataTable;
        }
        /// <summary>
        /// 如果不透過套件,二進位資料直接讀取會變成無法解析的亂碼
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult UploadExcel2(HttpPostedFileBase file) {
            List<string> lines = new List<string>();
            string result = string.Empty;
            if (file != null && file.ContentLength > 0)
            {
                try
                {
                 
                    using (var stream = file.InputStream)
                    using (var reader = new StreamReader(stream))
                    {
                        while (!reader.EndOfStream)
                        {
                            lines.Add(reader.ReadLine());
                        }
                    }


                    foreach (string line in lines) {
                        Console.WriteLine(line);
                        result += line + "\n";
                    }
     
                }
                catch (Exception ex)
                {
                    // Handle exception
                    ViewBag.Message = "Error: " + ex.Message;
                    return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, "Error: " + ex.Message);
                }
            }
            else
            {
                ViewBag.Message = "Please select a file.";
                return View("Index");
            }

            ViewBag.Message = "File uploaded successfully.";

            return new HttpStatusCodeResult(HttpStatusCode.OK, result);
        }



        private List<T> NPOIConvert<T>(HttpPostedFileBase file) where T : new()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            List<T> list = new List<T>();
            if (file != null && file.ContentLength > 0)
            {
                try
                {
                    using (var stream =file.InputStream)
                    {
                        IWorkbook workbook = new XSSFWorkbook(stream);
                        ISheet sheet = workbook.GetSheetAt(0);
                   
                        List<T> objects = new List<T>();
                        IRow headRow = sheet.GetRow(0);
                        int cellCount = headRow.Cells.Count;

                        for (int i=sheet.FirstRowNum+1; i <= sheet.LastRowNum; i++)
                        {
                            IRow row = sheet.GetRow(i);
                            if (row == null || row.Cells.All(cell => cell.CellType == CellType.Blank))
                                continue;

                            T obj = new T();
                            for (int j = row.FirstCellNum; j < cellCount; j++)
                            {
                                if (j >= 0 && row.GetCell(j) != null)
                                {
                                    PropertyInfo propertyInfo = typeof(T).GetProperty(headRow.GetCell(j).StringCellValue);
                                    if (propertyInfo != null)
                                    {
                                        object value = row.GetCell(j).ToString();
                                        if (value != null)
                                        {
                                            if (propertyInfo.PropertyType.IsEnum)
                                            {
                                                propertyInfo.SetValue(obj, Enum.Parse(propertyInfo.PropertyType, value.ToString()));
                                            }
                                            else
                                            {
                                                propertyInfo.SetValue(obj, Convert.ChangeType(value, propertyInfo.PropertyType));
                                            }
                                        }
                                    }
                                }
                            }
                            objects.Add(obj);
                        }

                        return objects;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                throw new NullReferenceException("file is empty");
            }

        }

        private List<T> ExcelConvertToList<T>(HttpPostedFileBase file) where T : new()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            List<T> list = new List<T>();
            if (file != null && file.ContentLength > 0)
            {
                try
                {
                    using (var package = new ExcelPackage(file.InputStream))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                        List<T> objects = new List<T>();

                        for (int row = 2; row <= worksheet.Dimension.End.Row; row++)
                        {
                            T obj = new T();
                            for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                            {
                                PropertyInfo propertyInfo = typeof(T).GetProperty(worksheet.Cells[1, col].Value.ToString());
                                if (propertyInfo != null)
                                {
                                    object value = worksheet.Cells[row, col].Value;
                                    if (value != null)
                                    {
                                        if (propertyInfo.PropertyType.IsEnum)
                                        {
                                            propertyInfo.SetValue(obj, Enum.Parse(propertyInfo.PropertyType, value.ToString()));
                                        }
                                        else
                                        {
                                            propertyInfo.SetValue(obj, Convert.ChangeType(value, propertyInfo.PropertyType));
                                        }
                                    }
                                }
                            }
                            objects.Add(obj);
                        }

                        return objects;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                throw new NullReferenceException("file is empty");
            }

        }

        private class SomeClass { 
            public SomeClass() { }
            public string ProductName { get; set; }

            [RegularExpression(@"^\d{1,3}(\.\d{1,2})?$", ErrorMessage = "請輸入正確的格式，最多3位整數和2位小數")]
            public float UnitsInStock { get; set; }
            public bool Discontinued { get; set; }

        }

        public ActionResult AllAction() {
            Dictionary<string, List<string>> allActions = new Dictionary<string, List<string>>();

            List<string> controllers = ControllerHelper.GetAllController();
            foreach (string controller in controllers)
            {
                List<string> actions = ControllerHelper.GetAllActionNames(controller);

                allActions.Add(controller, actions);
            }

            return Json(allActions, JsonRequestBehavior.AllowGet);

        }

        public ActionResult SomeTest(string name,string stock,string discount) { 
        
            SomeClass some = new SomeClass();
            some.ProductName = name;
            some.UnitsInStock=float.Parse(stock);
            some.Discontinued = bool.Parse(discount);
            return Json(some,JsonRequestBehavior.AllowGet);
        }

        public ActionResult Test() {

            return View();
        }
        [HttpPost]
        public ActionResult Test(TestClass mytest ) {
            try {
                if (ModelState.IsValid)
                {
                    Console.WriteLine("received:" + mytest);
                    return View("Index");
                }
                else
                {
                    return View();

                }
               
        
               
            }
            catch (Exception ex) { 
                Console.WriteLine(ex.Message);
                //return new HttpStatusCodeResult(HttpStatusCode.BadRequest, ex.Message);
                return View();
            }
            
        }


        public async Task<ActionResult> Translate() {

            string key = "f63d7afe37be42f68a23f5a1d5163ed0";
            string endpoint = "https://api.cognitive.microsofttranslator.com";
            string location = "eastus";
            // Input and output languages are defined as parameters.
            string route = "/translate?api-version=3.0&from=en&to=zh-tw";
            string textToTranslate = "I would really like to drive your car around the block a few times!";
            object[] body = new object[] { new { Text = textToTranslate } };
            var requestBody = JsonConvert.SerializeObject(body);

            using (var client = new HttpClient())
            using (var request = new HttpRequestMessage())
            {
                // Build the request.
                request.Method = HttpMethod.Post;
                request.RequestUri = new Uri(endpoint + route);
                request.Content = new StringContent(requestBody, Encoding.UTF8,"application/json");
                request.Headers.Add("Ocp-Apim-Subscription-Key", key);
                // location required if you're using a multi-service or regional (not global) resource.
                request.Headers.Add("Ocp-Apim-Subscription-Region", location);

                // Send the request and get response.
                HttpResponseMessage response = await client.SendAsync(request).ConfigureAwait(false);
                // Read response as a string.
                string result = await response.Content.ReadAsStringAsync();
                Console.WriteLine(result);
                return Json(result);
                
            }
        }

        public async Task<ActionResult> DocumentIntelligence()
        {
            try {
                //set `<your-endpoint>` and `<your-key>` variables with the values from the Azure portal to create your `AzureKeyCredential` and `DocumentIntelligenceClient` instance
                string endpoint = "https://armyantai.cognitiveservices.azure.com";
                string key = "fdfe09a092d34f209f6ec6fd222299ed";
                AzureKeyCredential credential = new AzureKeyCredential(key);
                DocumentIntelligenceClient client = new DocumentIntelligenceClient(new Uri(endpoint), credential);

                List<string> ans = new List<string>();

                //sample document
                Uri fileUri = new Uri("https://raw.githubusercontent.com/Azure-Samples/cognitive-services-REST-api-samples/master/curl/form-recognizer/sample-layout.pdf");

                AnalyzeDocumentContent content = new AnalyzeDocumentContent()
                {
                    UrlSource = fileUri
                };

                Operation<AnalyzeResult> operation = await client.AnalyzeDocumentAsync(WaitUntil.Completed, "prebuilt-layout", content);

                AnalyzeResult result = operation.Value;

                foreach (DocumentPage page in result.Pages)
                {

                    Console.WriteLine($"Document Page {page.PageNumber} has {page.Lines.Count} line(s), {page.Words.Count} word(s)," +
                        $" and {page.SelectionMarks.Count} selection mark(s).");
                    ans.Add(string.Format($"Document Page {page.PageNumber} has {page.Lines.Count} line(s), {page.Words.Count} word(s)," +
                        $" and {page.SelectionMarks.Count} selection mark(s)."));
                    for (int i = 0; i < page.Lines.Count; i++)
                    {
                        DocumentLine line = page.Lines[i];

                        Console.WriteLine($"  Line {i}:");
                        Console.WriteLine($"    Content: '{line.Content}'");
                        Console.Write("    Bounding polygon, with points ordered clockwise:");
                        ans.Add(string.Format($"  Line {i}:"));
                        ans.Add(string.Format($"    Content: '{line.Content}'"));
                        ans.Add(string.Format("    Bounding polygon, with points ordered clockwise:"));

                        for (int j = 0; j < line.Polygon.Count; j += 2)
                        {
                            Console.Write($" ({line.Polygon[j]}, {line.Polygon[j + 1]})");
                            ans.Add(string.Format($" ({line.Polygon[j]}, {line.Polygon[j + 1]})"));
                        }

                        Console.WriteLine();
                    }

                    for (int i = 0; i < page.SelectionMarks.Count; i++)
                    {
                        DocumentSelectionMark selectionMark = page.SelectionMarks[i];

                        Console.WriteLine($"  Selection Mark {i} is {selectionMark.State}.");

                        Console.WriteLine($"    State: {selectionMark.State}");

                        Console.Write("    Bounding polygon, with points ordered clockwise:");

                        ans.Add(string.Format($"  Selection Mark {i} is {selectionMark.State}."));
                        ans.Add(string.Format($"    State: {selectionMark.State}"));
                        ans.Add(string.Format("    Bounding polygon, with points ordered clockwise:"));


                        //for (int j = 0; j < selectionMark.Polygon.Count; j++)
                        //{
                        //    Console.Write($" ({selectionMark.Polygon[j]}, {selectionMark.Polygon[j + 1]})");
                        //    ans.Add(string.Format($" ({selectionMark.Polygon[j]}, {selectionMark.Polygon[j + 1]})"));
                        //}

                        Console.WriteLine();
                    }
                }

                for (int i = 0; i < result.Paragraphs.Count; i++)
                {
                    DocumentParagraph paragraph = result.Paragraphs[i];

                    Console.WriteLine($"Paragraph {i}:");
                    Console.WriteLine($"  Content: {paragraph.Content}");
                    ans.Add(string.Format($"Paragraph {i}:"));
                    ans.Add(string.Format($"  Content: {paragraph.Content}"));

                    if (paragraph.Role != null)
                    {
                        Console.WriteLine($"  Role: {paragraph.Role}");
                        ans.Add(string.Format($"  Role: {paragraph.Role}"));
                    }
                }

                foreach (DocumentStyle style in result.Styles)
                {
                    // Check the style and style confidence to see if text is handwritten.
                    // Note that value '0.8' is used as an example.

                    bool isHandwritten = style.IsHandwritten.HasValue && style.IsHandwritten == true;

                    if (isHandwritten && style.Confidence > 0.8)
                    {
                        Console.WriteLine($"Handwritten content found:");
                        ans.Add(string.Format($"Handwritten content found:"));

                        foreach (DocumentSpan span in style.Spans)
                        {
                            var handwrittenContent = result.Content.Substring(span.Offset, span.Length);
                            Console.WriteLine($"  {handwrittenContent}");
                            ans.Add(string.Format($"  {handwrittenContent}"));
                        }
                    }
                }

                for (int i = 0; i < result.Tables.Count; i++)
                {
                    DocumentTable table = result.Tables[i];

                    Console.WriteLine($"Table {i} has {table.RowCount} rows and {table.ColumnCount} columns.");

                    ans.Add(string.Format($"Table {i} has {table.RowCount} rows and {table.ColumnCount} columns."));

                    foreach (DocumentTableCell cell in table.Cells)
                    {
                        Console.WriteLine($"  Cell ({cell.RowIndex}, {cell.ColumnIndex}) is a '{cell.Kind}' with content: {cell.Content}");
                        ans.Add(string.Format($"  Cell ({cell.RowIndex}, {cell.ColumnIndex}) is a '{cell.Kind}' with content: {cell.Content}"));
                    }
                }
                return Json(ans);

            } 
            catch (Exception ex) 
            { 
                Console.WriteLine(ex.Message);
                return Json(string.Format($"{ex.Message}\n{ex.StackTrace}"));
            }
            
        }



        [HttpPost]
        public async Task<ActionResult> QueryDB(string sql)
        {
            DataTable dt = await _dbhelper.getDataTableAsync(sql);
            
            return Json(DataHandler.DataTableToDict(dt));
        }

        [HttpPost]
        public ActionResult GetReceiptInfo() {

            try 
            {
                // 创建一个字典来存储所有参数
                var allParameters = new Dictionary<string, object>();

                // 获取查询字符串参数
                foreach (var key in Request.QueryString.AllKeys)
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        allParameters[key] = Request.QueryString[key];
                    }
                }

                // 获取表单参数
                foreach (var key in Request.Form.AllKeys)
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        allParameters[key] = Request.Form[key];
                    }
                }

                // 获取 JSON 请求体
                using (StreamReader reader = new StreamReader(Request.InputStream))
                {
                    string requestBody = reader.ReadToEnd();
                    if (!string.IsNullOrEmpty(requestBody))
                    {
                        var jsonSerializer = new JavaScriptSerializer();
                        var jsonParameters = jsonSerializer.Deserialize<Dictionary<string, object>>(requestBody);
                        foreach (var key in jsonParameters.Keys)
                        {
                            allParameters[key] = jsonParameters[key];
                        }
                    }
                }

                foreach (var param in allParameters)
                {
                    Debug.WriteLine($"Key: {param.Key}, Value: {param.Value}");
                }

                string tempPath = AppDomain.CurrentDomain.BaseDirectory;
                //string tempPath = Path.GetTempPath();
                string dir = Path.Combine(tempPath, "LOG");
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                string tempFileName = string.Format(Guid.NewGuid().ToString() + ".log");

                //tempFileName = Path.ChangeExtension(tempFileName, "log");

                //System.IO.File.WriteAllText(tempFileName,allParameters.ToString());
                var serializer = new JavaScriptSerializer();
                string jsonString = serializer.Serialize(allParameters);
                
                System.IO.File.WriteAllText(Path.Combine(dir, tempFileName), jsonString);


                return Json(allParameters);
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
            
            }

            return null;

        }

        public async Task<ActionResult> ExecuteSql()
        {

         
            //string sql = request["sql"].ToString();
            //var parameters = request["parameters"].ToObject<Dictionary<string, string>>();
            //int result = await _dbhelper.ExecuteNonQueryAsync(sql, parameters);

            // 创建一个字典来存储所有参数
            var allParameters = new Dictionary<string, object>();

            // 获取查询字符串参数
            foreach (var key in Request.QueryString.AllKeys)
            {
                if (!string.IsNullOrEmpty(key))
                {
                    allParameters[key] = Request.QueryString[key];
                }
            }

            // 获取表单参数
            foreach (var key in Request.Form.AllKeys)
            {
                if (!string.IsNullOrEmpty(key))
                {
                    allParameters[key] = Request.Form[key];
                }
            }

            // 路由數據
            //foreach (var key in Request.RequestContext.RouteData.Values.Keys)
            //{
            //    allParameters[key] = Request.RequestContext.RouteData.Values[key]?.ToString();
            //}

            // 获取 JSON 请求体
            using (StreamReader reader = new StreamReader(Request.InputStream))
            {
                string requestBody = reader.ReadToEnd();
                if (!string.IsNullOrEmpty(requestBody))
                {
                    var jsonSerializer = new JavaScriptSerializer();
                    var jsonParameters = jsonSerializer.Deserialize<Dictionary<string, object>>(requestBody);
                    foreach (var key in jsonParameters.Keys)
                    {
                        allParameters[key] = jsonParameters[key];
                    }
                }
            }

            foreach (var param in allParameters)
            {
                Debug.WriteLine($"Key: {param.Key}, Value: {param.Value}");
            }
            int result = 0;
            result = await _dbhelper.ExecuteNonQueryAsync((string)allParameters["sql"], allParameters);

            
            if (result > 0)
            {
                return  Json (new { message = "Article status updated successfully." });
            }
            else
            {
                return Json(new { message = "Error updating article status." });
            }

        }

        [HttpPost]

        public async Task<ActionResult> GoogleLogin(string credential)
        {
            try
            {
                var payload = await GoogleJsonWebSignature.ValidateAsync(credential);
                // payload 包含用户的 Google 账号信息，如 email, name 等
                // 在这里处理登录逻辑，例如创建或更新用户会话

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                // 处理异常
                ViewBag.ErrorMessage = ex.Message;
                return RedirectToAction("Login", "Home");
            }
        }

        [HttpPost]
        public ActionResult ReceiveMessage() {
            string jsonString = string.Empty;
            string msg  = string.Empty;
            using (var reader = new StreamReader(Request.InputStream))
            {
                jsonString = reader.ReadToEnd();
            }

            var jsonData = JObject.Parse(jsonString);
            MY_MSG = string.Empty;
            foreach (var item in jsonData) {
                msg += $"key:{item.Key} value:{item.Value}\n";
            }
            MY_MSG = msg;
       
            return Json(msg);
        }

        public ActionResult ShowMsg() {
            return Json(MY_MSG,JsonRequestBehavior.AllowGet);
        }


    }

}