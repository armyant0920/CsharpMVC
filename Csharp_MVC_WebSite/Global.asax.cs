using Csharp_MVC_WebSite.Service;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Microsoft.AspNet.SignalR;
using Microsoft.Owin.Builder;
using StackExchange.Redis;

namespace Csharp_MVC_WebSite
{
    public class MvcApplication : System.Web.HttpApplication
    {
        public static ConnectionMultiplexer RedisConnection;
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
       
            //DeviceService.StartCheck();
            // 配置SignalR路由
            //RouteTable.Routes.MapRoute(
            //    name: "Default",
            //    url: "{controller}/{action}/{id}",
            //    defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            //);

            // Long Polling 最長連接時間，預設為 110 秒。時間到將重新發起連結 (Reconnect Event)
            GlobalHost.Configuration.ConnectionTimeout = TimeSpan.FromSeconds(110);

            // 失去連線最多等待時間，預設為 30 秒，超過該時間將中斷連結 (Disconnected Event)
            GlobalHost.Configuration.DisconnectTimeout = TimeSpan.FromSeconds(30);

            // 若不是使用 Long Polling 連線，SignalR 將每隔 10 秒 (預設) 發起 keepalive 封包來確認連線狀態
            // 這個數值不可超過 DisconnectTimeout 的 1/3 
            GlobalHost.Configuration.KeepAlive = TimeSpan.FromSeconds(10);
            var startup = new Startup();
            startup.Configuration(new AppBuilder());

            //REDIS設置
            string redisConnectionString = System.Configuration.ConfigurationManager.AppSettings["RedisConnectionString"];
            RedisConnection = ConnectionMultiplexer.Connect(redisConnectionString);

        }

        protected void Session_Start(object sender, EventArgs e) {
            if (Session["enter"] == null) {
                Session["enter"] = true;
            }
            
        }

        //設定多國語言
        protected void Application_AcquireRequestState(Object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;
            var languageSession = "en";
            if (context != null && context.Session != null)
            {
                languageSession = context.Session["lang"] != null ? context.Session["lang"].ToString() : "en";
            }
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(languageSession);
            Thread.CurrentThread.CurrentCulture = new CultureInfo(languageSession);
        }
    }
}
