using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ODSEntities;
using System.Configuration;

namespace ODSForms.Controllers
{
    public class CompanyReportsController : ControllerBase
    {
        public ActionResult Index()
        {
            PageId = Objects.Constants.cteReportList;
            //For the screen
            Models.CompanyReports myModel = new Models.CompanyReports();

            //At this point we should search the company in our data. If it doesn't exists, the create it with the data sent by the security of EEA
            //myModel.Company = db.Companies.Find([THECOMPANYCODE]);
            if (myModel.Company == null) {
              // myModel.Company = createCompany([THECOMPANYCODE],[THECOMPANYNAME],[THECOMPANYCOUNTRY]);
            }
            //TODO remove this
            //myModel.Company = db.Companies.First();
            myModel.Company = db.Companies.Find(Int32.Parse(ConfigurationManager.AppSettings["COMPANY"]));
            myModel.Reports = db.ODSReporting.Where(r=> r.company == myModel.Company.id).ToList();

            //Get company from the session
            Objects.Traveler _traveldata = new Objects.Traveler();
            _traveldata.CompanyCode = myModel.Company.code;
            _traveldata.CompanyName = myModel.Company.name;
            _traveldata.CompanyId = myModel.Company.id;
            if(Session["TRAVELER"]!=null) Session.Remove("TRAVELER");
            Session.Add("TRAVELER", _traveldata);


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
            return RedirectToAction("Index", "ReportInfo");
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

            //return RedirectToAction("Index");

            Models.CompanyReports myModel = new Models.CompanyReports();
            myModel.Company = db.Companies.Find(Int32.Parse(ConfigurationManager.AppSettings["COMPANY"]));
            myModel.Reports = db.ODSReporting.Where(r => r.company == myModel.Company.id).ToList();


            return PartialView("PartialAjaxReportsView",myModel);
        }


    }
}
