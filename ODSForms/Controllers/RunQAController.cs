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
using PdfSharp.Pdf;
using TheArtOfDev.HtmlRenderer.PdfSharp;
using PdfSharp;
using System.Net;

namespace ODSForms.Controllers
{
    public class RunQAController : ControllerBase
    {
        // GET: RunQA
        public ActionResult Index()
        {
            Log.info("Starting RQA");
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
                Log.info("RQA: loading extarnal files from BDR API");
                loadExternalFiles();
                Log.info("RQA: files loaded");
                //Execute validation stored procedure wh
                Log.info("RQA: Starting the RunQA by stored procedures in the Database");
                SqlParameter param1 = new SqlParameter("@idODSreporting", myModel.ReportId);
                db.Database.ExecuteSqlCommand("a_validation @idODSreporting", param1);

                myModel = loadData(myModel);
                Log.info("RQA: WorkComplete");
                return View(myModel);
            }
        }

        private Models.RunQAFormModel loadData(Models.RunQAFormModel pModel)
        {
            //var statusID = db.ODSReporting.First(x => x.idODSReporting == pModel.ReportId).status;
            ODSReporting myReport = db.ODSReporting.Find(pModel.ReportId);
            var statusID = myReport.status;
            //pModel.Status = db.M_Status.First(x => x.id == statusID).status;
            pModel.Status = myReport.M_Status.status;
            pModel.SelectedRole = this.GetRoleNames(pModel.ReportId);
            //Validation validation = db.Validation.Where(v => v.idODSReporting == pModel.ReportId).ToList().Last();
            Validation validation = myReport.Validation.ToList().Last();
            List<ValidationMessages> records = validation.ValidationMessages.ToList();
            //List<ValidationMessages> records = db.Validation.Where(v => v.idODSReporting == myModel.ReportId).First().ValidationMessages.ToList();
            //List <ValidationMessages> records = db.ValidationMessages.Where(vm => vm.idValidation == validation.id).ToList();

            //Get all the records for this table (idSection)
            pModel.Comment = (myReport.comments == null) ? "no comment" : myReport.comments;
            pModel.BlockerCount = records.Where(vm => vm.errorlevel == "BLOCKER").Count();
            pModel.WarningCount = records.Where(vm => vm.errorlevel == "WARNING").Count();
            pModel.DateOfSubmission = myReport.submissionDate;
            pModel.CompanyAdress = myReport.Companies.address;
            pModel.CompanyCity = myReport.Companies.city;

            var comment = "";

            if (records.Count > 0)
            {
                foreach (ValidationMessages record in records)
                {

                    var substance = "";
                    var sectionTitle = "";
                    var useType = "";
                    var sourceCountry = "";
                    var customsProcedure = "";
                    var destinationCountry = "";
                    var containment = "";
                    var table12section = "";
                    var t12processComment = "";

                    if (record.idSubstance == null)
                    {
                        substance = "No substance";
                    }
                    else
                    {
                        substance = string.Format("{0} ({1})", db.Substances.Where(sb => sb.id == record.idSubstance).FirstOrDefault().code, db.Substances.Where(sb => sb.id == record.idSubstance).FirstOrDefault().virgin ? "Virgin" : "non-virgin");
                    };

                    if (record.idSection == null)
                    {
                        sectionTitle = "No section";
                    }
                    else
                    {
                        sectionTitle = db.ReportSections.Where(rs => rs.num == record.idSection).FirstOrDefault().title;
                    }

                    if (record.idUsetype == null && record.idSection != 9)
                    {
                        useType = "No use type";
                    }
                    else if (record.idUsetype == null && record.idSection == 9 && record.errCode != "090802")
                    {
                        useType = "At 31 December total";
                    }
                    else if (record.idUsetype == 3 && record.idSection == 9 && record.errCode == "090802")
                    {
                        useType = "At 31 December destruction";
                    }
                    else if (record.idUsetype == 33 && record.idSection == 9 && record.errCode == "090802")
                    {
                        useType = "At 31 December for feedstock use in EU";
                    }
                    else if (record.idSection == 7)
                    {
                        sourceCountry = record.sourceCountry;
                        customsProcedure = record.customsProcedure;
                        useType = db.UseTypes.Where(rs => rs.id == record.idUsetype).FirstOrDefault().usetype;
                    }
                    else if (record.idSection == 9 && record.errCode != "090301")
                    {
                        useType = "At 31 December total";
                    }
                    else if (record.idSection == 9 && record.errCode == "090301" && record.idUsetype == 6)
                    {
                        useType = "At 31 December for feedstock use in EU";
                    }
                    else if (record.idSection == 9 && record.errCode == "090301" && record.idUsetype == 7)
                    {
                        useType = "At 31 December feedstock use outside EU";
                    }
                    else if (record.idSection == 9 && record.errCode == "090301" && record.idUsetype == 29)
                    {
                        useType = "At 31 December destruction";
                    }
                    else if (record.idSection == 11)
                    {
                        destinationCountry = record.destinationCountry;
                        useType = db.UseTypes.Where(rs => rs.id == record.idUsetype).FirstOrDefault().usetype;
                    }
                    else if (record.idSection == 121)
                    {
                        useType = db.Process.Where(p => p.id == record.idUsetype).FirstOrDefault().description;
                        containment = db.ProcessByQyt.Where(pbq => pbq.idProcessCode == record.idUsetype).FirstOrDefault().containment;
                        table12section = record.table12section.ToString();
                        comment = db.ODSReporting.Where(odsr => odsr.idODSReporting == pModel.ReportId).FirstOrDefault().PauFdstcomments;

                        if (record.errCode != "001203" && record.errCode != "001204")
                        {
                            t12processComment = db.ProcessByQyt.Where(pbq => pbq.idODSReporting == pModel.ReportId && pbq.id == record.table12section).FirstOrDefault().comment;
                            t12processComment += ((t12processComment != "") ? "\n" : "") + db.ProcessByQyt.Where(pbq => pbq.idODSReporting == pModel.ReportId && pbq.id == record.table12section).FirstOrDefault().containment;
                        }
                        else
                        {
                            t12processComment = db.ProcessByQyt.Where(pbq => pbq.idODSReporting == pModel.ReportId && pbq.idProcessCode == record.idUsetype).FirstOrDefault().containment;
                        }
                    }
                    else
                    {
                        useType = db.UseTypes.Where(rs => rs.id == record.idUsetype).FirstOrDefault().usetype;
                    }

                    if (record.errCode.Equals("000801") || record.errCode.Equals("000802"))
                    {
                        comment = db.ReportSubstances.Where(rs => rs.idODSReporting == pModel.ReportId && rs.idSubstance == record.idSubstance && rs.useType == record.idUsetype).FirstOrDefault().comment;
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
                        Num = record.idSection.ToString(),
                        SourceCountry = sourceCountry,
                        DestinationCountry = destinationCountry,
                        CustomsProcedure = customsProcedure,
                        Containment = containment,
                        Table12Section = table12section,
                        T12processComment = t12processComment
                    };

                    pModel.Validation.Add(row);
                }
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
            Log.info("loadLicenses: Calling the api from " + ((Traveler)Session["TRAVELER"]).Envelope);
            Newtonsoft.Json.Linq.JObject jObject = callJson(ConfigurationManager.AppSettings["LICENSESDATA"]);

            License newLicense = null;
            string companyCode = ((Traveler)Session["TRAVELER"]).CompanyCode;
            string year = ((Traveler)Session["TRAVELER"]).ReportYear;

            if (jObject["result"].ToString() == "Ok")
            {
                Log.info("loadLicenses: Response ok: ");
                //Remove previous licenses for the company and year
                Log.info("loadLicenses: Remove previous licenses for the company(" + companyCode + ") and year(" + year + ")");
                foreach (License oldLicense in db.License.Where(l => l.ODS_code == companyCode && l.useYear == year))
                {
                    db.License.Remove(oldLicense);
                }
                //Load the new ones if there are
                if (jObject["licences"].Count() > 0)
                {
                    Log.info("loadLicenses: Insert licenses (" + jObject["licences"] + ") for the company(" + companyCode + ") and year(" + year + ")");
                    foreach (var license in jObject["licences"])
                    {
                        newLicense = new License();
                        newLicense.Sub_Name = (string)license["substance"];
                        newLicense.ODS_code = (string)license["company_id"];
                        newLicense.country = (string)license["s_orig_country_name"]; //source country 
                        newLicense.useYear = (string)license["year"];
                        newLicense.Lic_Use_Kind = (string)license["use_kind"];
                        newLicense.Lic_Use_Desc = (string)license["use_desc"];
                        newLicense.Lic_Type = (string)license["type"];

                        try
                        {
                            newLicense.licences = (int)license["quantity"];
                        }
                        catch (Exception ex)
                        {
                            Log.error("loadStores: wrong value " + license["quantity"].ToString() + " for the company(" + companyCode + ") and year(" + year + ")");
                            newLicense.licences = 0;
                        }
                        db.License.Add(newLicense);

                    }
                }
                else
                {
                    Log.warning("loadLicenses: no licenses for " + ((Traveler)Session["TRAVELER"]).Envelope);
                }
                storeInDB();
            }
            else
            {
                Log.error("loadLicenses: Error in the stocks JSon for the " + ((Traveler)Session["TRAVELER"]).Envelope + ". " + jObject["message"]);
                //throw new Exception("No licenses loaded: " + ((jObject["message"].ToString()!="null")? jObject["message"].ToString():"No error description"));

            }
        }

        private void loadStores()
        {
            Log.warning("loadStores: Calling the api from  " + ((Traveler)Session["TRAVELER"]).Envelope);
            string url = ((Traveler)Session["TRAVELER"]).Envelope + System.Configuration.ConfigurationManager.AppSettings["STOCKDATA"];
            Newtonsoft.Json.Linq.JObject jObject = Objects.HTTPCaller.callToSecureGet(url, getGingerSnap(), getBakerSesion());

            StocksData newStock = null;
            string companyCode = ((Traveler)Session["TRAVELER"]).CompanyCode;
            string year = (int.Parse(((Traveler)Session["TRAVELER"]).ReportYear) - 1).ToString();

            if (jObject["result"].ToString() == "Ok")
            {
                //There are data in the JSon
                if (jObject[companyCode][year] != null)
                {
                    //Remove previous licenses for the company and year
                    Log.info("loadStores: Remove previous licenses for the company(" + companyCode + ") and year(" + year + ")");
                    foreach (StocksData oldStock in db.StocksData.Where(l => l.code == companyCode && l.stockYear == year))
                    {
                        db.StocksData.Remove(oldStock);
                    }
                    Log.info("loadStores:  Insert licenses for the company(" + companyCode + ") and year(" + year + ")");
                    foreach (var child in jObject[companyCode][year].Children())
                    {
                        newStock = new StocksData();
                        newStock.is_virgin = ((Boolean)child["is_virgin"]) ? true : false;
                        try
                        {
                            newStock.result = (int)child["result"];
                        }
                        catch (Exception ex)
                        {
                            Log.error("loadStores: wrong value " + child["result"].ToString() + " for the company(" + companyCode + ") and year(" + year + ")");
                            newStock.result = 0;
                        }
                        newStock.stockYear = year; //country 
                        newStock.substance_name_form = (string)child["substance_name_form"];
                        newStock.code = companyCode;
                        newStock.type = (string)child["type"];
                        db.StocksData.Add(newStock);
                    }
                }
                else
                {
                    Log.warning("loadStores No stocks data in the JSon for the " + ((Traveler)Session["TRAVELER"]).Envelope);
                }
                storeInDB();
            }
            else
            {
                Log.error("loadStores Error in the stocks JSon for the " + ((Traveler)Session["TRAVELER"]).Envelope + ". " + jObject["message"]);
            }

        }

        private void loadLicenseProcess()
        {
            //LINCESEPROCESSDATA
            Log.warning("loadLicenseProcess: Calling the api from  " + ((Traveler)Session["TRAVELER"]).Envelope);
            Newtonsoft.Json.Linq.JObject jObject = callJson(ConfigurationManager.AppSettings["LICENSEPROCESSDATA"]);

            LicenseProcess newLicense = null;
            string companyCode = ((Traveler)Session["TRAVELER"]).CompanyCode;
            string year = ((Traveler)Session["TRAVELER"]).ReportYear;

            if (jObject["result"].ToString() == "Ok")
            {
                //Remove previous licenses for the company and year
                Log.info("loadLicenseProcess: Remove previous licenses for the company(" + companyCode + ") and year(" + year + ")");
                foreach (LicenseProcess oldLicense in db.LicenseProcess.Where(l => l.ODS_code == companyCode && l.Year == year))
                {
                    db.LicenseProcess.Remove(oldLicense);
                }
                //Load the new ones
                if (jObject[companyCode].Count() > 0 && jObject[companyCode][year].Count() > 0)
                {
                    Log.info("loadLicenseProcess: Insert licenses for the company(" + companyCode + ") and year(" + year + ")");
                    foreach (var child in jObject[companyCode][year].Children())
                    {
                        newLicense = new LicenseProcess();
                        newLicense.ODS_code = companyCode;
                        newLicense.Company = companyCode;
                        newLicense.Year = year;
                        newLicense.Substance = (string)child["substance"];
                        newLicense.Member_State = (string)child["member_state"]; //source country 
                        newLicense.Process_name_DG_Clima = (string)child["process_name"];
                        newLicense.PAU_use = (string)child["pau_use"];

                        try
                        {
                            newLicense.Value = (int)child["value"];
                        }
                        catch (Exception ex)
                        {
                            Log.error("loadLicenseProcess: wrong value " + child["value"].ToString() + " for the company(" + companyCode + ") and year(" + year + ")");
                            newLicense.Value = 0;
                        }
                        newLicense.Type = (string)child["type"];

                        db.LicenseProcess.Add(newLicense);
                    }
                }
                else
                {
                    Log.warning("No License Process for " + ((Traveler)Session["TRAVELER"]).Envelope + "and/or year " + year);
                }
                storeInDB();
            }
            else
            {
                Log.error("loadLicenseProcess Error in the stocks JSon for the " + ((Traveler)Session["TRAVELER"]).Envelope + ". " + jObject["message"]);
                //throw new Exception("No licenses loaded: " + ((jObject["message"].ToString()!="null")? jObject["message"].ToString():"No error description"));
            }

        }

        private Newtonsoft.Json.Linq.JObject callJson(string pAction)
        {
            string url = ((Traveler)Session["TRAVELER"]).Envelope + pAction;
            Log.info("callJson: url: " + url);
            return Objects.HTTPCaller.callToSecureGet(url, getGingerSnap(), getBakerSesion());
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




            if (myModel.BlockerCount != 0)
            {
                htmlpathern = htmlpathern.Replace("{blockerdesc}", ((myModel.BlockerCount != 0) ? ConstantsQA.blockerdesc : ""));
                htmlpathern = htmlpathern.Replace("{blockercount}", ConstantsQA.blockerCount.Replace("{count}", myModel.BlockerCount.ToString()));
            }
            else
            {
                htmlpathern = htmlpathern.Replace("{blockerdesc}", "");
                htmlpathern = htmlpathern.Replace("{blockercount}", ConstantsQA.countOk);
            }
            htmlpathern = htmlpathern.Replace("{warningcount}", ((myModel.WarningCount == 0) ? ConstantsQA.countOkWarning : ConstantsQA.warningcount.Replace("{count}", myModel.WarningCount.ToString())));
            htmlpathern = htmlpathern.Replace("{reportID}", myModel.CompanyCode);
            htmlpathern = htmlpathern.Replace("{CompanyName}", myModel.CompanyName);

            //Contact info
            var contactinfo = "";
            foreach (var contact in myModel.ContanctInfo)
            {
                contactinfo += ConstantsQA.contactInfo.Replace("{person}", contact.ContactPerson).Replace("{telephone}", contact.Telephone).Replace("{faxNumber}", contact.FaxNumber).Replace("{contactEmail}", contact.Email);
            }
            htmlpathern = htmlpathern.Replace("{contactInfo}", contactinfo);

            //Report info
            htmlpathern = htmlpathern.Replace("{status}", myModel.Status);
            htmlpathern = htmlpathern.Replace("{selectedRole}", myModel.SelectedRole);
            htmlpathern = htmlpathern.Replace("{year}", myModel.Year);
            htmlpathern = htmlpathern.Replace("{submissionDate}", ((myModel.DateOfSubmission.HasValue) ? myModel.DateOfSubmission.Value.ToShortDateString() : ""));

            //substances
            var substancesAux = "";
            foreach (var record in myModel.Substances)
            {
                substancesAux += ConstantsQA.substanceLine.Replace("{recordCode}", record.Code + ((record.Virgin) ? " (virgin)" : " (non - virgin)"));
            }
            htmlpathern = htmlpathern.Replace("{substances}", substancesAux);

            //errorTableBody:
            var htmlpathernErrorTable11 = "";
            var htmlpathernErrorTable12 = "";
            var htmlpathernErrorTable15 = "";

            if (myModel.Validation.Count() != 0)
            {
                foreach (var group in myModel.Validation.GroupBy(g => g.SectionTitle).OrderBy(g => Int32.Parse(g.Key.Substring(0, g.Key.IndexOf('.')))))
                {
                    if (group.Key != "15. Accounting Framework")
                    {
                        if (group.Key != "12. PauFdst_Emissions")
                        {
                            htmlpathernErrorTable11 += ConstantsQA.errorTableBody1.Replace("{groupKey}", group.Key);
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                foreach (var row2 in row)
                                {
                                    htmlpathernErrorTable11 += ConstantsQA.errorTableBody2New.Replace("{row2Substance}", row2.Substance).Replace("{row2UseType}", row2.UseType);
                                    string color = ConstantsQA.warningColor;
                                    string errLevel = " (Warning)";
                                    if (row2.ErrLevel == "BLOCKER")
                                    {
                                        color = ConstantsQA.blockerColor;
                                        errLevel = " (Blocker)";
                                    }
                                    int qty = 0;
                                    int qty2 = 0;


                                    htmlpathernErrorTable11 += ConstantsQA.tdQuantityFail.Replace("{Color}", color).Replace("{row2Quantity}", getFormatedString(row2.Quantity)).Replace("{row2CorrectQuantity}", getFormatedString(row2.CorrectQuantity));
                                    htmlpathernErrorTable11 += ConstantsQA.tdErrorCode.Replace("{row2ErrCode}", row2.ErrCode + errLevel);
                                    htmlpathernErrorTable11 += ConstantsQA.errorTableBody3Message.Replace("{row2Message}", row2.Message);
                                }
                            }
                            htmlpathernErrorTable11 += ConstantsQA.errorTableBody4;
                        } //end if(group.Key != "12. PauFdst_Emissions")
                        else /////table 12. Feedstock and process agent use within the reporting undertaking/////
                        {
                            htmlpathernErrorTable12 += ConstantsQA.errorTableBody5;
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                foreach (var row2 in row)
                                {
                                    int qty = 0;
                                    int qty2 = 0;
                                    Int32.TryParse(row2.CorrectQuantity, out qty);
                                    Int32.TryParse(row2.CorrectQuantity, out qty2);

                                    htmlpathernErrorTable12 += ConstantsQA.errorTableBody2.Replace("{row2Substance}", row2.Substance).Replace("{row2UseType}", row2.UseType);
                                    if (row2.ErrLevel == "BLOCKER")
                                    {
                                        htmlpathernErrorTable12 += ConstantsQA.errorTableBody3If.Replace("{row2Quantity}", getFormatedString(row2.Quantity)).Replace("{row2CorrectQuantity}", getFormatedString(row2.CorrectQuantity)).Replace("{row2ErrCode}", row2.ErrCode);
                                    }
                                    else
                                    {
                                        htmlpathernErrorTable12 += ConstantsQA.errorTableBody3Else.Replace("{row2Quantity}", getFormatedString(row2.Quantity)).Replace("{row2CorrectQuantity}", getFormatedString(row2.CorrectQuantity)).Replace("{row2ErrCode}", row2.ErrCode);
                                    }
                                    htmlpathernErrorTable12 += ConstantsQA.errorTableBody3Message.Replace("{row2Message}", row2.Message);
                                }
                            }
                            htmlpathernErrorTable12 += ConstantsQA.errorTableBody4.ToString();
                        }
                    }
                    else //////////////////table 15. Accounting Framework//////////////////////
                    {

                        var rowGrouped = group.GroupBy(g => g.ErrCode);
                        string a2 = "";
                        string a4 = "";
                        string a6 = "";
                        string a8 = "";
                        int colspanN = 0;
                        foreach (var row in rowGrouped)
                        {
                            colspanN = row.Count();
                            foreach (var row2 in row)
                            {
                                a2 += ConstantsQA.errorTableBody6TotalQA2.Replace("{row2Substance}", row2.Substance);
                                a4 += ConstantsQA.errorTableBody6TotalQA4.Replace("{row2Quantity}", getFormatedString(row2.Quantity));
                                a6 += ConstantsQA.errorTableBody6TotalQA6.Replace("{row2CorrectQuantity}", getFormatedString(row2.CorrectQuantity));

                                decimal a = decimal.Parse(row2.Quantity) - decimal.Parse(row2.CorrectQuantity);
                                if (row2.ErrLevel == "BLOCKER")
                                {
                                    a8 += ConstantsQA.errorTableBody6TotalQA8If.Replace("{a}", a.ToString("#.##"));
                                }
                                else
                                {
                                    a8 += ConstantsQA.errorTableBody6TotalQA8Else.Replace("{a}", a.ToString("#.##"));
                                }
                            }
                        }
                        htmlpathernErrorTable15 = ConstantsQA.errorTableBody6TotalQA1.Replace("{groupKey}", group.Key).Replace("{colspanTH}", (colspanN + 1).ToString()) + a2;
                        htmlpathernErrorTable15 += ConstantsQA.errorTableBody6TotalQA3 + a4;
                        htmlpathernErrorTable15 += ConstantsQA.errorTableBody6TotalQA5 + a6;
                        htmlpathernErrorTable15 += ConstantsQA.errorTableBody6TotalQA7 + a8;
                        htmlpathernErrorTable15 += ConstantsQA.errorTableBody6TotalQA9;
                        htmlpathernErrorTable15 += ConstantsQA.separator;
                        htmlpathernErrorTable15 += ConstantsQA.commentsSection.Replace("{modelComment}", myModel.Comment);

                    } //end if (group.Key != "15. Accounting Framework")

                } //end foreach
            }
            else
            {
                htmlpathernErrorTable11 += ConstantsQA.errorTableBody6TotalQA10;
            }

            htmlpathern = htmlpathern.Replace("{errorTableBody}", htmlpathernErrorTable11 + htmlpathernErrorTable12 + htmlpathernErrorTable15);


            PdfDocument pdfDocument = new PdfDocument();
            PdfDocument pdf = PdfGenerator.GeneratePdf(htmlpathern, PageSize.A4, 70);
            MemoryStream stream = new MemoryStream();
            pdf.Save(stream, false);
            stream.Position = 0;
            return File(stream, "application/pdf", "Ozone_Depleting_SubstancesQAResult.pdf");
        }

        public ActionResult Save(FormCollection pForm)
        {
            try
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        private string getFormatedString(string pNumber)
        {
            double number;
            if (Double.TryParse(pNumber, out number))
            {
                return number.ToString("#.##");
            }
            else
            {
                return "";
            }
        }

    }
}


