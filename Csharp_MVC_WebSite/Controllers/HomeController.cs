using Csharp_MVC_WebSite.DBTool;
using Csharp_MVC_WebSite.EF;
using Csharp_MVC_WebSite.Filter;
using Csharp_MVC_WebSite.Models;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Csharp_MVC_WebSite.Controllers
{
    [LogActionFilter]
    public class HomeController : Controller
    {
        public async Task<ActionResult> Index()
        {
            //Trace.WriteLine("this is trace");
            //Trace.WriteIf(2 > 1, "2>1");
            //Trace.TraceInformation("info");
            //Trace.TraceError("Error");
            //Trace.TraceWarning("warn");
            //Debug.Assert(false, "this is debug");
            //Trace.Assert(false,"this is trace");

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
        [HttpPost]
        public ActionResult UploadExcel(HttpPostedFileBase file) {
            try {
                //List<SomeClass> list = ExcelConvertToList<SomeClass>(file);
                List<SomeClass> list = NPOIConvert<SomeClass>(file);

                return new HttpStatusCodeResult(HttpStatusCode.OK, "File uploaded successfully.");
            } 
            catch(Exception ex) {
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, "Error: " + ex.Message);
            }

         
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

    }

}