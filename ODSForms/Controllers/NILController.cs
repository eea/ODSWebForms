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
    public class NILController : ControllerBase
    {

        public ActionResult Index()
        {
            if (Session["TRAVELER"] == null)
                return RedirectToAction("Index", "CompanyReports");

            PageId = Constants.cteNIL;

            var myModel = new Models.NILModel();
            myModel.Company = db.Companies.Find(((Objects.Traveler)Session["TRAVELER"]).CompanyId);
            myModel.Year = (DateTime.Today.Year - 1).ToString();



            //If report exits, load the data
            if (db.ODSReporting.Any(x=> x.company == myModel.Company.id && x.transactionYear == DateTime.Today.Year - 1 && x.actor_NoReporting == true))
            {
                long reportid = db.ODSReporting.First(x => x.company == myModel.Company.id && x.transactionYear == DateTime.Today.Year - 1 && x.actor_NoReporting == true).idODSReporting;
                ODSReporting report = db.ODSReporting.First(x=> x.idODSReporting == reportid);
                myModel.Contacts = db.ContactInfo.Where(ci => ci.idODSReporting== report.idODSReporting).ToList<ContactInfo>();
                myModel.Year = report.transactionYear.ToString();
                if(db.ODSReporting.First(x => x.idODSReporting == report.idODSReporting).comments != null) { 
                myModel.Comment = db.ODSReporting.First(x => x.idODSReporting == report.idODSReporting).comments.ToString();
                myModel.Roles = getRoles(report, false);
                }
                else
                {
                    myModel.Comment = "";
                }
                myModel.Roles = getRoles(report, false);

                //Load the tabs for the given report
                this.ResetActorScreens(report);
            }

            return View(myModel);
        }

        void ResetActorScreens(ODSReporting report)
        {
            var lstScreens = ScreenPerActorType.GetActiveScreens(report.actor_Producer, report.actor_Importer, report.actor_Exporter, report.actor_Destruction, report.actor_ProcessAgent, report.actorFeedstock);
            for (var i = 3; i < 15; i++)
            {
                ((Objects.Traveler)Session["TRAVELER"]).Screens[i] = (lstScreens.Contains(i) ? 1 : 0);
            }
        }

        void StoreForm(FormCollection pForm)
        {
            var id = new long();
            //At this point wew are gonna leave this page to wach the Report page
            //Ensure that all the info is stored porperly before leave it!!
            try
            {
                List<int> previousRoles = new List<int>();
                List<int> newRoles = new List<int>();
                ODSReporting report = null;
                int companyCode = Int32.Parse(pForm["Company.Code"]);
                int Year = Int32.Parse(pForm["Year"]);
                string comment= pForm["Comment"].ToString();
                //Search if exists in order to get the previous roles
                if (db.ODSReporting.Any(x => x.company == companyCode  && x.transactionYear == Year && x.actor_NoReporting == true))
                {
                    long reportid = db.ODSReporting.First(x => x.company == companyCode && x.transactionYear == Year && x.actor_NoReporting == true).idODSReporting;
                    report = db.ODSReporting.First(x=> x.idODSReporting == reportid);
                    db.ODSReporting.First(x => x.idODSReporting == reportid).comments = comment;
                    db.ODSReporting.First(x => x.idODSReporting == reportid).status = 4;
                    previousRoles = getRoles(report, true);
                    storeInDB();
                }
                else 
                {
                    //Now we have the previous situation, lets store the new data
                    report = createReport(report, pForm);
                }
                ((Objects.Traveler)Session["TRAVELER"]).ReportYear = report.transactionYear.ToString();
                createContacs(pForm, ((Objects.Traveler)Session["TRAVELER"]).ReportId);

                //Based on the selected roles, we should show/hide the proper screens
                //Basics:
                //  Each role has associated some screens.
                //  A screen can be used for one o more roles
                //For each rol selected we will add 1 to the count of the screen, in order to know which screens are used.
                //But becareful. beacuse if a previously chekced rol can be removed. So in this case we will substract 1 from the count of the screen
                //When a screen has zero hits, we sould remove any data stored in the database related with it. Also we will hide it from the navigation bar.

                //If the rol selected is Niler
                var uu = db.ReportSubstances.ToList();
                if (!(bool)report.actor_NoReporting)
                {
                    //Get the new roles. use the same order to insert the roles as in the previousRoles list
                    newRoles = getRoles(report, true);
                    //which previous roles have been deleted
                    List<int> notInTheNew = previousRoles.Where(p => !newRoles.Any(p2 => p2 == p)).ToList();
                    foreach (int rolId in notInTheNew)
                    {
                        //Remove all records of this rol for the tables (sections)
                        List<ReportSubstances> records = uu.Where(rs => rs.idODSReporting == ((Objects.Traveler)Session["TRAVELER"]).ReportId && Roles.getRolById(rolId).Tables.Contains(rs.idSection)).ToList();
                        if (records != null) db.ReportSubstances.RemoveRange(records);                     storeInDB();
                    }
                }
                else
                {
                    //Prepare to delete all records in the Reportsbstances and block/hidde all screens in the workflow. Set the all the screen hits  to zero                    
                    if (uu.Count(a => a.idODSReporting == ((Objects.Traveler)Session["TRAVELER"]).ReportId) > 0)
                    {
                        var tt = uu.Where(a => a.idODSReporting == ((Objects.Traveler)Session["TRAVELER"]).ReportId).ToList();
                        db.ReportSubstances.RemoveRange(tt);
                        storeInDB();
                    }
                    //Prepare to delete all records in the Reportsbstances and block/hidde all screens in the workflow. Set the all the screen hits  to zero
                    //List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == ((Objects.Traveler)Session["TRAVELER"]).ReportId).ToList();
                    //if (records != null) db.ReportSubstances.RemoveRange(records);
                }

                this.ResetActorScreens(report);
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
        public ActionResult nextStep(FormCollection pForm)
        {
            //At this point wew are gonna leave this page to wach the Report page
            //Ensure that all the info is stored porperly before leave it!!
            try
            {
                this.StoreForm(pForm);

                return Content(Url.Action("Index", "SubstanceList"));
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        private ODSReporting createReport(ODSReporting pReport, FormCollection pForm)
        {
            bool idNewRecord = false;
            //Take the report id form the session. If doesn't exist then create it
            if (pReport == null)
            {
                pReport = new ODSReporting();
                idNewRecord = true;
            }

            pReport.transactionYear = Int32.Parse(pForm["year"]);
            pReport.transactionYear_valid = true;

            pReport.actorFeedstock = pForm.AllKeys.Contains("chk_" + Constants.cteFeedstocker.ToString());
           
            pReport.actor_Destruction = false;
            pReport.actor_Exporter = false;
            
            pReport.actor_Importer = false;
            pReport.actor_NoReporting = pForm.AllKeys.Contains("chk_" + Constants.cteNILer.ToString());
            pReport.actor_ProcessAgent = false;
            pReport.actor_Producer = false;
            //The id (also the code) of the company is in the session
            pReport.company = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;

            //Take the data of the company and complete/update it. THE COMPANY SHOULD EXIST!!
            Companies company = db.Companies.Find(pReport.company);
            //ID,CODE and NAME are inmutable

            company.status = int.Parse((pForm["Company.status"] != null) ? pForm["Company.status"] : "4");
            company.address = pForm["Company.address"];
            company.postalCode = pForm["Company.postalCode"];
            pReport.comments = pForm["Comment"];
            
            company.region = pForm["Company.region"];
            company.country = int.Parse(pForm["Company.Country"]);

            company.EoriCode = pForm["Company.EoriCode"];
            company.VatCode = pForm["Company.VatCode"];

            pReport.useWithinReporting = "";
            pReport.xml_lang = "EN";
            pReport.status = 4; //At this point the report is no complete

            if (idNewRecord) { this.db.ODSReporting.Add(pReport); }

            storeInDB();
            if (!storeInDB())
            {
                throw new Exception("No record added to the Reports");
            }
            ((Objects.Traveler)Session["TRAVELER"]).ReportId = pReport.idODSReporting;
            //In both cases, update or new now we have the ID of the reporting. 

            return pReport;
        }

        private void createContacs(FormCollection pForm, long pReportID)
        {
            //Remove previous list
            List<ContactInfo> records = db.ContactInfo.Where(ci => ci.idODSReporting == pReportID).ToList();
            foreach (ContactInfo contact in records)
            {
                //Why?
                //Maybe the useType has been delete or maybe the quantity changed. In order to no search firts the deleted, then the changes
                //we propose to delete all of then and create them from the new list
                db.ContactInfo.Remove(contact);
            }
            if (pForm.AllKeys.Where(ak => ak.Contains("contact_")).Count() > 0)
            {
                
                //Add the contacts to this reporting
                foreach (var contact in pForm.AllKeys.Where(ak => ak.Contains("contact_")))
                {
                    ContactInfo myContact = new ContactInfo();
                    var contactData = pForm[contact].Split('|');
                    myContact.idODSReporting = pReportID;
                    myContact.idCompany = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
                    myContact.idContactInfo = long.Parse(contactData[0].ToString());
                    myContact.ContactPerson = contactData[1].ToString();
                    myContact.Telephone = contactData[2].ToString();
                    myContact.FaxNumber = contactData[3].ToString();
                    myContact.Email = contactData[4].ToString();

                    this.db.ContactInfo.Add(myContact);
                    Console.WriteLine("Contact added: " + pReportID.ToString() + "" + contactData[1].ToString());
                }
                //Just save it if there is at least one
                
                storeInDB();
                Log.info("Contacts stored.");
            }
            else
            {
                //Error
                Log.error("Storing the Contacts: No contacts");
            }
        }

        private List<int> getRoles(ODSReporting pReport, bool pExcudeNIL)
        {
            List<int> roles = new List<int>();
            if ((bool)pReport.actor_Producer) roles.Add(Constants.cteProducer);
            if ((bool)pReport.actor_Importer) roles.Add(Constants.cteImporter);
            if ((bool)pReport.actor_Exporter) roles.Add(Constants.cteExporter);
            if ((bool)pReport.actor_Destruction) roles.Add(Constants.cteDestroyer);
            if ((bool)pReport.actorFeedstock) roles.Add(Constants.cteFeedstocker);
            if ((bool)pReport.actor_ProcessAgent) roles.Add(Constants.cteProcessUserAgent);
            if ((bool)pReport.actor_NoReporting && !pExcudeNIL) roles.Add(Constants.cteNILer);
            return roles;
        }

    }
}
