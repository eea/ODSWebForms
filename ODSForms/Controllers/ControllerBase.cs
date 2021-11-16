using ODSEntities;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ODSForms.Objects;
using System.Text;
using System.Threading;
using System.Globalization;

namespace ODSForms.Controllers
{
    public class ControllerBase : Controller
    {
        protected ODSDB db = new ODSDB();
        private int pageId = -1;
        /// <summary>
        /// Prevents to do something in each action call if the session is lost
        /// Except in the Home controller, because the first time there is no session
        /// </summary>
        /// <param name="context">Context of the request</param>
        protected override void OnActionExecuting(ActionExecutingContext context)
        {
            if (Session["TRAVELER"] == null && context.ActionDescriptor.ControllerDescriptor.ControllerName!="Home")
            {
                if (context.ActionDescriptor.ActionName != "KeepIt") Log.error("Session is lost in " + context.ActionDescriptor.ControllerDescriptor.ControllerName + "/" + context.ActionDescriptor.ActionName);
                context.Result = Redirect(System.Configuration.ConfigurationManager.AppSettings["LOGIN"]);
            }
            base.OnActionExecuting(context);
        }
        /// <summary>
        /// Checks and redirects if neccesary to a proper page when the session is lost.
        /// </summary>
        protected ActionResult checkSession() {
            if (Session["TRAVELER"] == null)
            {
                if (System.Configuration.ConfigurationManager.AppSettings["LOGIN"] == "")
                {
                    Log.error("checkSession: Session is lost and not configured");
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    Log.error("checkSession: Session is lost ");
                    return Redirect(System.Configuration.ConfigurationManager.AppSettings["LOGIN"]);
                }
            }
            else {  
                return null;
            }
        }

       
        public ActionResult ChangeLanguage(string language)
        {
            if (!string.IsNullOrEmpty(language))
            {
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(language);
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(language);
                ((Traveler)Session["TRAVELER"]).Language = language;
            }
            HttpCookie cookie = new HttpCookie("Language");
            cookie.Value = language;
            Response.Cookies.Add(cookie);
            return RedirectToAction("Index");
        }
          
