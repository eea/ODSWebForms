using ODSEntities;
using ODSForms.Objects;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Text.RegularExpressions;
using System.Configuration;
using System.IO;
using System.Web.UI;
using System.Windows.Forms;
using PdfSharp.Pdf;
using TheArtOfDev.HtmlRenderer.PdfSharp;
using PdfSharp;

namespace ODSForms.Controllers
{
    public class RunQAController : ControllerBase
    {
        // GET: RunQA
        public ActionResult Index()
        {
            if (Session["TRAVELER"] == null)
                return RedirectToAction("Index", "CompanyReports");

            else
            {
                ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);


                var myModel = new Models.RunQAFormModel
                {
                    CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId,
                    CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode,
                    CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName,
                    ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId,
                    Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear,
                    Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances,
                };

                //Before to start to collect and check the data we should to load the data from the BDR (stock and licenses)
                loadExternalFiles();

                //Execute validation stored procedure wh
                SqlParameter param1 = new SqlParameter("@idODSreporting", myModel.ReportId);
                db.Database.ExecuteSqlCommand("a_validation @idODSreporting", param1);

                myModel = loadData(myModel);

                return View(myModel);
            }
        }

        private Models.RunQAFormModel loadData(Models.RunQAFormModel pModel)
        {
            var statusID = db.ODSReporting.First(x => x.idODSReporting == pModel.ReportId).status;
            pModel.Status = db.M_Status.First(x => x.id == statusID).status;

            pModel.SelectedRole = this.GetRoleNames(pModel.ReportId);


            var validation = db.Validation.Where(v => v.idODSReporting == pModel.ReportId).ToList().Last();
            //List<ValidationMessages> records = db.Validation.Where(v => v.idODSReporting == myModel.ReportId).First().ValidationMessages.ToList();
            List<ValidationMessages> records = db.ValidationMessages.Where(vm => vm.idValidation == validation.id).ToList();
            //Get all the records for this table (idSection)
            var comment = db.ODSReporting.Where(or => or.idODSReporting == pModel.ReportId).FirstOrDefault().comments;
            var blockerCount = db.ValidationMessages.Where(vm => vm.idValidation == validation.id && vm.errorlevel == "BLOCKER").Count();
            var warningCount = db.ValidationMessages.Where(vm => vm.idValidation == validation.id && vm.errorlevel == "WARNING").Count();
            var dateSubmission = db.ODSReporting.Where(r => r.idODSReporting == pModel.ReportId).Select(r => r.submissionDate).ToList().Last();

            if (comment == null)
            {
                comment = "no comment";
            };

            pModel.BlockerCount = blockerCount;
            pModel.WarningCount = warningCount;
            pModel.Comment = comment;
            pModel.DateOfSubmission = dateSubmission;


            if (records.Count > 0)
                foreach (ValidationMessages record in records)
                {

                    var substance = "";
                    var sectionTitle = "";
                    var useType = "";


                    if (record.idSubstance == null)
                    {
                        substance = "No substance";
                    }
                    else
                    {
                        substance = string.Format("{0} ({1})", db.Substances.Where(sb => sb.id == record.idSubstance).FirstOrDefault().code, db.Substances.Where(sb => sb.id == record.idSubstance).FirstOrDefault().virgin ? "Virgin" : "no-virgin");
                    };

                    if (record.idSection == null)
                    {
                        sectionTitle = "No section";
                    }
                    else
                    {
                        sectionTitle = db.ReportSections.Where(rs => rs.num == record.idSection).FirstOrDefault().title;
                    }
                    if (record.idUsetype == null)
                    {
                        useType = "No use type";
                    }
                    else if (record.idSection == 121)
                    {
                        useType = db.Process.Where(p => p.id == record.idUsetype).FirstOrDefault().description;
                    }
                    else
                    {
                        useType = db.UseTypes.Where(rs => rs.id == record.idUsetype).FirstOrDefault().usetype;
                    }


                    Objects.ValidationLazy row = new Objects.ValidationLazy
                    {
                        ErrLevel = record.errorlevel,
                        ErrCode = record.errCode,
                        Substance = substance,
                        SectionTitle = sectionTitle,
                        Message = record.message,
                        Quantity = record.value.Equals(null) ? "0" : record.value.ToString(),
                        CorrectQuantity = record.correctValue.Equals(null) ? "0" : record.correctValue.ToString(),
                        UseType = useType,
                        Comment = comment,
                        Num = record.idSection.ToString()


                    };

                    pModel.Validation.Add(row);
                }

            List<ContactInfo> contactRecords = db.ContactInfo.Where(ci => ci.idCompany == pModel.CompanyId && ci.idODSReporting == pModel.ReportId).ToList();
            foreach (ContactInfo record in contactRecords)
            {
                ContactInfo contactRow = new ContactInfo
                {
                    ContactPerson = record.ContactPerson,
                    Telephone = record.Telephone,
                    FaxNumber = record.FaxNumber,
                    Email = record.Email
                };
                pModel.ContanctInfo.Add(contactRow);

            }
            return pModel;
        }

