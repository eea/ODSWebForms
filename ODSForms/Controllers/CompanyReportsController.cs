using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ODSEntities;
using System.Configuration;
using ODSForms.Objects;
using System.Collections.Generic;

namespace ODSForms.Controllers
{
    public class CompanyReportsController : ControllerBase
    {
        public ActionResult Index() 
        {
            PageId = db.ReportSections.Where(rs => rs.num == Constants.cteReportList).First().id;//PageId = Objects.Constants.cteReportList;

            //Check for parameters language, envelope, obligation, schema, companyId
            //For the screen
            Models.CompanyReports myModel = new Models.CompanyReports();
            
            // if (Session["TRAVELER"] != null) Session.Remove("TRAVELER");
            int companyid = ((Traveler)Session["TRAVELER"]).CompanyId;

            ((Traveler)Session["TRAVELER"]).resetReport();
            //TODO remove this
            //myModel.Company = db.Companies.Find(Int32.Parse(ConfigurationManager.AppSettings["COMPANY"]));
            try
            {
                myModel.Company = db.Companies.Find(companyid);
            }
            catch (Exception ex) {
                //ERROR!
            }

            myModel.Reports = db.ODSReporting.Where(r=> r.company == myModel.Company.id).ToList();

            return View(myModel);
        }

        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            ((Objects.Traveler)Session["TRAVELER"]).ReportId = (long)id;
            ((Objects.Traveler)Session["TRAVELER"]).PreviuosScreen = PageId;
           // ((Objects.Traveler)Session["TRAVELER"]).Screens.Add(3,2);
           if(db.ODSReporting.FirstOrDefault(x=> x.idODSReporting == id).status == 4)
            {
                return RedirectToAction("Index", "LockedScreen");
            }
            else { 
            return RedirectToAction("Index", "ReportInfo");
            }
        }


        private int createCompany(String pCode, String pName, int pCountry) {
            Companies company = new Companies();

            
            company.name = pName;
            company.status = 3;
            company.country = pCountry;

            this.db.Companies.Add(company);
            if (!storeInDB()) {

            }
            return company.id;
        }

        

        public PartialViewResult Delete (long id)
        {
            if (db.ODSReporting.Any( a=> a.idODSReporting== id ))
            {
                var rep = db.ODSReporting.FirstOrDefault(a => a.idODSReporting == id);
                db.ODSReporting.Remove(rep );
                storeInDB();
            }
            int idCompany = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            //return RedirectToAction("Index");
            Models.CompanyReports myModel = new Models.CompanyReports();
            myModel.Company = db.Companies.Find(Int32.Parse(ConfigurationManager.AppSettings["COMPANY"]));
            myModel.Reports = db.ODSReporting.Where(r => r.company == idCompany).ToList();


            return PartialView("PartialAjaxReportsView",myModel);
        }


    }
}
