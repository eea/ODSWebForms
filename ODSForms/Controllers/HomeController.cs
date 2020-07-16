using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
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

            //Session doesn't exists and there is no company in the request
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
                        if (Session["DOOMREQUEST"] != null)
                            Session["DOOMREQUEST"] += "/Home: " + Request.Url.ToString() + " (" + Request.QueryString + ")";
                        else
                            Session.Add("DOOMREQUEST", "Home: " + Request.Url.ToString() + " (" + Request.QueryString + ")");
                        Response.Redirect("~/Checker");
                        //Response.Redirect(System.Configuration.ConfigurationManager.AppSettings["LOGIN"]);
                    }

                    Response.Close();

                }
                catch (Exception ex) {
                    Session.Add("COMEFROM", "No sesion, no params");
                    throw ex;
                }
                
            }
            else if (Request.Params.AllKeys.Contains("companyId")) {
                try { 
                    companyCode = Request.Params["companyId"];
                    countryCode = ((Request.Params.AllKeys.Contains("country")) ? Request.Params["country"] : "it");
                    language = ((Request.Params.AllKeys.Contains("language")) ? Request.Params["language"] : "EN");
                    obligation = ((Request.Params.AllKeys.Contains("obligation")) ? Request.Params["obligation"] : "");
                    envelope = ((Request.Params.AllKeys.Contains("envelope")) ? Request.Params["envelope"] : "");
                    schema = ((Request.Params.AllKeys.Contains("schema")) ? Request.Params["schema"] : "");
                    originalRequest = Request.ServerVariables["URL"] + "?" + Request.ServerVariables["QUERY_STRING"];
                }
                catch (Exception ex)
                {
                    Session.Add("COMEFROM", "load from param companyId");
                    throw ex;
                }
            }
            else if (Session["TRAVELER"] != null) {
                try { 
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
                    Session.Add("COMEFROM", "load from session");
                    throw ex;
                }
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
            try { 
            companies = db.Companies.Where(c => c.companyId == companyCode).ToList();
            }
            catch (Exception ex)
            {
                Session.Add("COMEFROM", "Company Where fails");
                throw ex;
            }
            ODSEntities.Companies myCompany = null;
            JObject jObject = null;
            string url = _traveldata.Envelope + System.Configuration.ConfigurationManager.AppSettings["COMPANYDATA"];
            try { 
            jObject = Objects.HTTPCaller.callToSecureGet(url,getGingerSnap(), getBakerSesion());
            }
            catch (Exception ex)
            {
                Session.Add("COMEFROM", "HttpCaller fails");
                throw ex;
            }
            if (companies == null || companies.Count == 0)
            {
                //Is not in our DB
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
                }
                catch (Exception ex)
                {
                    Session.Add("COMEFROM", "Company doesn't exist in DB");
                    throw ex;
                }

            }
            else if (companies.Count > 0)
            {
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
                    Session.Add("COMEFROM", "Company exists in DB");
                    throw ex;
                }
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

            if (Request.Params.AllKeys.Contains("file"))
            {
                Models.ODSReporting xml = new Models.ODSReporting();
                XmlSerializer serializer = new XmlSerializer(typeof(Models.ODSReporting));
                MemoryStream stream = new MemoryStream();

                serializer.Serialize(stream, xml);
                stream.Position = 0;

                var file = File(stream, "application/xml", "Ozone_Depleting_Substances.xml");
                _traveldata.File = (MemoryStream)file.FileStream;

                Session.Add("TRAVELER", _traveldata);
                return RedirectToAction("Upload", "LoadReport");

                //return RedirectToAction("Edit", "CompanyReports");
            }
            else
            {
                Session.Add("TRAVELER", _traveldata);
                return RedirectToAction("Index", "ReportInfo");
            }

            //Show the page, in order to get the user and password needed for get the data from BDR
            //Session.Add("TRAVELER", _traveldata);
            //return RedirectToAction("Index", "CompanyReports");

            //return View();
        }

    }
}