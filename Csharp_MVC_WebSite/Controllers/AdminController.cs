using Csharp_MVC_WebSite.Filter;
using Microsoft.SqlServer.Server;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Http.Results;
using System.Web.Mvc;

namespace Csharp_MVC_WebSite.Controllers
{
    /// <summary>
    /// 管理員限定的controller,進行參數設定或測試功能
    /// </summary>
    [Authorize]
    [LogActionFilter]
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult updateConfig(string key,string value) {
            try {
                #region winform那套不能用
                //// 讀取現有的設定
                ////string exePath= Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                ////string configPath = Path.Combine(exePath, "web.config");
                //Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                ////Configuration config = ConfigurationManager.OpenExeConfiguration(configPath);
                //AppSettingsSection appSettings = config.AppSettings;
                //// 如果存在指定的 key，則更新其值；否則，新增一對 key-value
                //if (appSettings.Settings[key] != null)
                //{
                //    appSettings.Settings[key].Value = value;
                //}
                //else
                //{
                //    appSettings.Settings.Add(key, value);
                //}

                //// 儲存變更
                //config.Save(ConfigurationSaveMode.Modified);
                //ConfigurationManager.RefreshSection("appSettings");
                //return Content("update success!");
                #endregion
                Configuration config = WebConfigurationManager.OpenWebConfiguration("~");
                //key = "test";
                //value = "test";
                if (config.AppSettings.Settings[key] != null)
                {
                    config.AppSettings.Settings[key].Value = value;
                }
                else {
                    config.AppSettings.Settings.Add(key, value);
                }
                
                config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection("appSettings");
                return Content("update success!");

            }
            catch (Exception ex) { 
                Console.WriteLine(ex.Message);
                return Content(ex.Message);
            }
            
        }
    }
}