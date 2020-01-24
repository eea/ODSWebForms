using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ODSEntities;
using System.Configuration;
using ODSForms.Objects;

namespace ODSForms.Controllers
{
    public class CompanyReportsController : ControllerBase
    {
        public ActionResult Index()
        {
            PageId = Objects.Constants.cteReportList;

            //Check for parameters language, envelope, obligation, schema, companyId
            //For the screen
            Models.CompanyReports myModel = new Models.CompanyReports();
            string companyCode = "";
            string language = "";
            string obligation = "";
            string envelope = "";
            string schema = "";

            if (Session["TRAVELER"] == null && !Request.Params.AllKeys.Contains("companyId"))
            {
                //FATAL
                //NO COMPANY TO SEARCH - Kill them all and run
                companyCode = db.Companies.Find(Int32.Parse(ConfigurationManager.AppSettings["COMPANY"])).code;


            }
            else {
                companyCode = ((Request.Params.AllKeys.Contains("companyId")) ? Request.Params["companyId"] : ((Traveler)Session["TRAVELER"]).CompanyCode);
                language = ((Request.Params.AllKeys.Contains("language")) ? Request.Params["language"] : ((Traveler)Session["TRAVELER"]).CompanyCode);
                obligation = ((Request.Params.AllKeys.Contains("obligation")) ? Request.Params["obligation"] : ((Traveler)Session["TRAVELER"]).CompanyCode);
                envelope = ((Request.Params.AllKeys.Contains("envelope")) ? Request.Params["envelope"] : ((Traveler)Session["TRAVELER"]).CompanyCode);
                schema = ((Request.Params.AllKeys.Contains("schema")) ? Request.Params["schema"] : ((Traveler)Session["TRAVELER"]).CompanyCode);
            }

            

            if (Session["TRAVELER"] != null) Session.Remove("TRAVELER");


            //TODO remove this
            //myModel.Company = db.Companies.Find(Int32.Parse(ConfigurationManager.AppSettings["COMPANY"]));
            try
            {
                myModel.Company = db.Companies.Single(c => c.code == companyCode);
            }
            catch (Exception ex) {
                //Do nothing
            }
            
            //At this point we should search the company in our data. If it doesn't exists, the create it with the data sent by the security of EEA
            //myModel.Company = db.Companies.Find([THECOMPANYCODE]);
            if (myModel.Company == null)
            {
                //MOC
                Companies newCompany = new Companies();
                newCompany.code = companyCode;
                newCompany.id = db.Companies.Max(x => x.id) + 1;
                //getData from the company
                newCompany.city = "Narnia";
                newCompany.address = "Narnia central park";
                newCompany.country = 1;
                newCompany.EoriCode = "EH16059429R";
                newCompany.VatCode = "EH16059429R";
                newCompany.name = "TEST_" + companyCode;
                newCompany.postalCode = "48991";
                newCompany.region = "Wardrobe";
                newCompany.status = Objects.Constants.cteIncomplete;
                db.Companies.Add(newCompany);

                //MOC set the contacts
                new AuxData().MOC_setContactsToCompany(companyCode);




                storeInDB();
                myModel.Company = newCompany;
            }


            myModel.Reports = db.ODSReporting.Where(r=> r.company == myModel.Company.id).ToList();

            //Get company from the session
            Objects.Traveler _traveldata = new Objects.Traveler();
            _traveldata.CompanyCode = myModel.Company.code;
            _traveldata.CompanyName = myModel.Company.name;
            _traveldata.CompanyId = myModel.Company.id;

            if (Session["TRAVELER"]!=null) Session.Remove("TRAVELER");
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

            //return RedirectToAction("Index");

            Models.CompanyReports myModel = new Models.CompanyReports();
            myModel.Company = db.Companies.Find(Int32.Parse(ConfigurationManager.AppSettings["COMPANY"]));
            myModel.Reports = db.ODSReporting.Where(r => r.company == myModel.Company.id).ToList();


            return PartialView("PartialAjaxReportsView",myModel);
        }


    }
}
