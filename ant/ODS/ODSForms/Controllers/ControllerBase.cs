using ODSEntities;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ODSForms.Objects;

namespace ODSForms.Controllers
{
    public class ControllerBase : Controller
    {
        protected ODSDB db = new ODSDB();
        private int pageId = -1;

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