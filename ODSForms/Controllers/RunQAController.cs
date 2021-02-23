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
            
            ODSReporting myReport = db.ODSReporting.Find(pModel.ReportId);
            var statusID = myReport.status;
            pModel.Status = myReport.M_Status.status;
            pModel.SelectedRole = this.GetRoleNames(pModel.ReportId);
            
            Validation validation = myReport.Validation.ToList().Last();
            List<ValidationMessages> records = validation.ValidationMessages.ToList();
            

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
            /*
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
                                foreach (var substance in myModel.Substances)
                                {
                                    var row2 = row.Where(r => r.Substance.ToLower() == (substance.Code + ((substance.Virgin) ? " (Virgin)" : " (non-virgin)")).ToLower()).First();
                                    htmlpathernErrorTable11 += ConstantsQA.errorTableBody2New.Replace("{row2Substance}", row2.Substance).Replace("{row2UseType}", row2.UseType);
                                    string color = ConstantsQA.warningColor;
                                    string errLevel = " (Warning)";
                                    if (row2.ErrLevel == "BLOCKER")
                                    {
                                        color = ConstantsQA.blockerColor;
                                        errLevel = " (Blocker)";
                                    }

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
                                foreach (var substance in myModel.Substances)
                                {
                                    string fullName = (substance.Code + ((substance.Virgin) ? " (virgin)" : " (non - virgin)")).ToLower();
                                    if (row.Select(r => r.Substance.ToLower()).Contains(fullName))
                                    {
                                        var row2 = row.Where(r => r.Substance.ToLower() == fullName).First();
                                        htmlpathernErrorTable12 += ConstantsQA.errorTableBody2.Replace("{row2Substance}", row2.Substance).Replace("{row2UseType}", row2.UseType);
                                        htmlpathernErrorTable12 += ConstantsQA.errorCorrectQuantity.Replace("{Color}", ((row2.ErrLevel == "BLOCKER") ? ConstantsQA.blockerColor : ConstantsQA.warningColor)).Replace("{row2Quantity}", getFormatedString(row2.Quantity) + "(" + getFormatedString(row2.CorrectQuantity) + ")");
                                        htmlpathernErrorTable12 += ConstantsQA.tdErrorCode.Replace("{row2ErrCode}", row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)"));
                                        htmlpathernErrorTable12 += ConstantsQA.errorTableBody3Message.Replace("{row2Message}", row2.Message);
                                    }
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
                        int colspanN = group.GroupBy(g => g.ErrCode).Max().Count() + 1;
                        foreach (var row in rowGrouped)
                        {
                            //colspanN = row.Count();
                            foreach (var substance in myModel.Substances)
                            {
                                string fullName =(substance.Code + ((substance.Virgin) ? " (virgin)" : " (non - virgin)")).ToLower();
                                if (row.Select(r => r.Substance.ToLower()).Contains(fullName)) {
                                    var row2 = row.Where(r => r.Substance.ToLower() == fullName).First();
                                    a2 += ConstantsQA.errorTableBody6TotalQA2.Replace("{row2Substance}", row2.Substance);
                                    a4 += ConstantsQA.errorTableBody6TotalQA4.Replace("{row2Quantity}", getFormatedString(row2.Quantity));
                                    a6 += ConstantsQA.errorTableBody6TotalQA6.Replace("{row2CorrectQuantity}", getFormatedString(row2.CorrectQuantity));
                                    decimal a = decimal.Parse(row2.Quantity) - decimal.Parse(row2.CorrectQuantity);
                                    a8 += ConstantsQA.tdQuantity.Replace("{Color}", ((row2.ErrLevel == "BLOCKER") ? ConstantsQA.blockerColor : ConstantsQA.warningColor)).Replace("{a}", a.ToString("#.##"));
                                }
                            }
                        }
                        htmlpathernErrorTable15 = ConstantsQA.errorTableBody6TotalQA1.Replace("{groupKey}", group.Key).Replace("{colspanTH}", (colspanN).ToString()) + a2;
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
            }*/
            string html = "";
            string section = "";
            string sectionRows = "";
            
            //Result
            section = (myModel.BlockerCount != 0) ? ConstantsQA.blockerdesc : "";
            section += "<ul><li>" + ((myModel.BlockerCount == 0)? ConstantsQA.cteNoBlocks: ConstantsQA.cteBlockFounds.Replace("{BlockerCount}", myModel.BlockerCount.ToString()));
            section += "</li><li>" + ((myModel.WarningCount == 0) ? ConstantsQA.cteNoWarnings : ConstantsQA.cteWarningsFounds.Replace("{WarningCount}", myModel.WarningCount.ToString()));
            section += "</li></ul>";
            htmlpathern = htmlpathern.Replace("{Result}", section);

            //Company
            section = "";
            sectionRows = "";
            sectionRows += ConstantsQA.cteTR +ConstantsQA.cteTD + "ODS Number" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.CompanyCode + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
            sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Company Name" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.CompanyName + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
            sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Company Address" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.CompanyAdress + " " + myModel.CompanyCity + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
            sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}","2") + "&nbsp;" + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
            //Contacts
            //sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}", "2") + "Contacts"  + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
            foreach (var row in myModel.ContanctInfo)
            {
                sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Contact Person" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + row.ContactPerson + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
                sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Phone Number" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + row.Telephone + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
                sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Fax Number" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + row.FaxNumber + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
                sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Email Address" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + row.Email + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
            }
            sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}", "2") + "&nbsp;" + ConstantsQA.cteTDFin  + ConstantsQA.cteTRFin;
            //Report
            sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Report Status" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.Status + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
            sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Report Activities" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.SelectedRole + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
            sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Transaction Year" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.Year + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
            sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Date of submision" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + ((myModel.DateOfSubmission.HasValue) ? myModel.DateOfSubmission.Value.ToShortDateString() : "") + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
            section = ConstantsQA.cteTable + ConstantsQA.cteHeadReport + ConstantsQA.cteTBody + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
            htmlpathern = htmlpathern.Replace("{TableReport}", section);

            //Substances
            section = "";
            sectionRows = "";
            foreach (var record in myModel.Substances)
            {
                sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + record.Code + ((record.Virgin) ? " (virgin)" : " (non-virgin)") + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
            }
            section = ConstantsQA.cteTable + ConstantsQA.cteHeadSubstances + ConstantsQA.cteTBody + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
            htmlpathern = htmlpathern.Replace("{TableSubstance}", section);

            //blocker & warnings
            section = "";
            sectionRows = "";
            foreach (var group in myModel.Validation.GroupBy(g => g.SectionTitle).OrderBy(g => Int32.Parse(g.Key.Substring(0, g.Key.IndexOf('.')))))
            {
                section = "";
                sectionRows = "";
                switch (group.Key.Split('.')[0])
                {
                    case "7":
                        foreach(var row in group.GroupBy(g => g.ErrCode)){
                            foreach (var row2 in row) {
                                var correctQuantity = row2.CorrectQuantity.Equals("-1.00000") ? "0" : row2.CorrectQuantity.Split('.')[0];
                                var quantity = row2.Quantity.Equals("-1.00000") ? "0" : row2.Quantity.Split('.')[0];
                                sectionRows += ConstantsQA.cteTR;
                                sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + " (" + correctQuantity +")"+ ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.SourceCountry+ ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.CustomsProcedure+ ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER")? " (Blocker)":" (Warning)") + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTRFin;
                            }
                        }
                        section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "7").Replace("{groupKey}", group.Key) + ConstantsQA.cteTBody + ConstantsQA.cteColsT7 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
                        break;
                    case "8":
                        foreach (var row in group.GroupBy(g => g.ErrCode))
                        {
                            foreach (var row2 in row)
                            {
                                var correctQuantity = row2.CorrectQuantity.Equals("-1.00000") ? "0" : row2.CorrectQuantity;
                                var quantity = row2.Quantity.Equals("-1.00000") ? "0" : row2.Quantity;
                                var correctQuantityInt = correctQuantity.Split('.')[0];
                                var quantityInt = quantity.Split('.')[0];

                                sectionRows += ConstantsQA.cteTR;
                                sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantityInt + "(" + correctQuantityInt + ")" + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.Comment + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTRFin;
                            }
                        }
                        section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "6").Replace("{groupKey}", group.Key) + ConstantsQA.cteTBody + ConstantsQA.cteColsT8 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
                        break;
                    case "9":
                        foreach (var row in group.GroupBy(g => g.ErrCode))
                        {
                            foreach (var row2 in row)
                            {
                                var correctQuantity = "";
                                var quantity = "";

                                correctQuantity = ((row2.CorrectQuantity.StartsWith("-")) ? "0" : row2.CorrectQuantity).Split('.')[0];
                                quantity = ((row2.CorrectQuantity.StartsWith("-")) ? "0" : row2.CorrectQuantity).Split('.')[0];
                                sectionRows += ConstantsQA.cteTR;
                                sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
                                if (row2.ErrCode.Equals("090801") || row2.ErrCode.Equals("090802"))
                                {
                                    sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
                                }
                                else
                                {
                                    sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + correctQuantity + " (" + quantity + ")" + ConstantsQA.cteTDFin;
                                }
                                sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTRFin;
                            }
                        }
                        section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "5").Replace("{groupKey}", group.Key) + ConstantsQA.cteTBody + ConstantsQA.cteColsT9 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
                        break;
                    case "11":
                        foreach (var row in group.GroupBy(g => g.ErrCode))
                        {
                            foreach (var row2 in row)
                            {
                                var correctQuantity = row2.CorrectQuantity.Equals("-1.00000") ? "0" : row2.CorrectQuantity.Split('.')[0];
                                var quantity = row2.Quantity.Equals("-1.00000") ? "0" : row2.Quantity.Split('.')[0];
                                sectionRows += ConstantsQA.cteTR;
                                sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.DestinationCountry + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTRFin;
                            }
                        }
                        section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "6").Replace("{groupKey}", group.Key) + ConstantsQA.cteTBody + ConstantsQA.cteColsT11 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
                        break;
                    case "12":
                        foreach (var row in group.GroupBy(g => g.ErrCode))
                        {
                            foreach (var row2 in row)
                            {
                                var correctQuantity = row2.CorrectQuantity.Equals("-1.00000") ? "0" : row2.CorrectQuantity.Split('.')[0];
                                var quantity = row2.Quantity.Equals("-1.00000") ? "0" : row2.Quantity.Split('.')[0];
                                sectionRows += ConstantsQA.cteTR;
                                if (row2.ErrCode.Equals("001201") || row2.ErrCode.Equals("001202")) {
                                    sectionRows += ConstantsQA.cteTD + "None" + ConstantsQA.cteTDFin;
                                    sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
                                    sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + ">No quantity" + ConstantsQA.cteTDFin;
                                }
                                else {
                                    sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
                                    sectionRows += ConstantsQA.cteTD + myModel.clearDescription(row2.UseType.Trim()) + "<br/>" + row2.T12processComment + ConstantsQA.cteTDFin;
                                }
                                if (row2.ErrCode.Equals("001203") || row2.ErrCode.Equals("001204")) {
                                    if (row2.Table12Section.Equals("121"))
                                    {
                                        sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + "Make-up: " + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
                                    }
                                    else {
                                        sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + "Emissions: " + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
                                    }
                                }
                                else if (row2.ErrCode.Equals("001205") || row2.ErrCode.Equals("001206")) {
                                    sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + "No quantity" + ConstantsQA.cteTDFin;
                                }
                                else if (row2.ErrCode.Equals("001207") || row2.ErrCode.Equals("001208")) {
                                    sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + "Make-up =" + correctQuantity + "; Emissions =" + quantity + ConstantsQA.cteTDFin;
                                }
                                    
                                sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTRFin;
                            }
                        }
                        sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "<b>Comments: </b>" + group.FirstOrDefault().Comment + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
                        section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "5").Replace("{groupKey}", group.Key) + ConstantsQA.cteTBody + ConstantsQA.cteColsT12 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
                        break;
                    case "15":
                        int colspanN = group.GroupBy(g => g.ErrCode).Max().Count();
                        foreach (var row in group.GroupBy(g => g.ErrCode))
                        {
                            string rowCabecera = "";
                            string rowSumA = "";
                            string rowSumB = "";
                            string rowTotal = "";
                            string rowError = "";

                            foreach (var substance in myModel.Substances)
                            {
                                //string sectionRowsTitle = "";
                                string fullName = (substance.Code + ((substance.Virgin) ? " (virgin)" : " (non - virgin)")).ToLower();
                                if (row.Select(r => r.Substance.ToLower()).Contains(fullName))
                                {
                                    var row2 = row.Where(r => r.Substance.ToLower() == fullName).First();
                                    rowCabecera += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
                                    rowSumA += ConstantsQA.cteTD + row2.Quantity.Split('.')[0] + ConstantsQA.cteTDFin;
                                    rowSumB += ConstantsQA.cteTD + row2.CorrectQuantity.Split('.')[0] + ConstantsQA.cteTDFin;
                                    rowTotal += ConstantsQA.cteTD + (decimal.Parse(row2.Quantity) - decimal.Parse(row2.CorrectQuantity)).ToString().Split('.')[0] + ConstantsQA.cteTDFin;
                                    rowError += ConstantsQA.cteTD + row2.ErrCode + " (" + row2.ErrLevel.ToLower() +")" + ConstantsQA.cteTDFin;
                                }
                            }

                            rowCabecera = ConstantsQA.cteTR + ConstantsQA.cte15CabTD + rowCabecera + ConstantsQA.cteTRFin;
                            rowSumA =  ConstantsQA.cteTR + ConstantsQA.cte15CabATD + rowSumA + ConstantsQA.cteTRFin;
                            rowSumB =  ConstantsQA.cteTR + ConstantsQA.cte15CabBTD + rowSumB + ConstantsQA.cteTRFin;
                            rowTotal = ConstantsQA.cteTR + ConstantsQA.cte15CabTotalTD + rowTotal + ConstantsQA.cteTRFin;
                            rowError = ConstantsQA.cteTR + ConstantsQA.cte15CabErrorTD + rowError + ConstantsQA.cteTRFin;
                            string rowErrorM = ConstantsQA.cteT15ErrorMessage + ((row.FirstOrDefault().ErrLevel == "BLOCKER") ? " " + ConstantsQA.cteT15ErrorMessageExtend: "");
                            rowErrorM =ConstantsQA.cteTR + ConstantsQA.cteTD + ConstantsQA.cteTDFin + ConstantsQA.cteTDSpan.Replace("{Span}", colspanN.ToString()) + rowErrorM + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
                            string rowComment = ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}", (colspanN + 1).ToString()) + "Comments" + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
                            rowComment += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}", (colspanN+1).ToString()) + myModel.Comment + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
                            sectionRows = rowCabecera + rowSumA + rowSumB + rowTotal + rowError + rowErrorM + rowComment;
                        }
                        section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", (colspanN+1).ToString()).Replace("{groupKey}", group.Key) + ConstantsQA.cteTBody + ConstantsQA.cteColsT15 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
                        break;
                    default:
                        foreach (var row in group.GroupBy(g => g.ErrCode))
                        {
                            foreach (var row2 in row)
                            {
                                var correctQuantity = row2.CorrectQuantity.Equals("-1.00000") ? "0" : row2.CorrectQuantity.Split('.')[0];
                                var quantity = row2.Quantity.Equals("-1.00000") ? "0" : row2.Quantity.Split('.')[0];
                                sectionRows += ConstantsQA.cteTR;
                                sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
                                sectionRows += ConstantsQA.cteTRFin;
                            }
                        }
                        section = ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "5").Replace("{groupKey}", group.Key) + ConstantsQA.cteTBody + ConstantsQA.cteColsCommon + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
                        break;
                }
                html += section;
            }


            htmlpathern = htmlpathern.Replace("{errorTableBody}", html);
            // htmlpathern = htmlpathern.Replace("{errorTableBody}", htmlpathernErrorTable11 + htmlpathernErrorTable12 + htmlpathernErrorTable15);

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


