using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace ODSForms
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            HttpCookie cookie = HttpContext.Current.Request.Cookies["Language"];
            if (cookie != null && cookie.Value != null)
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(cookie.Value);
                System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(cookie.Value);
            }
            else
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en");
                System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("en");
            }
        }

        protected void Session_Start(object sender, EventArgs e) {

            if (System.Configuration.ConfigurationManager.AppSettings["ISLOCAL"]=="Y") {

                Uri url = new Uri("https://bdr.eionet.europa.eu/acl_users/cookie_auth/login?came_from=/&__ac_name=asensjos&__ac_password=disidencia");

                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3
                   | System.Net.SecurityProtocolType.Tls
                   | System.Net.SecurityProtocolType.Tls11
                   | System.Net.SecurityProtocolType.Tls12;

                System.Net.Http.HttpClient client = new System.Net.Http.HttpClient();
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/51.0.2704.103 Safari/537.36");

                var resp = client.GetAsync(url).Result;
                //resp.Headers

                HttpCookie myCookie = new HttpCookie("__ginger_snap","");
                myCookie.Domain = "bdr.eionet.europa.eu";
                Response.SetCookie(null);

            }

            if (Request.Cookies.Get("")==null && Request.Cookies.Get("")==null) {

            }



        }
    }


}