        private void loadExternalFiles()
        {
            loadLicenses();
            loadStores();
            loadLicenseProcess();
        }

        private void loadLicenses()
        {
            Newtonsoft.Json.Linq.JObject jObject = callJson(ConfigurationManager.AppSettings["LICENSESDATA"]);

            License newLicense = null;
            string companyCode = ((Traveler)Session["TRAVELER"]).CompanyCode;
            string year = ((Traveler)Session["TRAVELER"]).ReportYear;

            if (jObject["result"].ToString() == "Ok")
            {
                //Remove previous licenses for the company and year
                foreach (License oldLicense in db.License.Where(l => l.ODS_code == companyCode && l.useYear == year))
                {
                    db.License.Remove(oldLicense);
                }
                //Load the new ones
                foreach (var license in jObject["licences"])
                {
                    /*{
                        "licences": [
                            {
                                "substance": "HBFC-31 B1 (virgin)", 
                                "company_id": 1023, 
                                "organization_country_name": "IT", 
                                "year": 2019, 
                                "use_kind": "free circulation", 
                                "use_desc": "feedstock", 
                                "type": "import", 
                                "quantity": 205
                            }
                        ]
                    }*/
                    newLicense = new License();
                    newLicense.Sub_Name = (string)license["substance"];
                    newLicense.ODS_code = (string)license["company_id"];
                    newLicense.country = (string)license["organization_country_name"]; //country 
                    newLicense.useYear = (string)license["year"];
                    newLicense.Lic_Use_Kind = (string)license["use_kind"];
                    newLicense.Lic_Use_Desc = (string)license["use_desc"];
                    newLicense.Lic_Type = (string)license["type"];
                    newLicense.licences = (int)license["quantity"];

                    db.License.Add(newLicense);

                }
                storeInDB();
            }
            else
            {
                //throw new Exception("No licenses loaded: " + ((jObject["message"].ToString()!="null")? jObject["message"].ToString():"No error description"));

            }
        }

        private void loadStores()
        {

            Newtonsoft.Json.Linq.JObject jObject = callJson(ConfigurationManager.AppSettings["STOCKDATA"]);

            StocksData newStock = null;
            string companyCode = ((Traveler)Session["TRAVELER"]).CompanyCode;
            string year = ((Traveler)Session["TRAVELER"]).ReportYear;

            if (jObject["result"].ToString() == "Ok")
            {
                //Remove previous licenses for the company and year
                foreach (StocksData oldStock in db.StocksData.Where(l => l.code == companyCode && l.stockYear == year))
                {
                    db.StocksData.Remove(oldStock);
                }
                //Load the new ones
                foreach (var stock in jObject["licences"])
                {
                    /*How is the response?*/
                    newStock = new StocksData();
                    newStock.is_virgin = (((string)stock["substance"]) == "true") ? true : false;
                    newStock.result = (int)stock["company_id"];
                    newStock.stockYear = (string)stock["stockYear"]; //country 
                    newStock.substance_name_form = year;
                    newStock.code = companyCode;

                    db.StocksData.Add(newStock);

                }
                storeInDB();
            }
            else
            {
                //throw new Exception("No licenses loaded: " + ((jObject["message"].ToString()!="null")? jObject["message"].ToString():"No error description"));

            }

        }

