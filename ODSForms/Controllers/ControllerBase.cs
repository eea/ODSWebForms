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

        /*
        public ActionResult ChangeLanguage(string language)
        {
            if (!string.IsNullOrEmpty(language))
            {
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(language);
                Thread.CurrentThread.CurrentUICulture = new CultureInfo(language);
            }
            HttpCookie cookie = new HttpCookie("Language");
            cookie.Value = language;
            Response.Cookies.Add(cookie);
            return RedirectToAction("Index");
        }
        */    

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




        protected bool storeInDB()
        {
            try
            {
                this.db.SaveChanges();
                Log.info("Saved!");
                return true;
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    Log.error(String.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State));
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Log.error(String.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage));
                    }
                }
                return false;
            }
            catch (System.Data.EntityException ex)
            {
                Log.critical(String.Format("Error in the Entity framework: \"{0}\". ", ex.Message));
                return false;
            }
            catch (Exception ex)
            {
                Log.error(String.Format("Error: \"{0}\" in \"{1}\".", ex.Message, ex.Source));
                Exception ie = ex.InnerException;
                while (ie != null)
                {
                    Log.error(String.Format("Error: \"{0}\" in \"{1}\".", ie.Message, ie.Source));
                    ie = ie.InnerException;
                }
                return false;
            }
        }

        
        protected string GetRoleNames(long idsreporting)
        {
            var str = new StringBuilder();
            var rep = db.ODSReporting.Where(rp => rp.idODSReporting == idsreporting).FirstOrDefault();
            if (rep.actor_Producer.GetValueOrDefault()) str.Append("Producer");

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