        /// <summary>
        /// Sets and returns the page id
        /// </summary>
        protected int PageId
        {
            get
            {
                return pageId;
            }

            set
            {
                pageId = value;
            }
        }
        /// <summary>
        /// Common fucntion to store all the data inserted, deleted or updated in the data base. 
        /// ussing the entty Framework
        /// </summary>
        /// <returns></returns>
        protected bool storeInDB()
        {
            try
            {
                this.db.SaveChanges();
                return true;
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    Log.error(String.Format("Validation errors Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State));
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Log.error(String.Format("Inner Error - Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage));
                    }
                }
                return false;
            }
            catch (System.Data.EntityException ex)
            {
                Log.critical(String.Format("Entity Error in the Entity framework: \"{0}\". ", ex.Message));
                return false;
            }
            catch (Exception ex)
            {
                Log.error(String.Format("Error: \"{0}\" in \"{1}\".", ex.Message, ex.Source));
                Exception ie = ex.InnerException;
                while (ie != null)
                {
                    Log.error(String.Format("Inner Error Error: \"{0}\" in \"{1}\".", ie.Message, ie.Source));
                    ie = ie.InnerException;
                }
                return false;
            }
        }
   /// <summary>
   /// Gets the roles for the current report
   /// </summary>
   /// <param name="idsreporting">Id of the report</param>
   /// <returns></returns>
        protected string GetRoleNames(long idsreporting)
        {
            var str = new StringBuilder();
            var rep = db.ODSReporting.Where(rp => rp.idODSReporting == idsreporting).FirstOrDefault();
            if (rep.actor_Producer.GetValueOrDefault())
            {
                str.Append("Producer");
            }

            if (rep.actor_Importer.GetValueOrDefault())
            {
                if (str.Length > 0) str.Append("/");
                str.Append("Importer");
            }

            if (rep.actor_Exporter.GetValueOrDefault())
            {
                if (str.Length > 0) str.Append("/");
                str.Append("Exporter");
            }

            if (rep.actor_Destruction.GetValueOrDefault())
            {
                if (str.Length > 0) str.Append("/");
                str.Append("Destructor");
            }

            if (rep.actor_ProcessAgent.GetValueOrDefault())
            {
                if (str.Length > 0) str.Append("/");
                str.Append("Process Agent");
            }


            if (rep.actorFeedstock.GetValueOrDefault())
            {
                if (str.Length >0) str.Append("/");
                str.Append("Feedstock");
            }

            return str.ToString();
        }

        /// <summary>
        /// Eliminates the database conection
        /// </summary>
        /// <param name="disposing"></param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        protected string getGingerSnap() {
            return (Session["GINGERSNAP"] != null) ? Session["GINGERSNAP"].ToString() : "";
        }
        protected string getBakerSesion()
        {
            return (Session["BEAKERSESSION"] != null) ? Session["BEAKERSESSION"].ToString() : "";
        }


        public string getEnvelope() {
            if (((Traveler)Session["TRAVELER"]).Envelope == "")
            {
                Log.error("getEnvelope: No envelope in the session ");
                return System.Configuration.ConfigurationManager.AppSettings["LOGIN"];
            }
            else {
                return ((Traveler)Session["TRAVELER"]).Envelope;
            }

        }

        protected string sendToBDR()
        {
            try
            {

                Log.debug("Starting sendToBDR");
                long reportId = ((Traveler)Session["TRAVELER"]).ReportId;
                JsonResult response = new JsonResult();
                //OutputXML getReport = new OutputXML();
                XMLObjects getReport = new XMLObjects();
                Log.debug("Generate the xml");
                ODSReporting report = db.ODSReporting.Find(reportId);
                List<StocksData> stockData = db.StocksData.Where(sd => sd.code == report.Companies.companyId && sd.stockYear == (report.transactionYear - 1).ToString()).ToList();

                Models.ODSReporting xmlReport = getReport.generateXML(db.ODSReporting.Find(reportId), stockData);
                Log.debug("XML generated, creating the file in memory");

                System.IO.MemoryStream msReport = new System.IO.MemoryStream();
                System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(typeof(Models.ODSReporting));
                serializer.Serialize(msReport, xmlReport);

                Log.debug("Report generated");
                string url = ((Traveler)Session["TRAVELER"]).Envelope + System.Configuration.ConfigurationManager.AppSettings["SAVEXML"];  //"https://bdr-test.eionet.europa.eu/ods/be/ods13/envxmiwfg/saveXML";
                Log.debug("call to: " + url);
                Log.debug("Fuilename: " + ((Traveler)Session["TRAVELER"]).FileName);
                //Newtonsoft.Json.Linq.JObject resp = HTTPCaller.callToSaveXML(url, getGingerSnap(), getBakerSesion(), msReport, ((Traveler)Session["TRAVELER"]).FileName);
                Newtonsoft.Json.Linq.JObject resp = HTTPCaller.callToSaveXML(url, getGingerSnap(), getBakerSesion(), msReport);
                Log.debug("Response: " + ((resp != null) ? resp.ToString() : ""));
                response = Json("OK", JsonRequestBehavior.AllowGet);
                return "OK";
            }
            catch (Exception ex)
            {
                Log.error(ex.Message);
                throw ex;
            }
        }

        // GET: KeepIt
        public ActionResult KeepIt()
        {
            if (Session["TRAVELER"] != null)
            {
                return Content("Ok");
            }
            else
            {
                return Content("Fail");
            }

        }


        protected override void OnException(ExceptionContext filterContext)
        {
            ODSException myException;
            try
            {
                if (filterContext.ExceptionHandled) return;
                filterContext.ExceptionHandled = true;

                if (filterContext.Exception.GetType().Equals(typeof(ODSException)))
                {
                    myException = (ODSException)filterContext.Exception;
                    //filterContext.Exception.TargetSite.ReflectedType.Name
                    if (filterContext.RouteData.Values.Keys.Contains("controller") && myException.Controller == "")
                    {
                        myException.Controller = filterContext.RouteData.Values["controller"].ToString();

                    }
                    //filterContext.Exception.TargetSite.Name
                    if (filterContext.RouteData.Values.Keys.Contains("action") && myException.Action == "")
                    {
                        myException.Action = filterContext.RouteData.Values["action"].ToString();

                    }

                }
                else
                {
                    myException = new ODSException(filterContext.Exception);
                    if (filterContext.RouteData.Values.Keys.Contains("controller"))
                    {
                        myException.Controller = filterContext.RouteData.Values["controller"].ToString();

                    }
                    if (filterContext.RouteData.Values.Keys.Contains("action"))
                    {
                        myException.Action = filterContext.RouteData.Values["action"].ToString();

                    }
                    myException.PublicMessage = Resources.Resource.UnexpectedError;
                    myException.Type = "500";

                    myException.ReturnAction = "Index";
                    if (myException.Controller != "Home" && myException.Controller != "CompanyReports")
                    {
                        myException.ReturnController = "CompanyReports";
                        myException.ReturnAction = "Index";
                        myException.ReturnURL = Url.Action(myException.ReturnAction, myException.ReturnController);
                    }
                    else if (((Traveler)Session["TRAVELER"]) != null)
                    {
                        myException.ReturnURL = ((Traveler)Session["TRAVELER"]).Envelope;
                    }
                    else
                    {
                        myException.ReturnURL = System.Configuration.ConfigurationManager.AppSettings["LOGIN"];
                    }


                }

                Log.error("Class:" + myException.Controller + " Method:" + myException.Action + " Error:" + myException.Message);
                Exception innner = myException.InnerException;
                while (innner != null)
                {
                    Log.error("Nested exception:" + innner.Message);
                    innner = innner.InnerException;
                }
                Log.error("Stacktrace:" + myException.StackTrace);

            }
            catch (Exception ex)
            {
                myException = new ODSException(ex.Message);
                myException.Controller = filterContext.RouteData.Values["controller"].ToString();
                myException.Action = filterContext.RouteData.Values["action"].ToString();

                myException.PublicMessage = "An unexpected has occurred.";
                myException.Type = "500";

                myException.ReturnAction = "Index";
                myException.ReturnController = "CompanyReports";
            }
            finally
            {

            }
            //This app has 2 way to navigate. Traditional or using AJAX
            //Let the exception in the Session in order to use it because we don't know which way will take the response
            Session["EXCEPTION"] = myException;
            //Ask for the method of the navigation. AJAX should put the X-Requested-With header in the request
            if (Request.Headers["X-Requested-With"] != null)
            {
                //AJAX call, return the url to navigate to the error page from the navigator
                filterContext.Result = Content(Url.Action("Error500", "ErrorPage"));
            }
            else
            {
                //Traditional call, redirect the result to error page
                filterContext.Result = RedirectToAction("Error500", "ErrorPage");
            }
        }

    }
}