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

        protected void Session_Start(object sender, EventArgs e)
        {
            Session["TRAVELLER"] = "";
            if (Session["DOOMREQUEST"] != null)
                Session["DOOMREQUEST"] += "/Session_Start: " + Request.Url.ToString();
            else
                Session.Add("DOOMREQUEST", "Session_Start: " + Request.Url.ToString());

            if (System.Configuration.ConfigurationManager.AppSettings["ISLOCAL"] == "Y")
            {

                Uri url = new Uri(System.Configuration.ConfigurationManager.AppSettings["LOGINURL"]);
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Ssl3
                   | System.Net.SecurityProtocolType.Tls
                   | System.Net.SecurityProtocolType.Tls11
                   | System.Net.SecurityProtocolType.Tls12;
                System.Net.CookieContainer cookies = new System.Net.CookieContainer();
                System.Net.Http.HttpClientHandler handler = new System.Net.Http.HttpClientHandler();
                handler.CookieContainer = cookies;

                System.Net.Http.HttpClient client = new System.Net.Http.HttpClient(handler);
                System.Net.Http.HttpResponseMessage response = client.GetAsync(url).Result;
                IEnumerable<System.Net.Cookie> responseCookies = cookies.GetCookies(url).Cast<System.Net.Cookie>();
                var allcookies = responseCookies.Where(c => c.Name == "__ginger_snap");
                if (allcookies.Count() == 0)
                {
                    Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["LOGIN"]);
                }
                Session.Add("GINGERSNAP", allcookies.First().Value);
                Session.Add("BEAKERSESSION", "");
            }
            else if (Request.Cookies.Get("__ginger_snap") == null && Request.Cookies.Get("beaker.session") == null)
            {
                Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["LOGIN"]);
                //Response.Redirect("~/Checker");

            }
            else
            {
                if (Request.Cookies.Get("__ginger_snap") != null)
                {
                    Session.Add("GINGERSNAP", Request.Cookies.Get("__ginger_snap").Value + Request.Url.ToString());
                }
                if (Request.Cookies.Get("beaker.session") != null)
                {
                    Session.Add("BEAKERSESSION", Request.Cookies.Get("beaker.session").Value + Request.Url.ToString());
                    
                }
            }
        }

        protected void Session_End(Object sender, EventArgs E)
        {
            // Clean up session resources
            //HttpContext.Current.Session.Clear();
            //HttpContext.Current.Session.Abandon();
            //HttpContext.Current.Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
            Session.Clear();
        }
    }


}
