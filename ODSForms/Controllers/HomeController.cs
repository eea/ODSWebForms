using Newtonsoft.Json.Linq;
using ODSEntities;
using ODSForms.Objects;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace ODSForms.Controllers
{
    public class HomeController : ControllerBase
    {
        public ActionResult Index()
        {
            string companyCode = "";
            string countryCode = "";
            string language = "";
            string obligation = "";
            string envelope = "";
            string schema = "";
            string originalRequest = "";

            //Session doesn't exist and there is no company in the request
            //Not logged
            if (Session["TRAVELER"] == null && !Request.Params.AllKeys.Contains("companyId"))
            {
                try
                {
                    Response.Clear();
                    if (System.Configuration.ConfigurationManager.AppSettings["ISLOCAL"] == "Y")
                        Response.Redirect("~/?language=En&amp;envelope=https://bdr.eionet.europa.eu/ods/be/23/envxmlvg&amp;obligation=http://rod.eionet.europa.eu/obligations/213&amp;schema=http://dd.eionet.europa.eu/schemas/ods/ODSReport.xsd&amp;companyId=23");
                    else
                    {
                        Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["LOGIN"]);
                    }
                    Response.Close();

                }
                catch (Exception ex) {
                   
                    throw ex;
                }
                
            }
            else if (Request.Params.AllKeys.Contains("companyId")) {
                try
                { 
                    companyCode = Request.Params["companyId"];
                    Log.info("companyId in request " + companyCode);
                    language = ((Request.Params.AllKeys.Contains("language")) ? Request.Params["language"] : "EN").ToLower();
                    
                    Log.info("Languaje in request " + language);
                    language = ((language.Length > 2) ? language.Substring(0, 2) : language);
                    //Set the lenguaje in this step.
                    System.Globalization.CultureInfo cultureInfo = System.Globalization.CultureInfo.GetCultureInfo(language);
                    System.Threading.Thread.CurrentThread.CurrentUICulture = cultureInfo;
                    System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfo;
                    base.Initialize(HttpContext.Request.RequestContext);

                    envelope = ((Request.Params.AllKeys.Contains("envelope")) ? Request.Params["envelope"] : "");
                    //test change 3
                    //string urlTest = Request.Params["envelope"]+"/xml";
                    //System.Net.WebRequest.Create(urlTest);
                    Log.info("Envelope in request " + envelope);
                    countryCode = "";
                    if (envelope != "" && envelope.Replace("//", "/").Split('/').Length >= 3) {
                        if (db.Countries.Where(c => c.code == envelope.Replace("//", "/").Split('/')[3]) != null)
                        {
                            countryCode = envelope.Replace("//", "/").Split('/')[3];
                        }
                    }
                    Log.info("CountryCode in request " + countryCode);
                    obligation = ((Request.Params.AllKeys.Contains("obligation")) ? Request.Params["obligation"] : "");
                    schema = ((Request.Params.AllKeys.Contains("schema")) ? Request.Params["schema"] : "");
                    originalRequest = Request.ServerVariables["URL"] + "?" + Request.ServerVariables["QUERY_STRING"];
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else if (Session["TRAVELER"] != null) {
                try
                { 
                    int companyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
                    companyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
                    countryCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCountryCode; 
                    language = ((Objects.Traveler)Session["TRAVELER"]).Language;
                    obligation = ((Objects.Traveler)Session["TRAVELER"]).ObligationUrl;
                    envelope = ((Objects.Traveler)Session["TRAVELER"]).Envelope;
                    schema = ((Objects.Traveler)Session["TRAVELER"]).SchemaUrl;
                    originalRequest = ((Objects.Traveler)Session["TRAVELER"]).OriginalRequest;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            Session["INFOCCODE"] = companyCode; //Just to show in the log
            //Eliminate previous session to regenerate it
            if (Session["TRAVELER"] != null) Session.Remove("TRAVELER");
            Objects.Traveler _traveldata = new Objects.Traveler();
            _traveldata.OriginalRequest = originalRequest;
            _traveldata.CompanyCode = companyCode;
            _traveldata.CompanyCountryCode = countryCode;
            _traveldata.Language = language;
            _traveldata.ObligationUrl = obligation;
            _traveldata.Envelope = envelope;
            _traveldata.SchemaUrl = schema;
            Log.info("Session for " + companyCode + " regenerated.");

            List<ODSEntities.Companies> companies = null;

            try
            { 
                companies = db.Companies.Where(c => c.companyId == companyCode).ToList();
            }
            catch (Exception ex)
            {
                Log.error("HomeController:index Calling API COMPANYDATA (" + companyCode + ") Company Where fails: " + ex.Message);
                throw ex;
            }

            ODSEntities.Companies myCompany = null;
            JObject jObject = null;
            string url = _traveldata.Envelope + System.Configuration.ConfigurationManager.AppSettings["COMPANYDATA"];

            try
            { 
                jObject = Objects.HTTPCaller.callToSecureGet(url,getGingerSnap(), getBakerSesion());
            }
            catch (Exception ex)
            {
                Log.error("HomeController:index Calling API COMPANYDATA (" + companyCode + ") error " + ex.Message);
                throw ex;
            }

            if (companies == null || companies.Count == 0)
            {
                //Is not in our DB
                    Log.info("HomeController:index Company (" + _traveldata.CompanyCode  + ") is not in db, creating.");
                try { 
                    myCompany = new ODSEntities.Companies();
                    myCompany.id = db.Companies.Max(c => c.id) + 1;
                    myCompany.companyId = _traveldata.CompanyCode;
                    myCompany.code = _traveldata.CompanyCode; // To remove
                    myCompany.address = (string)jObject["address"];
                    myCompany.city = (string)jObject["city"];
                    countryCode = (string)jObject["country"];
                    myCompany.country = db.Countries.Where(c => c.name == countryCode).Select(c => c.id).First();
                    myCompany.EoriCode = (string)jObject["eori_code"];
                    myCompany.name = (string)jObject["company_name"];
                    myCompany.postalCode = (string)jObject["postal_code"];
                    myCompany.region = "";
                    myCompany.status = Objects.Constants.cteIncomplete;
                    myCompany.VatCode = "";
                    
                    db.Companies.Add(myCompany);
                    Log.info("New company created.");
                }
                catch (Exception ex)
                {
                    Log.error("Storing in DB: " + ex.Message);
                    throw ex;
                }

            }
            else if (companies.Count > 0)
            {
                Log.info("HomeController:index Company (" + _traveldata.CompanyCode + ") exists in DB ");
                try { 
                    myCompany = companies[0];
                    myCompany.companyId = companyCode;
                    myCompany.address = (string)jObject["address"];
                    myCompany.city = (string)jObject["city"];
                    myCompany.code = companyCode;
                    countryCode = (string)jObject["country"];
                    myCompany.country = db.Countries.Where(c => c.name == countryCode).Select(c => c.id).First();
                    myCompany.EoriCode = (string)jObject["eori_code"];
                    myCompany.name = (string)jObject["company_name"];
                    myCompany.postalCode = (string)jObject["postal_code"];
                    myCompany.region = myCompany.region;
                    myCompany.VatCode = myCompany.VatCode;
                }
                catch (Exception ex)
                {
                    Log.error( "Company exists in DB " + ex.Message);
                    Session.Add("COMEFROM", "Company exists in DB");
                    //throw ex;

                    //Redirect to BDR and show a message
                    string message = "The company doesn't exist. Click to go back to BDR.";
                    string title = "Go back to BDR";
                    MessageBoxButtons buttons = MessageBoxButtons.OK;
                    DialogResult result = MessageBox.Show(message, title, buttons);
                    if (result == DialogResult.OK)
                    {
                        Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["LOGIN"]);
                    }
                }
            }
            else
            {
                //FATAL
                //More than one company

            }

            storeInDB();

            if (!_traveldata.Envelope.Contains("/" + companyCode + "/"))
            {
                //If they are not the same, we must to know if there is correlation between both, the new and the old id
                string oldcode = envelope.Split('/')[5];
                string option = System.Configuration.ConfigurationManager.AppSettings["OLDNEWID"].Replace("{0}", companyCode).Replace("{1}", oldcode);
                jObject = Objects.HTTPCaller.callToSecureGet(_traveldata.Envelope + option, getGingerSnap(), getBakerSesion());
                if (jObject != null && jObject["match"] != null && jObject["match"].ToString() == "1")
                {
                    Log.warning("HomeController:index The company has an old company code (" + oldcode + ")");
                    _traveldata.OldCompanyCode = oldcode;
                }
                else
                {
                    Log.error("HomeController:index The company code (" + companyCode + ") doesn't match with the old company code (" + oldcode + ")");
                    return Redirect(System.Configuration.ConfigurationManager.AppSettings["LOGIN"]);
                }
            }
            else
            {
                Log.info("HomeController:index The company company code is the same in the param and in the envelope param");
            }

            //Session["TRAVELER"] = new Objects.Traveler();
            _traveldata.CompanyId = myCompany.id;
            _traveldata.CompanyName = myCompany.name;
            _traveldata.CompanyCode = myCompany.code;
            _traveldata.User = "";
            _traveldata.Pass = "";
            long reportId = -1;
            string year = "";

            ODSReporting report;

            //Delete previous reports for the company if it exists
            List<ODSReporting> rep = db.ODSReporting.Where(a => a.company == myCompany.id).ToList();

            if (rep != null)
            {
                foreach (ODSReporting odsRep in rep)
                {
                    db.ODSReporting.Remove(odsRep);
                }
                storeInDB();
                Log.info("Previous reportes deleted.");
            }

            bool createNew = false;
            //Check if "file" parameter exists and is not empty
            if (Request.Params.AllKeys.Count() > 0 && Request.Params.AllKeys.Contains("file_id"))
            {
                string xml = "";
                _traveldata.FileName = Request.Params["file_id"];
                Log.info("HomeCotroller:index exists XML file : " + _traveldata.Envelope + "/" + Request.Params["file_id"]);
                //Obtain the xml in order to store it in DB
                //call to the url of the file (envelope + filename)
                try
                {
                    var webRequest = System.Net.WebRequest.Create(_traveldata.Envelope + "/" + Request.Params["file_id"]);
                    Log.info("HomeCotroller:index Reading XML file online whith the following cookies (ginger/beaker) " + getGingerSnap() + " / " + getBakerSesion());
                    //Convert the file into a string
                    //xml = new StreamReader(webRequest.GetResponse().GetResponseStream()).ReadToEnd();
                    xml = HTTPCaller.callToSecureGet2(_traveldata.Envelope + "/" + Request.Params["file_id"], getGingerSnap(), getBakerSesion());
                    Log.info("HomeCotroller:index Readed: " + xml);
                    //xml = xml.Replace(System.Configuration.ConfigurationManager.AppSettings["ODSXSD"], System.Configuration.ConfigurationManager.AppSettings["LOCALODSXSD"]);

                    //And create the xml object
                    System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                    doc.LoadXml(xml);
                    Log.info("HomeCotroller:index parshed the xml");
                    //with the xml-stream decompose the xml and insert it into db
                    Objects.XML2DB creator = new Objects.XML2DB();

                    //Obtain the id for the report
                    report = creator.loadFromXML(doc, _traveldata.CompanyCode, _traveldata.OldCompanyCode, _traveldata.Envelope);
                    Log.info("HomeCotroller:index  XML stored.");
                    reportId = report.idODSReporting;
                    year = report.transactionYear.ToString();
                    Log.info("HomeCotroller:index XML successfully obtained.");
                }
                catch (Exception ex)
                {
                    Log.error("HomeCotroller: index Error creating the report with the XML format: " + ex.Message);
                    Log.info("HomeCotroller: index A new one will be generated");
                    createNew = true;
                    //throw ex;
                }
            }
            //If it is a new report
            if(!Request.Params.AllKeys.Contains("file_id") || createNew)
            {
                _traveldata.FileName = System.Configuration.ConfigurationManager.AppSettings["DEFAULTFILENAME"];
                Log.info("HomeCotroller:index add new report.");
                report = new ODSReporting
                {
                    company = myCompany.id,
                    useWithinReporting = "",
                    xml_lang = Session["TRAVELER"] != null ? ((Objects.Traveler)Session["TRAVELER"]).Language : "EN",
                    status = 3, //At this point the report is no complete
                    creationDate = DateTime.Now,
                    actorFeedstock = false,
                    actor_Destruction = false,
                    actor_Exporter = false,
                    actor_Importer = false,
                    actor_NoReporting = false,
                    actor_ProcessAgent = false,
                    actor_Producer = false,
                    transactionYear = DateTime.Now.Year - 1,
                    transactionYear_valid = true,
                    envelope = _traveldata.Envelope
                };

                this.db.ODSReporting.Add(report);

                storeInDB();
                reportId = report.idODSReporting;
                year = report.transactionYear.ToString();

                Log.info("HomeCotroller:index New report created.");
            }
           
            _traveldata.ReportId = reportId;
            _traveldata.ReportYear = year;
            Session.Add("TRAVELER", _traveldata);
            //return RedirectToAction("Index", "ReportInfo");
            return RedirectToAction("Index", "CompanyReports");
        }
    }
}