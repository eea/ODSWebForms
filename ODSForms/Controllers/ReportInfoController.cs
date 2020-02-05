using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json.Linq;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Controllers
{
    public class ReportInfoController : ControllerBase
    {

        public ActionResult Index()
        {
            if (Session["TRAVELER"] == null)
                return RedirectToAction("Index", "CompanyReports");

            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.Any(x => x.idODSReporting == id) && db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == 4)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = Constants.cteReportInfo;

            var myModel = new Models.ReportInfo();
            myModel.Company = db.Companies.Find(((Objects.Traveler)Session["TRAVELER"]).CompanyId);
            if(((Objects.Traveler)Session["TRAVELER"]).ReportYear != "") { 
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            }
            else
            {
                myModel.Year = (DateTime.Today.Year - 1).ToString();
            }


            myModel.allContacts = getFullContactList();
            long screenID = ((Objects.Traveler)Session["TRAVELER"]).ReportId;

            //If report exits, load the data
            if (screenID != -1 && db.ODSReporting.Any(x => x.idODSReporting == screenID))
            {
                ODSReporting report = db.ODSReporting.Find(((Objects.Traveler)Session["TRAVELER"]).ReportId);
                myModel.Status = db.M_Status.First(x => x.ODSReporting.Any(c => c.idODSReporting == report.idODSReporting)).id;
                myModel.Contacts = db.ContactInfo.Where(ci => ci.idODSReporting== report.idODSReporting).ToList<ContactInfo>();
                myModel.Year = report.transactionYear.ToString();
                myModel.Roles = getRoles(report, false);

                //Load the tabs for the given report
                this.ResetActorScreens(report);
            }

            return View(myModel);
        }

        private List<ContactInfo> getFullContactList()
        {

            JObject jObject = null;
            string url =  ((Objects.Traveler)Session["TRAVELER"]).Envelope + System.Configuration.ConfigurationManager.AppSettings["COMPANYDATA"];
            string user = ((Objects.Traveler)Session["TRAVELER"]).User;
            string pass = ((Objects.Traveler)Session["TRAVELER"]).Pass;
            
            //TODO REMOVE MOC
            url = "https://bdr-test.eionet.europa.eu/ods/it/ods1/company_details_short";
            user = System.Configuration.ConfigurationManager.AppSettings["DESA_USER"];
            pass = System.Configuration.ConfigurationManager.AppSettings["DESA_PASS"];

            //jObject = Objects.HTTPCaller.callTo(url, user, pass);
            List<ODSEntities.ContactInfo> contactList = new List<ODSEntities.ContactInfo>();
            ODSEntities.ContactInfo contact = null;
            string json = @"{
                        'eori_code': 'NREORI1023',
    'city': 'Casale sul Sile (TV)',
    'country': 'Italy',
    'company_id': 1023,
    'contact_persons': [
        {
            'first_name': 'David',
            'last_name': 'Behringer',
            'email': 'david.behringer@oekorecherche.de'
        },
        {
            'first_name': 'Felix',
            'last_name': 'Heydel',
            'email': 'felix.heydel@oekorecherche.de'
        },
        {
            'first_name': 'fname924',
            'last_name': 'lname924',
            'email': '924email@climaOds2010.yyy'
        }
    ],
    'postal_code': 'cp482',
    'company_name': 'NMORGANIZATION--1023',
    'address': 'str--482, 1'
}";
            jObject = JObject.Parse(json);
            string name = "";
            int id = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            int i = 0;
            foreach (var contac in jObject["contact_persons"])
            {
                contact = new ODSEntities.ContactInfo();
                name = ((string)contac["first_name"]) + " " + ((string)contac["last_name"]);

                List<ODSEntities.ContactInfo> blas = db.ContactInfo.Where(ci => ci.ContactPerson == name && ci.idCompany == id).ToList();

                if (blas.Count() > 0)
                {
                    //Exists in the Contact
                    contact.idContactInfo = blas.First().idContactInfo;
                    contact.ContactPerson = blas.First().ContactPerson;
                    contact.Email = ((contac["email"] != null && ((string)contac["email"]) != "") ? (string)contac["email"] : blas.First().Email);
                    contact.Telephone = ((contac["telephone"] != null && ((string)contac["telephone"]) != "") ? (string)contac["telephone"] : blas.First().Telephone);
                    contact.FaxNumber = ((contac["faxnumber"] != null && ((string)contac["faxnumber"]) != "") ? (string)contac["faxnumber"] : blas.First().FaxNumber);

                }
                else {
                    contact.idContactInfo = (long)new Random(i).Next();
                    contact.ContactPerson = ((string)contac["first_name"]) + " " + ((string)contac["first_name"]);
                    contact.Email = ((string)contac["email"]);
                    contact.Telephone = ((contac["faxnumber"] != null && ((string)contac["faxnumber"]) != "") ? (string)contac["faxnumber"] : "");
                    contact.FaxNumber = ((contac["faxnumber"] != null && ((string)contac["faxnumber"]) != "") ? (string)contac["faxnumber"] :"");
                }
                contactList.Add(contact);
                i++;
            }

            return contactList;
        }



        void ResetActorScreens(ODSReporting report)
        {
            var lstScreens = ScreenPerActorType.GetActiveScreens(report.actor_Producer, report.actor_Importer, report.actor_Exporter, report.actor_Destruction, report.actor_ProcessAgent, report.actorFeedstock);
            for (var i = 3; i < 16; i++)
            {
                ((Objects.Traveler)Session["TRAVELER"]).Screens[i] = (lstScreens.Contains(i) ? 1 : 0);
            }
        }

        void StoreForm(FormCollection pForm)
        {
            //At this point wew are gonna leave this page to wach the Report page
            //Ensure that all the info is stored porperly before leave it!!
            try
            {
                List<int> previousRoles = new List<int>();
                List<int> newRoles = new List<int>();

                //Search if exists in order to get the previous roles
                long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                ODSReporting report = db.ODSReporting.Find(reportId);
                if (report != null)
                {
                    //It exist, check the roles (the NIL doesn't matter)
                    previousRoles = getRoles(report, true);
                }

                //Now we have the previous situation, lets store the new data
                report = createReport(report, pForm);
                ((Objects.Traveler)Session["TRAVELER"]).ReportId = report.idODSReporting;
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
                        if (records != null) db.ReportSubstances.RemoveRange(records);
                    }
                }
                else
                {
                    //Prepare to delete all records in the Reportsbstances and block/hidde all screens in the workflow. Set the all the screen hits  to zero                    
                    if (uu.Count(a => a.idODSReporting == ((Objects.Traveler)Session["TRAVELER"]).ReportId) > 0)
                    {
                        var tt = uu.Where(a => a.idODSReporting == ((Objects.Traveler)Session["TRAVELER"]).ReportId).ToList();
                        db.ReportSubstances.RemoveRange(tt);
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
            pReport.actor_Destruction = pForm.AllKeys.Contains("chk_" + Constants.cteDestroyer.ToString());
            pReport.actor_Exporter = pForm.AllKeys.Contains("chk_" + Constants.cteExporter.ToString());
            pReport.actor_Importer = pForm.AllKeys.Contains("chk_" + Constants.cteImporter.ToString());
            pReport.actor_NoReporting = pForm.AllKeys.Contains("chk_" + Constants.cteNILer.ToString());
            pReport.actor_ProcessAgent = pForm.AllKeys.Contains("chk_" + Constants.cteProcessUserAgent.ToString());
            pReport.actor_Producer = pForm.AllKeys.Contains("chk_" + Constants.cteProducer.ToString());
            //The id (also the code) of the company is in the session
            pReport.company = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;

            //Take the data of the company and complete/update it. THE COMPANY SHOULD EXIST!!
            Companies company = db.Companies.Find(pReport.company);
            //ID,CODE and NAME are inmutable

            company.status = int.Parse((pForm["Company.status"] != null) ? pForm["Company.status"] : "3");
            company.address = pForm["Company.address"];
            company.postalCode = pForm["Company.postalCode"];
            company.region = pForm["Company.region"];
            company.country = int.Parse(pForm["Company.Country"]);

            company.EoriCode = pForm["Company.EoriCode"];
            company.VatCode = pForm["Company.VatCode"];

            pReport.useWithinReporting = "";
            pReport.xml_lang = "EN";
            pReport.status = 3; //At this point the report is no complete

            if (idNewRecord) { this.db.ODSReporting.Add(pReport); }
            
            if (!storeInDB())
            {
                throw new Exception("No record added to the Reports");
            }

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
                    //myContact.idContactInfo = long.Parse(contactData[0].ToString());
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
