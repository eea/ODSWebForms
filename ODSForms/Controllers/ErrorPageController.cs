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
            return View("Error500");
        }

        public ViewResult Error400()//ActionResult Error404()
        {
            Response.StatusCode = 404; //404 Not found
            return View("Error404");
        }
    }
}