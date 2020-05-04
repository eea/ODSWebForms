using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ODSEntities;
using ODSForms.Objects;
using System.Xml;

namespace ODSForms.Controllers
{
    public class LockedScreenController : ControllerBase
    {
        public ActionResult Index()
        {
            

            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.Any(x => x.idODSReporting == id) && db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status != 4)
            {
                return RedirectToAction("Index", "ReportInfo");
            }

            PageId = Constants.ctelockedScreen;
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);

            var myModel = new Models.LockedScreenModel();
            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
            myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            myModel.Status = db.M_Status.First(x => x.ODSReporting.Any(c => c.idODSReporting == myModel.ReportId)).id;
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            myModel.Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances;
            myModel.Envelope = ((Objects.Traveler)Session["TRAVELER"]).Envelope + System.Configuration.ConfigurationManager.AppSettings["SAVEXML"];

            // Countries are in the model 
            myModel.Countries = new List<Countries>();
            myModel.Countries.Add(new Countries()
            {
                code = "",
                CompaniesLazy = null,
                id = 0,
                isEUCountry = false,
                name = "",
                ReportSubstances = null
            });
            myModel.Countries.AddRange(db.Countries.Where(c => c.isEUCountry).ToList());

            myModel.UseTypes = db.UseTypes.Where(ut => ut.saleEU == true).ToList();


            return View(myModel);
        }


        public void StoreForm(FormCollection pForm)
        {
            try
            {
                PageId = Constants.ctelockedScreen;
                //Get the previous usetype for this secction
                long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                db.ODSReporting.First(x => x.idODSReporting == reportId).status = Int32.Parse(pForm["Status"]);
                db.ODSReporting.First(x => x.idODSReporting == reportId).submissionDate = null;
                storeInDB();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        public ActionResult Save(FormCollection pForm)
        {
            try
            {
                this.StoreForm(pForm);
                return RedirectToAction("Index", "ReportInfo");
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public ActionResult navigate(FormCollection pForm)
        {
            try
            {
                this.StoreForm(pForm);

                if (pForm["submit"].Contains("Next"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(10);
                    return Content(Url.Action("Index", "Table" + tables[numTable + 1]));
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(10);
                    if (numTable > 0)
                        return Content(Url.Action("Index", "Table" + tables[numTable - 1]));
                    else
                        return Content(Url.Action("Index", "SubstanceList")); //Just in case that previos page is the substances page
                }
                else if (pForm["submit"].Contains("Run QA"))
                {
                    return Content(Url.Action("Index", "RunQA"));
                }
                else
                    return Content(Url.Action("Index"));

            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        public JsonResult sendToBDR()
        {
            long reportId = ((Traveler)Session["TRAVELER"]).ReportId;
            JsonResult response = new JsonResult();
            OutputXML getReport = new OutputXML();
            System.IO.MemoryStream myReport = getReport.generateXML(reportId);
            string url = ((Traveler)Session["TRAVELER"]).Envelope + System.Configuration.ConfigurationManager.AppSettings["SAVEXML"];  //"https://bdr-test.eionet.europa.eu/ods/be/ods13/envxmiwfg/saveXML";
            Newtonsoft.Json.Linq.JObject resp = HTTPCaller.callToSaveXML(url, (Session["GINGERSNAP"] != null) ? Session["GINGERSNAP"].ToString() : "", (Session["BEAKERSESSION"] != null) ? Session["BAKERSESSION"].ToString() : "", myReport);
            response = Json("OK", JsonRequestBehavior.AllowGet);
            return response;
        }

    }
}
