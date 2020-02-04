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

            if (Session["TRAVELER"] == null && !Request.Params.AllKeys.Contains("companyId"))
            {

                //FATAL
                //NO COMPANY TO SEARCH - Kill them all and run
                Response.Clear();
                Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["DBRURL"]);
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

            } else if (Session["TRAVELER"] != null) {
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

            
            //Show the page, in order to get the user and password needed for get the data from BDR

           
            Session.Add("TRAVELER", _traveldata);

            return View();
        }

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

                    //url = ConfigurationManager.AppSettings["DATAURLBASE"].Replace("[COUNTRY]", ((Objects.Traveler)Session["TRAVELER"]).CompanyCountryCode).Replace("[COMPANY]", ((Objects.Traveler)Session["TRAVELER"]).CompanyCode);


                    
                    url = ((Objects.Traveler)Session["TRAVELER"]).Envelope +  ConfigurationManager.AppSettings["COMPANYDATA"];
                    //TODO REMOVE MOC
                    url = "https://bdr-test.eionet.europa.eu/ods/it/ods1/company_details_short";
                    user = ConfigurationManager.AppSettings["DESA_USER"];
                    pass = ConfigurationManager.AppSettings["DESA_PASS"];

                    //jObject = Objects.HTTPCaller.callTo(url, user, pass);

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


                    string code = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;

                    List<ODSEntities.Companies> companies = null;
                    companies = db.Companies.Where(c => c.code == code ).ToList();
                    ODSEntities.Companies myCompany = null;


                    if (companies == null || companies.Count == 0) {
                        //Is not in our DB

                        myCompany = new ODSEntities.Companies();
                        myCompany.companyId = code; // (string)jObject["company_id"];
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
                        storeInDB();

                    }
                    else if (companies.Count > 0 )
                    {
                        myCompany = companies[0];
                        myCompany.companyId = (string)jObject["company_id"];
                        myCompany.address = (string)jObject["address"];
                        myCompany.city = (string)jObject["city"];
                        //myCompany[0].code = (string)jObject["company_id"];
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