        private void loadLicenseProcess()
        {
            //LINCESEPROCESSDATA
            Newtonsoft.Json.Linq.JObject jObject = callJson(ConfigurationManager.AppSettings["LINCESEPROCESSDATA"]);

            LicenseProcess newLicense = null;
            string companyCode = ((Traveler)Session["TRAVELER"]).CompanyCode;
            string year = ((Traveler)Session["TRAVELER"]).ReportYear;

            if (jObject["result"].ToString() == "Ok")
            {
                //Remove previous licenses for the company and year
                foreach (LicenseProcess oldLicense in db.LicenseProcess.Where(l => l.ODS_code == companyCode && l.Year == year))
                {
                    db.LicenseProcess.Remove(oldLicense);
                }
                //Load the new ones
                foreach (var license in jObject["licences"])
                {
                    /*how is the response?*/
                    newLicense = new LicenseProcess();
                    newLicense.Company = (string)license["substance"];
                    newLicense.Member_State = (string)license["company_id"];
                    newLicense.ODS_code = (string)license["organization_country_name"]; //country 
                    newLicense.PAU_use = (string)license["year"];
                    newLicense.Process_name_DG_Clima = (string)license["use_kind"];
                    newLicense.Substance = (string)license["use_desc"];
                    newLicense.Type = (string)license["type"];
                    newLicense.Value = (int)license["quantity"];
                    newLicense.Year = (string)license["quantity"];
                    db.LicenseProcess.Add(newLicense);
                }
                storeInDB();
            }
            else
            {
                //throw new Exception("No licenses loaded: " + ((jObject["message"].ToString()!="null")? jObject["message"].ToString():"No error description"));

            }

        }

        private Newtonsoft.Json.Linq.JObject callJson(string pAction)
        {
            string url = ConfigurationManager.AppSettings["LOGINURL"].Replace("{0}", ((Objects.Traveler)Session["TRAVELER"]).Envelope + pAction);
            url = url.Replace("{1}", ConfigurationManager.AppSettings["ODSUSER"]);
            url = url.Replace("{2}", HttpUtility.UrlEncode(ConfigurationManager.AppSettings["ODSPASS"]));

            //TODO REMOVE MOC
            url = "https://bdr.eionet.europa.eu/acl_users/cookie_auth/login?came_from=https%3A//bdr.eionet.europa.eu/ods/gb/ods23922/envxdowja/aggregated_licences&__ac_name=asensjos&__ac_password=disidencia";

            return Objects.HTTPCaller.callToSecureGet(url, (Session["GINGERSNAP"] != null) ? Session["GINGERSNAP"].ToString() : "", (Session["BAKERSESSION"] != null) ? Session["BAKERSESSION"].ToString() : "");


        }

        public ActionResult Export()
        {
            var myModel = new Models.RunQAFormModel
            {
                CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId,
                CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode,
                CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName,
                ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId,
                Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear,
                Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances,
            };
            myModel = loadData(myModel);

            string htmlpathern = System.IO.File.ReadAllText(Server.MapPath("~/Content/pathernQA.txt"));
           
            
            if (myModel.BlockerCount == 0)
            {
               htmlpathern = htmlpathern.Replace("{blockercount}", ConstantsQA.countOk);
            }
            else
            {

                htmlpathern = htmlpathern.Replace("{blockercount}", ConstantsQA.blockerCount.Replace("{count}", myModel.BlockerCount.ToString()));
            }
                                
          //

            PdfDocument pdfDocument = new PdfDocument();
            PdfDocument pdf = PdfGenerator.GeneratePdf(htmlpathern, PageSize.A4, 60);



            MemoryStream stream = new MemoryStream();

            pdf.Save(stream, false);

            stream.Position = 0;
            return File(stream, "application/pdf", "Ozone_Depleting_SubstancesQAResult.pdf");

        }




    }
}
