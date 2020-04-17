using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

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

            //Session doesn't exists and there is no company in the request
            //Not logged
            if (Session["TRAVELER"] == null && !Request.Params.AllKeys.Contains("companyId"))
            {
                Response.Clear();
                if (System.Configuration.ConfigurationManager.AppSettings["ISLOCAL"] == "Y")
                    Response.Redirect("~/?language=En&amp;envelope=https://bdr.eionet.europa.eu/ods/be/23/envxmlvg&amp;obligation=http://rod.eionet.europa.eu/obligations/213&amp;schema=http://dd.eionet.europa.eu/schemas/ods/ODSReport.xsd&amp;companyId=23");
                else
                    Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["LOGIN"]);
                Response.Close();
            }
            else if (Request.Params.AllKeys.Contains("companyId")) {
                companyCode = Request.Params["companyId"];
                countryCode = ((Request.Params.AllKeys.Contains("country")) ? Request.Params["country"] : "it");
                language = ((Request.Params.AllKeys.Contains("language")) ? Request.Params["language"] : "EN");
                obligation = ((Request.Params.AllKeys.Contains("obligation")) ? Request.Params["obligation"] : "");
                envelope = ((Request.Params.AllKeys.Contains("envelope")) ? Request.Params["envelope"] : "");
                schema = ((Request.Params.AllKeys.Contains("schema")) ? Request.Params["schema"] : "");
                originalRequest = Request.ServerVariables["URL"] + "?" + Request.ServerVariables["QUERY_STRING"];
            }
            else if (Session["TRAVELER"] != null) {
                int companyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
                companyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
                countryCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCountryCode; 
                language = ((Objects.Traveler)Session["TRAVELER"]).Language;
                obligation = ((Objects.Traveler)Session["TRAVELER"]).ObligationUrl;
                envelope = ((Objects.Traveler)Session["TRAVELER"]).Envelope;
                schema = ((Objects.Traveler)Session["TRAVELER"]).SchemaUrl;
                originalRequest = ((Objects.Traveler)Session["TRAVELER"]).OriginalRequest;
            }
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


            List<ODSEntities.Companies> companies = null;
            companies = db.Companies.Where(c => c.companyId == companyCode).ToList();
            ODSEntities.Companies myCompany = null;
            JObject jObject = null;
            string url = _traveldata.Envelope + System.Configuration.ConfigurationManager.AppSettings["COMPANYDATA"];
            
            jObject = Objects.HTTPCaller.callToSecureGet(url,getGingerSnap(), getBakerSesion());
            if (companies == null || companies.Count == 0)
            {
                //Is not in our DB
                myCompany = new ODSEntities.Companies();
                myCompany.id = db.Companies.Max(c => c.id) + 1;
                myCompany.companyId = companyCode;
                myCompany.code = companyCode; // To remove
                myCompany.address = (string)jObject["address"];
                myCompany.city = (string)jObject["city"];
                myCompany.code = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
                countryCode = (string)jObject["country"];
                myCompany.country = db.Countries.Where(c => c.name == countryCode).Select(c => c.id).First();
                myCompany.EoriCode = (string)jObject["eori_code"];
                myCompany.name = (string)jObject["company_name"];
                myCompany.postalCode = (string)jObject["postal_code"];
                myCompany.region = "";
                myCompany.status = Objects.Constants.cteIncomplete;
                myCompany.VatCode = "";

                db.Companies.Add(myCompany);

            }
            else if (companies.Count > 0)
            {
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
            else
            {
                //FATAL
                //More than one company

            }

            storeInDB();
            //Session["TRAVELER"] = new Objects.Traveler();
            _traveldata.CompanyId = myCompany.id;
            _traveldata.CompanyName = myCompany.name;
            _traveldata.CompanyCode = myCompany.code;
            _traveldata.User = "";
            _traveldata.Pass = "";


            //Show the page, in order to get the user and password needed for get the data from BDR
            Session.Add("TRAVELER", _traveldata);
            return RedirectToAction("Index", "CompanyReports");

            //return View();
        }

        /// <summary>
        /// Deprecated. This method is not neccesary
        /// </summary>
        [HttpPost]
        public ActionResult Save(FormCollection pForm)
        {
            JObject jObject = null;
            string user = "";
            string pass = "";
            string url = "";
            try
            {

                if (!pForm.AllKeys.Contains("user") || !pForm.AllKeys.Contains("pass")  || pForm["user"].Trim() =="" || pForm["pass"].Trim() == "") {
                    //Fatal
                    //Go back  or close or kill them all
                }
                else {
                    user = pForm["user"].Trim();
                    pass = pForm["pass"].Trim();

                    url = ConfigurationManager.AppSettings["LOGINURL"].Replace("{0}", ((Objects.Traveler)Session["TRAVELER"]).Envelope + ConfigurationManager.AppSettings["COMPANYDATA"]);
                    url = url.Replace("{1}", pForm["user"].Trim());
                    url = url.Replace("{2}", pForm["pass"].Trim());

                    //TODO REMOVE MOC
                    url = "https://bdr.eionet.europa.eu/acl_users/cookie_auth/login?came_from=https%3A//bdr.eionet.europa.eu/ods/gb/ods23922/envxdowja/company_details_short&__ac_name=asensjos&__ac_password=disidencia";
                    user = ConfigurationManager.AppSettings["DESA_USER"];
                    pass = ConfigurationManager.AppSettings["DESA_PASS"];

                    jObject = Objects.HTTPCaller.callToSecureGet(url, (Session["GINGERSNAP"] != null) ? Session["GINGERSNAP"].ToString() : "", (Session["BAKERSESSION"] != null) ? Session["BAKERSESSION"].ToString() : "");
                   

                    string companyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;

                    List<ODSEntities.Companies> companies = null;
                    companies = db.Companies.Where(c => c.companyId == companyCode).ToList();
                    ODSEntities.Companies myCompany = null;


                    if (companies == null || companies.Count == 0) {
                        //Is not in our DB

                        myCompany = new ODSEntities.Companies();
                        myCompany.id = db.Companies.Max(c => c.id) + 1;
                        myCompany.companyId = companyCode; 
                        myCompany.code = companyCode; // To remove
                        myCompany.address = (string)jObject["address"];
                        myCompany.city = (string)jObject["city"];
                        myCompany.code = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
                        string countryCode = (string)jObject["country"];
                        myCompany.country = db.Countries.Where(c => c.name == countryCode).Select(c => c.id).First();
                        myCompany.EoriCode = (string)jObject["eori_code"];
                        myCompany.name = (string)jObject["company_name"];
                        myCompany.postalCode = (string)jObject["postal_code"];
                        myCompany.region = "";
                        myCompany.status = Objects.Constants.cteIncomplete;
                        myCompany.VatCode = "";

                        db.Companies.Add(myCompany);

                    }
                    else if (companies.Count > 0 )
                    {
                        myCompany = companies[0];
                        myCompany.companyId = companyCode;
                        myCompany.address = (string)jObject["address"];
                        myCompany.city = (string)jObject["city"];
                        myCompany.code = companyCode;
                        string countryCode = (string)jObject["country"];
                        myCompany.country = db.Countries.Where(c => c.name == countryCode).Select(c => c.id).First();
                        myCompany.EoriCode = (string)jObject["eori_code"];
                        myCompany.name = (string)jObject["company_name"];
                        myCompany.postalCode = (string)jObject["postal_code"];
                        myCompany.region = myCompany.region;
                        myCompany.VatCode = myCompany.VatCode;

                    }
                    else
                    {
                        //FATAL
                        //More than one company

                    }




                    storeInDB();
                    ((Objects.Traveler)Session["TRAVELER"]).CompanyId = myCompany.id;
                    ((Objects.Traveler)Session["TRAVELER"]).CompanyName = myCompany.name;
                    ((Objects.Traveler)Session["TRAVELER"]).CompanyCode = myCompany.code;
                    
                    ((Objects.Traveler)Session["TRAVELER"]).User = user;
                    ((Objects.Traveler)Session["TRAVELER"]).Pass = pass;


                    return RedirectToAction("Index", "CompanyReports");


                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
            return View();

        }

    }
}