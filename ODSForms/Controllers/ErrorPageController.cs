using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ODSForms.Controllers
{
    public class ErrorPageController : Controller
    {
        // GET: ErrorPage
        /*public ActionResult Index()
        {
            return View(); //return View("Error");
        }*/

        public ActionResult Index()
        {
            Response.StatusCode = 500;
            return View("Error");
        }

        public ViewResult Error500()//ActionResult Error500()
        {
            Response.StatusCode = 500; //500 Internal Server Error
            ODSForms.Objects.ODSException myException = (ODSForms.Objects.ODSException)Session["EXCEPTION"];
            Session.Remove("EXCEPTION"); //remove the element from the session. Just for good practices

            return View("Error500", myException);
        }

        public ViewResult Error404()//ActionResult Error404()
        {
            Response.StatusCode = 404; //404 Not found
            return View("Error404");
        }
    }
}