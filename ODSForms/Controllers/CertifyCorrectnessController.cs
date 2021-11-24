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

namespace ODSForms.Controllers
{
    public class CertifyCorrectnessController : ControllerBase
    {
        public ActionResult Index()
        {
            if (Session["TRAVELER"] == null) {
                return RedirectToAction("Index", "CompanyReports");
            }
            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == Constants.cteSubmitted)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = Constants.cteScreenFinish;
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);

            var myModel = new Models.CerifyCorrectnessModel();
            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
            myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            long reportID = ((Traveler)Session["TRAVELER"]).ReportId;

            if (db.ODSReporting.First(x => x.idODSReporting == reportID).comments != null) {
                myModel.Comment = db.ODSReporting.First(x => x.idODSReporting == reportID).comments.ToString();
            }
            else
            {
                myModel.Comment = "";
            }
            myModel.Status = db.M_Status.First(x => x.ODSReporting.Any(c => c.idODSReporting == reportID)).id;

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
            int transaction_year = int.Parse(myModel.Year);
            myModel.Countries.AddRange(db.Countries.Where(c => (c.isEUCountry_From != null  && c.isEUCountry_From.Value <= transaction_year) && (c.isEUCountry_Until == null || c.isEUCountry_Until.Value >= transaction_year)).ToList());




            myModel.UseTypes = db.UseTypes.Where(ut => ut.saleEU == true).ToList();

            ViewData["itIsNil"] = false;
            if (db.ODSReporting.Any(r => r.idODSReporting == id && (bool)r.actor_NoReporting)) {
                ViewData["itIsNil"] = true;
            }

            ViewData["reportSubmitted"] = false;
            if (db.ODSReporting.First(x => x.idODSReporting == id).status == Constants.cteSubmitted) //cteSubmitted = 4
            {
                ViewData["reportSubmitted"] = true;
            }

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
        {
            try
            {
                Log.info(" Certify Correctness pressed");
                PageId = Constants.cteScreenFinish;
                //Get the previous usetype for this secction
                long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                ODSReporting report = db.ODSReporting.Find(reportId);
                report.comments = pForm["Comment"].ToString();
                report.status = Int32.Parse(pForm["Status"]);
                if (report.status == Constants.cteSubmitted) //cteSubmitted = 4
                {
                    report.submissionDate = DateTime.Today;
                }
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

                return new HttpStatusCodeResult((int)HttpStatusCode.OK);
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
                   
                    return Content(Url.Action("Index", "LockedScreen"));
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(15);
                    if (numTable > 0)
                        return Content(Url.Action("Index", "Table" + tables[numTable -1]));
                    else
                        //return Content(Url.Action("Index", "SubstanceList")); //Just in case that previos page is the substances page
                        return Content(Url.Action("Index", "ReportInfo")); //If the actor type is NIL, the previos page will be the ReportInfo page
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
    }
}
