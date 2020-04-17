using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ODSEntities;
using System.Reflection;

namespace ODSForms.Controllers
{
    public class CheckerController : Controller
    {
        private ODSDB db = new ODSDB();

        // GET: Checker
        public ActionResult Index()
        {
            Models.Checker myModel = new Models.Checker();
            if (Session["DOOMREQUEST"] != null) {
                myModel.DoomRequest = Session["DOOMREQUEST"].ToString();
            }

            //foreach (string key in Request.ServerVariables.AllKeys) {
            //    myModel.Properties.Add(key + ": " +  Request.ServerVariables[key]);
            //}
            foreach (PropertyInfo prop in Request.GetType().GetProperties(BindingFlags.Public|BindingFlags.Instance))
            {
                if (prop.PropertyType.Name != "NameValueCollection" && prop.PropertyType.Name != "HttpCookieCollection")
                {
                    try
                    {
                        myModel.Properties.Add(prop.Name + "(" + prop.PropertyType.Name + "): " + ((prop.GetValue(Request) != null) ? prop.GetValue(Request).ToString() : " is null"));
                    }
                    catch (Exception ex)
                    {

                    }
                }
                else if (prop.PropertyType.Name == "HttpCookieCollection") {
                    HttpCookieCollection list = (HttpCookieCollection)prop.GetValue(Request);
                   
                    foreach (string key in list.AllKeys)
                    {
                        myModel.Cookies.Add(key + ": " + list[key]);
                    }
                }
                else {
                    System.Collections.Specialized.NameValueCollection list = (System.Collections.Specialized.NameValueCollection)prop.GetValue(Request);
                    list.Cast<string>().ToDictionary(p => p, p => list[p]);
                    List<string> myList = new List<string>();
                    foreach (string key in list.AllKeys) {
                        myList.Add(key + ": " + list[key]);
                    }

                    switch (prop.Name) {

                        case "Parameters":
                            myModel.Parameters = myList;
                            break;
                        case "Headers":
                            myModel.Headers = myList;
                            break;
                        case "QueryString":
                            myModel.Properties.Add("QueryString: " + prop.GetValue(Request).ToString());
                            break;
                        case "Form":
                            myModel.Form = myList;
                            break;
                        case "ServerVariables":
                            myModel.ServerVariables = myList;
                            break;

                    }






                }
                
                
            }
            
            return View( myModel);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
