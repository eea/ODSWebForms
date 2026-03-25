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
using System.Data;
using System.Reflection;
using Microsoft.Reporting.WebForms;
using System.Web.UI.WebControls;
using Newtonsoft.Json.Linq; //test multi-year licences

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
            pModel.CodStatus = myReport.status;
            pModel.SelectedRole = this.GetRoleNames(pModel.ReportId);
            
            Validation validation = myReport.Validation.ToList().Last();
            List<ValidationMessages> records = validation.ValidationMessages.ToList();

            //Lists for Report Viewer
            List<SubstanceLazy> listReport2 = new List<SubstanceLazy>();
            List<ValidationLazy> listReport3 = new List<ValidationLazy>();
            List<ValidationLazy> listReport6 = new List<ValidationLazy>();
            List<ValidationLazy> listReport7 = new List<ValidationLazy>();
            List<ValidationLazy> listReport8 = new List<ValidationLazy>();
            List<ValidationLazy> listReport9 = new List<ValidationLazy>();
            List<ValidationLazy> listReport10 = new List<ValidationLazy>();
            List<ValidationLazy> listReport11 = new List<ValidationLazy>();
            List<ValidationLazy> listReport12 = new List<ValidationLazy>();
            List<ValidationLazy> listReport14 = new List<ValidationLazy>();
            List<QAResultTable> listResultReport = new List<QAResultTable>();
            List<Table15Row> listReport15 = new List<Table15Row>();
            List<Table15Row> listReport16 = new List<Table15Row>();
            List<ValidationLazy> commentsFinish = new List<ValidationLazy>();

            //Get all the records for this table (idSection)
            pModel.Comment = (myReport.comments == null) ? "no comment" : myReport.comments;
            pModel.BlockerCount = records.Where(vm => vm.errorLevel == "BLOCKER").Count(); 
            pModel.WarningCount = records.Where(vm => vm.errorLevel == "WARNING").Count();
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
                    var sectionOrder = 0;
                    var useType = "";
                    var sourceCountry = "";
                    var customsProcedure = "";
                    var destinationCountry = "";
                    var containment = "";
                    var alternatives = "";
                    var table12section = "";
                    var t12processComment = "";
                    var subject = "";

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
                        sectionOrder = db.ReportSections.Where(rs => rs.num == record.idSection).FirstOrDefault().orderInReport.Value;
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
                        subject = record.subject;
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
						customsProcedure = record.customsProcedure;										   
                        destinationCountry = record.destinationCountry;
                        useType = db.UseTypes.Where(rs => rs.id == record.idUsetype).FirstOrDefault().usetype;
                        subject = record.subject;
                    }
                    else if (record.idSection == 121)
                    {
                        useType = db.Process.Where(p => p.id == record.idUsetype).FirstOrDefault().description;
                        containment = db.ProcessByQyt.Where(pbq => pbq.idODSReporting == pModel.ReportId && pbq.idProcessCode == record.idUsetype).FirstOrDefault().containment;
                        alternatives = db.ProcessByQyt.Where(pbq => pbq.idODSReporting == pModel.ReportId && pbq.idProcessCode == record.idUsetype).FirstOrDefault().alternatives;
                        table12section = record.sectionInRunQA.ToString();
                        comment = db.ODSReporting.Where(odsr => odsr.idODSReporting == pModel.ReportId).FirstOrDefault().PauFdstcomments;

                        if (record.errCode != "001203" && record.errCode != "001204" /*&& record.errCode != "001205"*/)
                        {
                            t12processComment = "Comment:\n" + db.ProcessByQyt
                                .Where(pbq => pbq.idODSReporting == pModel.ReportId && pbq.id == record.table12section)
                                .FirstOrDefault().comment;

                            t12processComment += ((t12processComment != "") ? "\n" : "") + "Containment:\n" + db.ProcessByQyt
                                .Where(pbq => pbq.idODSReporting == pModel.ReportId && pbq.id == record.table12section)
                                .FirstOrDefault().containment;

                            t12processComment += ((t12processComment != "") ? "\n" : "") + "Alternatives:\n" + db.ProcessByQyt
                                .Where(pbq => pbq.idODSReporting == pModel.ReportId && pbq.id == record.table12section)
                                .FirstOrDefault().alternatives;

                        }
                        else
                        {
                            t12processComment += ((t12processComment != "") ? "\n" : "") + "Containment:\n" + db.ProcessByQyt
                                .Where(pbq => pbq.idODSReporting == pModel.ReportId && pbq.id == record.table12section)
                                .FirstOrDefault().containment;

                            t12processComment += ((t12processComment != "") ? "\n" : "") + "Alternatives:\n" + db.ProcessByQyt
                                .Where(pbq => pbq.idODSReporting == pModel.ReportId && pbq.id == record.table12section)
                                .FirstOrDefault().alternatives;
                        }
                    }
                    else
                    {
                        useType = db.UseTypes.Where(rs => rs.id == record.idUsetype).FirstOrDefault().usetype;
                    }

                    if (record.errCode.Equals("000801") || record.errCode.Equals("000802") || record.errCode.Equals("000807") || record.errCode.Equals("000808") || record.errCode.Equals("000809") || record.errCode.Equals("000810"))
                    {
                        var idSectionTable8 = db.ReportSections.Where(num => num.num == ODSForms.Objects.Constants.cteNumSectionForTable8).FirstOrDefault().id;
                        var commentTable8 = db.ReportSubstances.Where(rs => rs.idODSReporting == pModel.ReportId && rs.idSubstance == record.idSubstance && rs.useType == record.idUsetype && rs.idSection == idSectionTable8).FirstOrDefault();
                        comment = commentTable8 == null ? String.Empty : commentTable8.comment;
                    }

                    
                    /*if (record.errCode.Equals("000007") || record.errCode.Equals("000008"))
                    {
                        
                        string commentFinish = db.ODSReporting.Where(rs => rs.idODSReporting == pModel.ReportId).FirstOrDefault().comments;
                        if ((!string.IsNullOrEmpty(commentFinish)))
                        {
                            comment = commentFinish;
                        }

                    }*/

                    if (record.idSection == 14 && (record.errCode.Equals("001402") || record.errCode.Equals("001403") || record.errCode.Equals("001404") || record.errCode.Equals("001407") || record.errCode.Equals("001405") || record.errCode.Equals("001406")))
                    {
                        //customsProcedure = record.customsProcedure;
                        //destinationCountry = record.destinationCountry;
                        useType = db.DestructionTechs.Where(rs => rs.id == record.idUsetype).FirstOrDefault().desc;
                        subject = record.subject;
                    }

                    Objects.ValidationLazy row = new Objects.ValidationLazy
                    {
                        ErrLevel = record.errorLevel,
                        ErrCode = record.errCode,
                        Substance = substance == "Complex and inconsistent mixture of fluorinated hydrocarbons (non-virgin)" ? "Complex and inconsistent mixture containing ODS (non-virgin)" : substance,
                        SectionTitle = sectionTitle,
                        Message = record.message,
                        Quantity = record.value.Equals(null) ? "0" : record.value.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        CorrectQuantity = record.correctValue.Equals(null) ? "0" : record.correctValue.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        UseType = useType,
                        Comment = comment,
                        Num = record.idSection.ToString(),
                        SourceCountry = sourceCountry,
                        DestinationCountry = destinationCountry,
                        CustomsProcedure = customsProcedure,
                        Containment = containment,
                        Table12Section = table12section,
                        T12processComment = t12processComment,
                        OrderInReport = sectionOrder,
                        Subject = subject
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
            
            var myModel = new Models.RunQAFormModel();
            myModel = pModel;
            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
            myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            myModel.Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances;

            // CompanyInfo table data load
            UsesCompanyLazy companyDataForReport = new UsesCompanyLazy 
            {
                CompanyCountryCode = myModel.CompanyCode,
                CompanyName = myModel.CompanyName,
                CompanyAddress = myModel.CompanyAdress + " " + myModel.CompanyCity,
                CompanyCountry = myModel.SelectedRole, //provisionally before class creation
                CompanyId = Int32.Parse(myModel.Year) //provisionally before class creation
            };
            List<UsesCompanyLazy> companyDataForReportList = new List<UsesCompanyLazy>();
            companyDataForReportList.Add(companyDataForReport);

            // All tables data load for Report VIewer
            if (myModel.Substances.Count > 0) 
            {
                foreach (SubstanceLazy substance in myModel.Substances)//table 2 list
                {
                    Objects.SubstanceLazy substanceToReport = new Objects.SubstanceLazy
                    {
                        Code = substance.Code == "Complex and inconsistent mixture of fluorinated hydrocarbons" ? "Complex and inconsistent mixture containing ODS" : substance.Code,
                        Id = substance.Id,
                        Virgin = substance.Virgin
                    };
                    if (substance.Virgin)
                    {
                        substanceToReport.Code = substanceToReport.Code + " (Virgin)";
                    }
                    else
                    {
                        substanceToReport.Code = substanceToReport.Code + " (non-virgin)";
                    }
                    listReport2.Add(substanceToReport);
                }
                Objects.ValidationLazy rowReport = new Objects.ValidationLazy();
                
                foreach (var group in myModel.Validation.GroupBy(c => new { c.OrderInReport, c.SectionTitle }).OrderBy(o => o.Key.OrderInReport))//table 15 list
                {
                    bool providedCommentaries = false;
                    switch (group.Key.OrderInReport)
                    {
                        case 3:
                            string commentTable3 = db.ODSReporting.Where(rs => rs.idODSReporting == pModel.ReportId).FirstOrDefault().Table3Comments;
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                foreach (var row2 in row)
                                {
                                    //var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : ((int)(Decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                    var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
                                    var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
                                    var quantityNoDec = (int)(Decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) / 1);
                                    rowReport = new Objects.ValidationLazy();
                                    rowReport.Substance = row2.Substance;
                                    rowReport.UseType = row2.UseType;
                                    //rowReport.Quantity = quantity;
                                    rowReport.ErrCode = row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)");
                                    rowReport.Message = row2.Message;
                                    if (row2.UseType == "emissions linked to production")
                                    {
                                        //rowReport.Quantity = quantity;
                                        rowReport.Quantity = decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture).ToString("G29", System.Globalization.CultureInfo.InvariantCulture);
                                    }
                                    else
                                    {
                                        rowReport.Quantity = quantityNoDec.ToString(System.Globalization.CultureInfo.InvariantCulture);
                                    }
                                    if (row2.UseType.Contains("Other"))
                                    {
                                        rowReport.UseType = rowReport.UseType.Replace("(specify in comments field)", "") + ": " + row2.Subject;
                                    }
                                    if ((row2.ErrCode.Equals("000303") ||row2.ErrCode.Equals("000304") || row2.ErrCode.Equals("000305") || row2.ErrCode.Equals("000306")) && (commentTable3 == null || commentTable3 == ""))
                                    {
                                        providedCommentaries = true;
                                    }

                                    if (!providedCommentaries && (row2.ErrCode.Equals("000305") || row2.ErrCode.Equals("000306")))
                                    {
                                        rowReport.Containment = commentTable3;
                                    }
                                    if (providedCommentaries)
                                    {
                                        rowReport.Containment = "There is a lack of information which requires a justification in the Comments field of Table 3.";
                                    }
                                    listReport3.Add(rowReport);
                                }
                            }
                            break;
                        case 6:
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                foreach (var row2 in row)
                                {
                                    rowReport = new Objects.ValidationLazy();
                                    var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
                                    var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
                                    var quantityNoDec = (int)(Decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) / 1);
                                    rowReport.Substance = row2.Substance;
                                    rowReport.UseType = row2.UseType;
                                    if ((row2.ErrCode.Equals("000604")))
                                    {
                                        if (row2.UseType == "lab use")
                                        {
                                            rowReport.Quantity = quantity;
                                        }
                                        else
                                        {
                                            rowReport.Quantity = quantityNoDec.ToString(System.Globalization.CultureInfo.InvariantCulture);
                                        }
                                    }
                                    else
                                    {
                                        if (row2.UseType == "lab use")
                                        {
                                            rowReport.Quantity = quantity + " (" + correctQuantity + ")";
                                        }
                                        else
                                        {
                                            rowReport.Quantity = (int)(Decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) / 1) + " (" + (int)(Decimal.Parse(correctQuantity, System.Globalization.CultureInfo.InvariantCulture) / 1) + ")";
                                        }
                                    }
                                    rowReport.ErrCode = row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)");
                                    rowReport.Message = row2.Message;
                                    listReport6.Add(rowReport);
                                }
                            }
                            break;
                        case 7:
                            string commentTable7 = db.ODSReporting.Where(rs => rs.idODSReporting == pModel.ReportId).FirstOrDefault().table7Comments;
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                foreach (var row2 in row)
                                {
                                    rowReport = new Objects.ValidationLazy();
                                    var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
                                    var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
                                    rowReport.Substance = row2.Substance;
                                    rowReport.UseType = row2.UseType;
                                    if (row2.UseType == "laboratory uses")
                                    {
                                        rowReport.Quantity = quantity + " (" + correctQuantity + ")";
                                    }
                                    else
                                    {
                                        if (row2.UseType == "other")
                                        {
                                            rowReport.Subject = row2.Subject;
                                        }
                                        rowReport.Quantity = (int)(Decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) / 1) + " (" + (int)(Decimal.Parse(correctQuantity, System.Globalization.CultureInfo.InvariantCulture) / 1) + ")";
                                    }
                                    rowReport.SourceCountry = row2.SourceCountry;
                                    rowReport.CustomsProcedure = row2.CustomsProcedure;
                                    rowReport.ErrCode = row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)");
                                    rowReport.Message = row2.Message;
                                    if ((row2.ErrCode.Equals("000702") || row2.ErrCode.Equals("000703")) && (commentTable7 == null || commentTable7 == ""))
                                    {
                                        providedCommentaries = true;
                                    }

                                    if (!providedCommentaries && row2.ErrCode.Equals("000703"))
                                    {
                                        rowReport.Containment = commentTable7;
                                    }

                                    if (providedCommentaries)
                                    {
                                        rowReport.Containment = "There is a lack of information which requires a justification in the Comments field of Table 7.";
                                    }
                                    if (row2.ErrCode.Equals("000704") || row2.ErrCode.Equals("000705") || row2.ErrCode.Equals("000706") || row2.ErrCode.Equals("000707") || row2.ErrCode.Equals("000708"))
                                    {
                                        rowReport.Substance = rowReport.Substance
                                        .Replace("(Virgin)", "")
                                        .Replace("(non-virgin)", "")
                                        .Trim();
                                    }
                                    if (row2.ErrCode.Equals("000708"))
                                    { // For certex data we dont have a correct value
                                        rowReport.Quantity = ((int)(Decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                    }
                                    listReport7.Add(rowReport);
                                }
                            }
                            break;
                        case 8:
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                foreach (var row2 in row)
                                {
                                    rowReport = new Objects.ValidationLazy();
                                    var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
                                    var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
                                    var correctQuantityInt = (int)(Decimal.Parse(correctQuantity, System.Globalization.CultureInfo.InvariantCulture) / 1);
                                    var quantityInt = (int)(Decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) / 1);

                                    rowReport.Substance =  row2.Substance;
                                    rowReport.UseType = row2.UseType;
                                    rowReport.Quantity = quantityInt + " (" + correctQuantityInt + ")";
                                    rowReport.ErrCode = row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)");
                                    rowReport.Message = row2.Message;

                                    if (row2.ErrCode.Equals("000808") || row2.ErrCode.Equals("000807") || row2.ErrCode.Equals("000809") || row2.ErrCode.Equals("000810"))
                                    {
                                        rowReport.Quantity = "No quantity";
                                    }

                                    if ((row2.ErrCode == "000805" /*|| row2.ErrCode == "000806"*/))
                                    {
                                        if (myModel.Comment == null || myModel.Comment == "")
                                        {
                                            providedCommentaries = true;
                                        }
                                    }
                                    else if ((row2.ErrCode == "000801" || row2.ErrCode == "000802"))
                                    {
                                        if (myModel.Comment == null || myModel.Comment == "")
                                        {
                                            providedCommentaries = true;
                                        }
                                        rowReport.Comment = row2.Comment;
                                    }
                                    else if ((row2.ErrCode == "000807" || row2.ErrCode == "000808" || row2.ErrCode == "000809"))
                                    {
                                        if (myModel.Comment == null || myModel.Comment == "")
                                        {
                                            providedCommentaries = false;
                                        }
                                        rowReport.Comment = row2.Comment;
                                    }
                                    else
                                    {
                                        rowReport.Comment = row2.Comment;
                                    }
                                    listReport8.Add(rowReport);
                                }
                                
                            }
                            /*if (providedCommentaries)
                            {
                                rowReport.Containment = Resources.Resource.prqa_checkFinalCommentaries;
                            }*/
                            break;
                        case 9:
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                foreach (var row2 in row)
                                {
                                    rowReport = new Objects.ValidationLazy();
                                    var correctQuantity = "";
                                    var quantity = "";

                                    correctQuantity = (row2.CorrectQuantity.StartsWith("-")) ? "0" : ((int)(Decimal.Parse(row2.CorrectQuantity, System.Globalization.CultureInfo.InvariantCulture) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                    quantity = (row2.Quantity.StartsWith("-")) ? "0" : ((int)(Decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                    rowReport.Substance = row2.Substance;
                                    rowReport.UseType = row2.UseType;
                                    rowReport.Quantity = quantity + " (" + correctQuantity + ")";
                                    rowReport.ErrCode = row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)");
                                    rowReport.Message = row2.Message;
                                    listReport9.Add(rowReport);
                                }
                            }
                            break;
                        case 10:
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                foreach (var row2 in row)
                                {
                                    rowReport = new Objects.ValidationLazy();
                                    var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
                                    var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
                                    rowReport.Substance = row2.Substance;
                                    rowReport.UseType = row2.UseType;
                                    if ((row2.ErrCode.Equals("001004")))
                                    {
                                        if (row2.UseType == "lab use")
                                        {
                                            rowReport.Quantity = quantity;
                                        }
                                        else
                                        {
                                            rowReport.Quantity = ((int)(Decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                        }
                                    }
                                    else
                                    {
                                        if (row2.UseType == "lab use")
                                        {
                                            rowReport.Quantity = quantity + " (" + correctQuantity + ")";
                                        }
                                        else
                                        {
                                            rowReport.Quantity = (int)(Decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) / 1) + " (" + (int)(Decimal.Parse(correctQuantity, System.Globalization.CultureInfo.InvariantCulture) / 1) + ")";
                                        }
                                    }
                                    rowReport.ErrCode = row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)");
                                    rowReport.Message = row2.Message;
                                    listReport10.Add(rowReport);
                                }
                            }
                            break;
                        case 11:
                            string commentTable11 = db.ODSReporting.Where(rs => rs.idODSReporting == pModel.ReportId).FirstOrDefault().table11Comments;
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                foreach (var row2 in row)
                                {
                                    rowReport = new Objects.ValidationLazy();
                                    var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
                                    var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
                                    rowReport.Substance = row2.Substance;
                                    rowReport.UseType = row2.UseType;
                                    if (row2.UseType == "laboratory uses")
                                    {
                                        rowReport.Quantity = quantity + " (" + correctQuantity + ")";
                                    }
                                    else
                                    {
                                        if (row2.UseType == "other")
                                        {
                                            rowReport.Subject = row2.Subject;
                                        }
                                        rowReport.Quantity = ((int)(Decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture) + " (" + ((int)(Decimal.Parse(correctQuantity, System.Globalization.CultureInfo.InvariantCulture) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture) + ")";
                                    }
                                    rowReport.DestinationCountry = row2.DestinationCountry;
                                    rowReport.CustomsProcedure = row2.CustomsProcedure;
                                    rowReport.ErrCode = row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)");
                                    rowReport.Message =row2.Message;
                                    if ((row2.ErrCode.Equals("001102") || row2.ErrCode.Equals("001103")) && (commentTable11 == null || commentTable11 == ""))
                                    {
                                        providedCommentaries = true;
                                    }

                                    if (!providedCommentaries && row2.ErrCode.Equals("001103"))
                                    {
                                        rowReport.Containment = commentTable11;//Resources.Resource.prqa_checkFinalCommentaries;
                                    }

                                    if (providedCommentaries)
                                    {
                                        rowReport.Containment = "There is a lack of information which requires a justification in the Comments field of Table 11.";
                                    }
                                    if (row2.ErrCode.Equals("001104") || row2.ErrCode.Equals("001105") || row2.ErrCode.Equals("001106") || row2.ErrCode.Equals("001107") || row2.ErrCode.Equals("001108")) {
                                        rowReport.Substance = rowReport.Substance
                                        .Replace("(Virgin)", "")
                                        .Replace("(non-virgin)", "")
                                        .Trim();
                                    }
                                    if (row2.ErrCode.Equals("001108")) { // For certex data we dont have a correct value
                                        rowReport.Quantity = ((int)(Decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                    }
                                    listReport11.Add(rowReport);
                                }
                            }
                            break;
                        case 12:
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                foreach (var row2 in row)
                                {
                                    Objects.ValidationLazy substanceToReport12 = new Objects.ValidationLazy();
                                    var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : ((int)(Decimal.Parse(row2.CorrectQuantity, System.Globalization.CultureInfo.InvariantCulture) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                    var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : ((int)(Decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                    if (row2.ErrCode.Equals("001201") || row2.ErrCode.Equals("001202"))
                                    {
                                        substanceToReport12.ErrCode = "None";
                                        substanceToReport12.UseType = row2.UseType;
                                        substanceToReport12.Quantity = "No quantity";
                                    }
                                    else
                                    {
                                        substanceToReport12.Substance = row2.Substance;
                                        substanceToReport12.T12processComment = myModel.clearDescription(row2.UseType.Trim()) + ": \n" + row2.T12processComment;
                                    }
                                    if (row2.ErrCode.Equals("001203") || row2.ErrCode.Equals("001204"))
                                    {
                                        if (row2.Table12Section.Equals("121"))
                                        {
                                            substanceToReport12.Quantity = "Emissions: " + quantity + " (" + correctQuantity + ")"; //Make-up
                                        }
                                        else
                                        {
                                            substanceToReport12.Quantity = "Make-up: " + quantity + " (" + correctQuantity + ")"; //Emissions
                                        }
                                    }
                                    else if (row2.ErrCode.Equals("001205") || row2.ErrCode.Equals("001206"))
                                    {
                                        substanceToReport12.Quantity = "No quantity";
                                    }
                                    else if (row2.ErrCode.Equals("001207") || row2.ErrCode.Equals("001208"))
                                    {
                                        substanceToReport12.Quantity = "Make-up =" + correctQuantity + "; Emissions =" + quantity;
                                    }

                                    substanceToReport12.ErrCode = row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)");
                                    substanceToReport12.Message = row2.Message;
                                    substanceToReport12.Comment = ((group.FirstOrDefault().Comment != "") ? "Comments: " + group.FirstOrDefault().Comment: "");
                                    listReport12.Add(substanceToReport12);
                                }
                            }
                            break;
                        case 14:
                            string commentTable14 = db.ODSReporting.Where(rs => rs.idODSReporting == pModel.ReportId).FirstOrDefault().Table14Comments;
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                foreach (var row2 in row)
                                {
                                    //var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : ((int)(Decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                    var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
                                    var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
                                    var quantityNoDec = (int)(Decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture) / 1);
                                    rowReport = new Objects.ValidationLazy();
                                    rowReport.Substance = row2.Substance;
                                    rowReport.UseType = row2.UseType;
                                    //rowReport.Quantity = quantity;
                                    rowReport.ErrCode = row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)");
                                    rowReport.Message = row2.Message;
                                    rowReport.Quantity = row2.ErrCode.Equals("001405") || row2.ErrCode.Equals("001406") ? quantity : quantityNoDec.ToString(System.Globalization.CultureInfo.InvariantCulture);
                                    if (row2.UseType.Contains("Other"))
                                    {
                                        rowReport.UseType = rowReport.UseType.Replace("(specify in comments field)", "") + ": " + row2.Subject;
                                    }
                                    if ((row2.ErrCode.Equals("001403") || row2.ErrCode.Equals("001402") || row2.ErrCode.Equals("001404") || row2.ErrCode.Equals("001405")) && (commentTable14 == null || commentTable14 == ""))
                                    {
                                        providedCommentaries = true;
                                    }

                                    if (!providedCommentaries && (row2.ErrCode.Equals("001402") || row2.ErrCode.Equals("001406") || row2.ErrCode.Equals("001407")))
                                    {
                                        rowReport.Containment = commentTable14;
                                    }
                                    if (providedCommentaries)
                                    {
                                        rowReport.Containment = "There is a lack of information which requires a justification in the Comments field of Table 14.";
                                    }
                                    listReport14.Add(rowReport);
                                }
                            }
                            break;
                        case 15:
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                Objects.Table15Row substanceToReport15 = new Objects.Table15Row();
                                substanceToReport15.SectionTitle = group.Key.SectionTitle;
                                foreach (var substance in myModel.Substances)
                                {
                                    substanceToReport15 = new Objects.Table15Row();
                                    string substanceCode = substance.Code == "Complex and inconsistent mixture of fluorinated hydrocarbons" ? "Complex and inconsistent mixture containing ODS" : substance.Code;
                                    string fullName = (substanceCode + ((substance.Virgin) ? " (virgin)" : " (non - virgin)"));
                                    if (row.Select(r => r.Substance.ToLower().Replace(" ", "")).Contains(fullName.ToLower().Replace(" ", "")))
                                    {
                                        var row2 = row.Where(r => r.Substance.ToLower().Replace(" ", "") == fullName.ToLower().Replace(" ", "")).First();
                                        substanceToReport15.Code = fullName;
                                        substanceToReport15.SumA += ((int)(Decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture) / 1));
                                        substanceToReport15.SumB += ((int)(Decimal.Parse(row2.CorrectQuantity, System.Globalization.CultureInfo.InvariantCulture) / 1));
                                        substanceToReport15.Total += ((int)((decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture) - decimal.Parse(row2.CorrectQuantity, System.Globalization.CultureInfo.InvariantCulture)) / 1));
                                        substanceToReport15.ErrorCode += row2.ErrCode + " (" + row2.ErrLevel.ToLower() + ")";
                                        substanceToReport15.ErrorMessage = row2.Message;
                                    }
                                    /*string rowErrorM = ConstantsQA.cteT15ErrorMessage + ((row.FirstOrDefault().ErrLevel == "blocker") ? " " + ConstantsQA.cteT15ErrorMessageExtend : "");
                                    substanceToReport15.ErrorMessage = rowErrorM;*/
                                    //string commentFinish = ((row.FirstOrDefault().ErrLevel == "blocker") ? " " : row.FirstOrDefault().Comment);
                                    string commentFinish = ((row.FirstOrDefault().ErrLevel == "blocker") ? " " : db.ODSReporting.Where(rs => rs.idODSReporting == pModel.ReportId).FirstOrDefault().comments);
                                    //substanceToReport15.Comments = commentFinish;
                                     if (substanceToReport15.Code != "")
                                        listReport15.Add(substanceToReport15);
                                }                              
                            }
                            break;
                        case 16:
                            foreach (var row in group.GroupBy(g => g.ErrCode))
                            {
                                Objects.Table15Row substanceToReport16 = new Objects.Table15Row();
                                substanceToReport16.SectionTitle = group.Key.SectionTitle;
                                foreach (var substance in myModel.Substances)
                                {
                                    substanceToReport16 = new Objects.Table15Row();
                                    string substanceCode = substance.Code == "Complex and inconsistent mixture of fluorinated hydrocarbons" ? "Complex and inconsistent mixture containing ODS" : substance.Code;
                                    string fullName = (substanceCode + ((substance.Virgin) ? " (virgin)" : " (non - virgin)"));
                                    if (row.Select(r => r.Substance.ToLower().Replace(" ", "")).Contains(fullName.ToLower().Replace(" ", "")))
                                    {
                                        var row2 = row.Where(r => r.Substance.ToLower().Replace(" ", "") == fullName.ToLower().Replace(" ", "")).First();
                                        substanceToReport16.Code = fullName;

                                        if ((Decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture) % 1) != 0)
                                        {
                                            substanceToReport16.SumA += (decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                        }
                                        else
                                        {
                                            substanceToReport16.SumA += (((int)(Decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture) / 1))).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                        }
                                        if ((Decimal.Parse(row2.CorrectQuantity, System.Globalization.CultureInfo.InvariantCulture) % 1) != 0)
                                        {
                                            substanceToReport16.SumB += (decimal.Parse(row2.CorrectQuantity, System.Globalization.CultureInfo.InvariantCulture)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                        }
                                        else
                                        {
                                            substanceToReport16.SumB += (((int)(Decimal.Parse(row2.CorrectQuantity, System.Globalization.CultureInfo.InvariantCulture) / 1))).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                        }
                                        if (((Decimal.Parse(row2.CorrectQuantity, System.Globalization.CultureInfo.InvariantCulture) % 1) != 0) || ((Decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture) % 1) != 0))
                                        {
                                            substanceToReport16.Total += (decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture) - decimal.Parse(row2.CorrectQuantity, System.Globalization.CultureInfo.InvariantCulture)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                        }
                                        else
                                        {
                                            substanceToReport16.Total += ((int)((decimal.Parse(row2.Quantity, System.Globalization.CultureInfo.InvariantCulture) - decimal.Parse(row2.CorrectQuantity, System.Globalization.CultureInfo.InvariantCulture)) / 1)).ToString(System.Globalization.CultureInfo.InvariantCulture);
                                        }
                                        substanceToReport16.ErrorCode += row2.ErrCode + " (" + row2.ErrLevel.ToLower() + ")";
                                        string rowErrorM = ConstantsQA.cteT16ErrorMessage + ((row.FirstOrDefault().ErrLevel == "BLOCKER") ? " " + ConstantsQA.cteT16ErrorMessageExtend : "");
                                        substanceToReport16.ErrorMessage = rowErrorM;
                                        //string commentFinish = ((row.FirstOrDefault().ErrLevel == "BLOCKER") ? " " : row.FirstOrDefault().Comment);
                                        string commentFinish = ((row.FirstOrDefault().ErrLevel == "BLOCKER") ? "" : db.ODSReporting.Where(rs => rs.idODSReporting == pModel.ReportId).FirstOrDefault().comments);
                                        //substanceToReport16.Comments = commentFinish;
                                    }
                                    if (substanceToReport16.Code != "")
                                        listReport16.Add(substanceToReport16);

                                }
                            }
                            break;
                        default:
                            // code block
                            break;
                    }
                }
                rowReport = new Objects.ValidationLazy();
                rowReport.Comment += myModel.Comment;
                commentsFinish.Add(rowReport);
            }

            QAResultTable result = new QAResultTable();
            result.BlockerDescription = (pModel.BlockerCount != 0) ? ConstantsQA.blockerdescString : "";
            result.BlockerCount = (pModel.BlockerCount == 0) ? ConstantsQA.cteOK : pModel.BlockerCount.ToString();
            result.WarningCount = (pModel.WarningCount == 0) ? ConstantsQA.cteOK : pModel.WarningCount.ToString();
            result.BlockerMessage = (pModel.BlockerCount == 0) ? ConstantsQA.cteNoBlocksString : ConstantsQA.cteBlockFoundsString;
            result.WarningMessage = (pModel.WarningCount == 0) ? ConstantsQA.cteNoWarningsString : ConstantsQA.cteWarningsFoundsString;
            listResultReport.Add(result);



            //Report gen
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.SizeToReportContent = true;
            reportViewer.Width = Unit.Percentage(100);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 130;
            reportViewer.ShowPrintButton = false;
            reportViewer.ShowFindControls = true;
            reportViewer.PageCountMode = PageCountMode.Actual;
            reportViewer.LocalReport.ReportPath = Server.MapPath("~/Objects/ReportContactInfo.rdlc");
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetResult", listResultReport));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetCompanyInfo", companyDataForReportList));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetContactInfo", contactRecords));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetTable3", listReport3));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetTable6", listReport6));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetTable7", listReport7));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetTable8", listReport8));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetTable9", listReport9));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetTable10", listReport10));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetTable11", listReport11));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetTable12", listReport12));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetTable14", listReport14));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetSubstances", listReport2));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetTable15", listReport15));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetTable16", listReport16));
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetCommentsFinish", commentsFinish));
            ViewBag.ReportViewer = reportViewer;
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
            string companyCode = ((Traveler)Session["TRAVELER"]).CompanyCode;
            string year = ((Traveler)Session["TRAVELER"]).ReportYear;
            Log.info("loadLicenses: Calling the api from " + ((Traveler)Session["TRAVELER"]).Envelope);
            //Newtonsoft.Json.Linq.JObject jObject = callJson(ConfigurationManager.AppSettings["LICENSESDATA"].Replace("{0}", year));
            Newtonsoft.Json.Linq.JObject jObject = callJson(ConfigurationManager.AppSettings["LICENSESDATA_MULTI"].Replace("{0}", year));

            License newLicense = null;
            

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
                        //Multi year License values
                        newLicense.is_multi_year_licence = (string)license["is_multi_year_licence"];
                        newLicense.has_certex_data = (string)license["has_certex_data"];
                        newLicense.reserved = (string)license["reserved"];

                        try
                        {
                            newLicense.licences = (decimal)license["quantity"];
                        }
                        catch (Exception ex)
                        {
                            Log.error("loadStores: wrong value " + license["quantity"].ToString() + " for the company(" + companyCode + ") and year(" + year + ")");
                            newLicense.licences = 0;
                        }

                        /*if (newLicense.Sub_Name != "" && newLicense.Sub_Name != null) {
                            for (int i = 0; i < jObject["licences"].Count(); i++)
                            {
                                var l = jObject["licences"][i];
                                var l_use_kind = (string)l["use_kind"] == ODSForms.Objects.Constants.cteNewCompCustomProcedure ? "permanent export" : (string)l["use_kind"];
                                var newLicense_Lic_Use_Kind = newLicense.Lic_Use_Kind == ODSForms.Objects.Constants.cteNewCompCustomProcedure ? "permanent export" : newLicense.Lic_Use_Kind;

                                if (((string)l["substance"] != null && (string)l["substance"] != "") && ((string)l["substance"]).Replace("(virgin)", "").Replace("(non-virgin)", "").Trim() == newLicense.Sub_Name.Replace("(virgin)", "").Replace("(non-virgin)", "").Trim() && (string)l["s_orig_country_name"] == newLicense.country && l_use_kind == newLicense_Lic_Use_Kind && (string)l["use_desc"] == newLicense.Lic_Use_Desc && (string)l["is_multi_year_licence"] != newLicense.is_multi_year_licence)
                                {
                                    newLicense.multi_single_sum = (decimal)l["quantity"] + newLicense.licences;
                                }
                            }
                        }*/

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
                if (jObject[companyCode].Count() > 0 && jObject[companyCode][year] !=null &&  jObject[companyCode][year].Count() > 0)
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

        //public ActionResult Export()
        //{//substances:
        //    var myModel = new Models.RunQAFormModel
        //    {
        //        CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId,
        //        CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode,
        //        CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName,
        //        ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId,
        //        Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear,
        //        Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances,
        //    };

        //    myModel = loadData(myModel);

        //    string htmlpathern = System.IO.File.ReadAllText(Server.MapPath("~/Content/pathernQA.txt"));
        
        //    string html = "";
        //    string section = "";
        //    string sectionRows = "";
            
        //    //Result
        //    section = (myModel.BlockerCount != 0) ? ConstantsQA.blockerdesc : "";
        //    section += "<ul><li>" + ((myModel.BlockerCount == 0)? ConstantsQA.cteNoBlocks: ConstantsQA.cteBlockFounds.Replace("{BlockerCount}", myModel.BlockerCount.ToString()));
        //    section += "</li><li>" + ((myModel.WarningCount == 0) ? ConstantsQA.cteNoWarnings : ConstantsQA.cteWarningsFounds.Replace("{WarningCount}", myModel.WarningCount.ToString()));
        //    section += "</li></ul>";
        //    htmlpathern = htmlpathern.Replace("{Result}", section);

        //    //Company
        //    section = "";
        //    sectionRows = "";
        //    sectionRows += ConstantsQA.cteTR +ConstantsQA.cteTD + "ODS Number" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.CompanyCode + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //    sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Company Name" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.CompanyName + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //    sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Company Address" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.CompanyAdress + " " + myModel.CompanyCity + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //    sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}","2") + "&nbsp;" + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //    //Contacts
        //    //sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}", "2") + "Contacts"  + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //    foreach (var row in myModel.ContanctInfo)
        //    {
        //        sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Contact Person" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + row.ContactPerson + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //        sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Phone Number" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + row.Telephone + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //        sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Fax Number" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + row.FaxNumber + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //        sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Email Address" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + row.Email + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //    }
        //    sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}", "2") + "&nbsp;" + ConstantsQA.cteTDFin  + ConstantsQA.cteTRFin;
        //    //Report
        //    //sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Report Status" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.Status + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //    sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Report Activities" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.SelectedRole + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //    sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Transaction Year" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + myModel.Year + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //    if (myModel.CodStatus == Constants.cteSubmitted)
        //    {
        //        sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + "Date of submision" + ConstantsQA.cteTDFin + ConstantsQA.cteTD + ((myModel.DateOfSubmission.HasValue) ? myModel.DateOfSubmission.Value.ToString("yyyy-MM-dd") : "") + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //    }
            
        //    section = ConstantsQA.cteTable + ConstantsQA.cteHeadReport + ConstantsQA.cteTBody + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //    htmlpathern = htmlpathern.Replace("{TableReport}", section);

        //    //Substances
        //    section = "";
        //    sectionRows = "";
        //    foreach (var record in myModel.Substances)
        //    {
        //        sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTD + record.Code + ((record.Virgin) ? " (virgin)" : " (non-virgin)") + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //    }
        //    section = ConstantsQA.cteTable + ConstantsQA.cteHeadSubstances + ConstantsQA.cteTBody + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //    htmlpathern = htmlpathern.Replace("{TableSubstance}", section);

        //    //blocker & warnings
        //    section = "";
        //    sectionRows = "";


            


        //    foreach (var group in myModel.Validation.GroupBy(c => new { c.OrderInReport, c.SectionTitle }).OrderBy(o => o.Key.OrderInReport))//.GroupBy(g => g.SectionTitle).OrderBy(g => Int32.Parse(g.Key.Substring(0, g.Key.IndexOf('.')))))
        //    {
        //        section = "";
        //        sectionRows = "";
        //        bool providedCommentaries = false;
        //        switch (group.Key.OrderInReport)
        //        {
        //            case 6:
        //                foreach (var row in group.GroupBy(g => g.ErrCode))
        //                {
        //                    foreach (var row2 in row)
        //                    {
        //                        var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
        //                        var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
        //                        sectionRows += ConstantsQA.cteTR;
        //                        sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
        //                        if ((row2.ErrCode.Equals("000604"))) {
        //                            if (row2.UseType == "lab use") {
        //                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + ConstantsQA.cteTDFin;
        //                            } else {
        //                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + (int)(Decimal.Parse(quantity) / 1) + ConstantsQA.cteTDFin;
        //                            }
        //                        } else {
        //                            if (row2.UseType == "lab use") {
        //                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
        //                            } else {
        //                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + (int)(Decimal.Parse(quantity) / 1) + " (" + (int)(Decimal.Parse(correctQuantity) / 1) + ")" + ConstantsQA.cteTDFin;
        //                            }
        //                        }
        //                        sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTRFin;
        //                    }
        //                }
        //                section = ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "5").Replace("{groupKey}", group.Key.SectionTitle) + ConstantsQA.cteTBody + ConstantsQA.cteColsCommon + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //                break;
        //            case 7:
        //                foreach(var row in group.GroupBy(g => g.ErrCode)){
        //                    foreach (var row2 in row) {
        //                        var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
        //                        var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
        //                        sectionRows += ConstantsQA.cteTR;
        //                        sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
        //                        if (row2.UseType == "laboratory uses")
        //                        {
        //                            sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
        //                        }
        //                        else {
        //                            sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + (int)(Decimal.Parse(quantity) / 1) + " (" + (int)(Decimal.Parse(correctQuantity) / 1) + ")" + ConstantsQA.cteTDFin;
        //                        }
        //                        sectionRows += ConstantsQA.cteTD + row2.SourceCountry+ ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.CustomsProcedure+ ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER")? " (Blocker)":" (Warning)") + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTRFin;
        //                        if((row2.ErrCode.Equals("000702") || row2.ErrCode.Equals("000703")) && (myModel.Comment == null || myModel.Comment == ""))
        //                        {
        //                            providedCommentaries = true; 
        //                        }
        //                    }
        //                }
        //                if (providedCommentaries)
        //                {
        //                    sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}", "7") + Resources.Resource.prqa_checkFinalCommentaries + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //                }
        //                section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "7").Replace("{groupKey}", group.Key.SectionTitle) + ConstantsQA.cteTBody + ConstantsQA.cteColsT7 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //                break;
        //            case 8:
        //                foreach (var row in group.GroupBy(g => g.ErrCode))
        //                {
        //                    foreach (var row2 in row)
        //                    {
        //                        var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
        //                        var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
        //                        var correctQuantityInt = (int)(Decimal.Parse(correctQuantity) / 1);
        //                        var quantityInt = (int)(Decimal.Parse(quantity) / 1);

        //                        sectionRows += ConstantsQA.cteTR;
        //                        sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantityInt + " (" + correctQuantityInt + ")" + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
                                
        //                        sectionRows += ConstantsQA.cteTD;
        //                        //if ((row2.ErrCode == "000805" || row2.ErrCode == "000806") && (row2.Comment == null || row2.Comment == "") && (myModel.Comment == null || myModel.Comment == ""))
        //                        if ((row2.ErrCode == "000805" || row2.ErrCode == "000806")) {
        //                            if (myModel.Comment == null || myModel.Comment == "") {
        //                                providedCommentaries = true;
        //                            }
        //                        }
        //                        else if ((row2.ErrCode == "000801" || row2.ErrCode == "000802")) {
        //                            if (myModel.Comment == null || myModel.Comment == "") {
        //                                providedCommentaries = true;
        //                            }
        //                            sectionRows += row2.Comment;
        //                        }
        //                        else {
        //                            sectionRows += row2.Comment;
        //                        }
        //                        sectionRows += ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTRFin;
        //                    }
        //                }
        //                if (providedCommentaries) {
        //                    sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}","6") + Resources.Resource.prqa_checkFinalCommentaries + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //                }
        //                section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "6").Replace("{groupKey}", group.Key.SectionTitle) + ConstantsQA.cteTBody + ConstantsQA.cteColsT8 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //                break;
        //            case 9:
        //                foreach (var row in group.GroupBy(g => g.ErrCode))
        //                {
        //                    foreach (var row2 in row)
        //                    {
        //                        var correctQuantity = "";
        //                        var quantity = "";

        //                        correctQuantity = (row2.CorrectQuantity.StartsWith("-")) ? "0" : ((int)(Decimal.Parse(row2.CorrectQuantity) / 1)).ToString();
        //                        quantity = (row2.Quantity.StartsWith("-")) ? "0" : ((int)(Decimal.Parse(row2.Quantity) / 1)).ToString();
        //                        sectionRows += ConstantsQA.cteTR;
        //                        sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
        //                        /*if (row2.ErrCode.Equals("090801") || row2.ErrCode.Equals("090802"))
        //                        {
        //                            sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
        //                        }
        //                        else
        //                        {
        //                            sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + correctQuantity + " (" + quantity + ")" + ConstantsQA.cteTDFin;
        //                        }*/
        //                        sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTRFin;
        //                    }
        //                }
        //                section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "5").Replace("{groupKey}", group.Key.SectionTitle) + ConstantsQA.cteTBody + ConstantsQA.cteColsT9 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //                break;
        //            case 10:
        //                foreach (var row in group.GroupBy(g => g.ErrCode))
        //                {
        //                    foreach (var row2 in row)
        //                    {
        //                        var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
        //                        var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
        //                        sectionRows += ConstantsQA.cteTR;
        //                        sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
        //                        if ((row2.ErrCode.Equals("001004")))
        //                        {
        //                            if (row2.UseType == "lab use")
        //                            {
        //                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + ConstantsQA.cteTDFin;
        //                            }
        //                            else
        //                            {
        //                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + (int)(Decimal.Parse(quantity) / 1) + ConstantsQA.cteTDFin;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (row2.UseType == "lab use")
        //                            {
        //                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
        //                            }
        //                            else
        //                            {
        //                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + (int)(Decimal.Parse(quantity) / 1) + " (" + (int)(Decimal.Parse(correctQuantity) / 1) + ")" + ConstantsQA.cteTDFin;
        //                            }
        //                        }
        //                        sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTRFin;
        //                    }
        //                }
        //                section = ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "5").Replace("{groupKey}", group.Key.SectionTitle) + ConstantsQA.cteTBody + ConstantsQA.cteColsCommon + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //                break;
        //            case 11:
        //                foreach (var row in group.GroupBy(g => g.ErrCode))
        //                {
        //                    foreach (var row2 in row)
        //                    {
        //                        var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : row2.CorrectQuantity;
        //                        var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : row2.Quantity;
        //                        sectionRows += ConstantsQA.cteTR;
        //                        sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
        //                        if (row2.UseType == "laboratory uses")
        //                        {
        //                            sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
        //                        }
        //                        else
        //                        {
        //                            sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + ((int)(Decimal.Parse(quantity) / 1)).ToString() + " (" + ((int)(Decimal.Parse(correctQuantity) / 1)).ToString() + ")" + ConstantsQA.cteTDFin;
        //                        }
        //                        sectionRows += ConstantsQA.cteTD + row2.DestinationCountry + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.CustomsProcedure + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTRFin;
        //                        if ((row2.ErrCode.Equals("001102") || row2.ErrCode.Equals("001103")) && (myModel.Comment == null || myModel.Comment == ""))
        //                        {
        //                            providedCommentaries = true;
        //                        }
        //                    }
        //                }
        //                if (providedCommentaries)
        //                {
        //                    sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}", "7") + Resources.Resource.prqa_checkFinalCommentaries + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //                }
        //                section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "7").Replace("{groupKey}", group.Key.SectionTitle) + ConstantsQA.cteTBody + ConstantsQA.cteColsT11 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //                break;
        //            case 12:
        //                foreach (var row in group.GroupBy(g => g.ErrCode))
        //                {
        //                    foreach (var row2 in row)
        //                    {
        //                        var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : ((int)(Decimal.Parse(row2.CorrectQuantity) / 1)).ToString();
        //                        var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : ((int)(Decimal.Parse(row2.Quantity) / 1)).ToString();
        //                        sectionRows += ConstantsQA.cteTR;
        //                        if (row2.ErrCode.Equals("001201") || row2.ErrCode.Equals("001202")) {
        //                            sectionRows += ConstantsQA.cteTD + "None" + ConstantsQA.cteTDFin;
        //                            sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
        //                            sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + ">No quantity" + ConstantsQA.cteTDFin;
        //                        }
        //                        else {
        //                            sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
        //                            sectionRows += ConstantsQA.cteTD + myModel.clearDescription(row2.UseType.Trim()) + ": " + row2.T12processComment +  ConstantsQA.cteTDFin;
        //                        }
        //                        if (row2.ErrCode.Equals("001203") || row2.ErrCode.Equals("001204")) {
        //                            if (row2.Table12Section.Equals("121"))
        //                            {
        //                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + "Make-up: " + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
        //                            }
        //                            else {
        //                                sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + "Emissions: " + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
        //                            }
        //                        }
        //                        else if (row2.ErrCode.Equals("001205") || row2.ErrCode.Equals("001206")) {
        //                            sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + "No quantity" + ConstantsQA.cteTDFin;
        //                        }
        //                        else if (row2.ErrCode.Equals("001207") || row2.ErrCode.Equals("001208")) {
        //                            sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + "Make-up =" + correctQuantity + "; Emissions =" + quantity + ConstantsQA.cteTDFin;
        //                        }
                                    
        //                        sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTRFin;
        //                    }
        //                }
        //                sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}", "5") + "Comments: " + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //                sectionRows += ConstantsQA.cteTR + ConstantsQA.cteTDSpan.Replace("{Span}", "5") + group.FirstOrDefault().Comment + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //                section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "5").Replace("{groupKey}", ConstantsQA.cteNewlabelT12) + ConstantsQA.cteTBody + ConstantsQA.cteColsT12 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //                //section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "5").Replace("{groupKey}", Resources.Resource.p12_h2) + ConstantsQA.cteTBody + ConstantsQA.cteColsT12 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;

        //                break;
        //            case 15:
        //                int colspanN2 = group.GroupBy(g => g.ErrCode).Max().Count();
        //                foreach (var row in group.GroupBy(g => g.ErrCode))
        //                {
        //                    string rowCabecera = "";
        //                    string rowSumA = "";
        //                    string rowSumB = "";
        //                    string rowTotal = "";
        //                    string rowError = "";

        //                    foreach (var substance in myModel.Substances)
        //                    {
        //                        //string sectionRowsTitle = "";
        //                        string fullName = (substance.Code + ((substance.Virgin) ? " (virgin)" : " (non - virgin)")).ToLower();
        //                        if (row.Select(r => r.Substance.ToLower()).Contains(fullName))
        //                        {
        //                            var row2 = row.Where(r => r.Substance.ToLower() == fullName).First();
        //                            rowCabecera += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
        //                            rowSumA += ConstantsQA.cteTD + ((int)(Decimal.Parse(row2.Quantity) / 1)).ToString() + ConstantsQA.cteTDFin;
        //                            rowSumB += ConstantsQA.cteTD + ((int)(Decimal.Parse(row2.CorrectQuantity) / 1)).ToString() + ConstantsQA.cteTDFin;
        //                            rowTotal += ConstantsQA.cteTD + ((int)((decimal.Parse(row2.Quantity) - decimal.Parse(row2.CorrectQuantity)) / 1)).ToString() + ConstantsQA.cteTDFin;
        //                            rowError += ConstantsQA.cteTD + row2.ErrCode + " (" + row2.ErrLevel.ToLower() + ")" + ConstantsQA.cteTDFin;
        //                        }
        //                    }

        //                    rowCabecera = ConstantsQA.cteTR + ConstantsQA.cte15CabTD + rowCabecera + ConstantsQA.cteTRFin;
        //                    rowSumA = ConstantsQA.cteTR + ConstantsQA.cte15CabATD + rowSumA + ConstantsQA.cteTRFin;
        //                    rowSumB = ConstantsQA.cteTR + ConstantsQA.cte15CabBTD + rowSumB + ConstantsQA.cteTRFin;
        //                    rowTotal = ConstantsQA.cteTR + ConstantsQA.cte15CabTotalTD + rowTotal + ConstantsQA.cteTRFin;
        //                    rowError = ConstantsQA.cteTR + ConstantsQA.cte15CabErrorTD + rowError + ConstantsQA.cteTRFin;
        //                    string rowErrorM = ConstantsQA.cteT15ErrorMessage + ((row.FirstOrDefault().ErrLevel == "BLOCKER") ? " " + ConstantsQA.cteT15ErrorMessageExtend : "");
        //                    rowErrorM = ConstantsQA.cteTR + ConstantsQA.cte16CabErrorMTD + ConstantsQA.cteTDSpan.Replace("{Span}", colspanN2.ToString()) + rowErrorM + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
        //                    string commentsTable3and14 = ConstantsQA.cteCommentsDestructionTD.Replace("{Cols}", "Comments" ).Replace("{Comment}", ((row.FirstOrDefault().ErrLevel == "BLOCKER") ? " " : row.FirstOrDefault().Comment) );
        //                    commentsTable3and14 = ConstantsQA.cteTR + ConstantsQA.cteCabCommentsDestructionTD + commentsTable3and14 + ConstantsQA.cteTRFin;
        //                    sectionRows = rowCabecera + rowSumA + rowSumB + rowTotal + rowError + rowErrorM+ commentsTable3and14;
        //                }
        //                section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", (colspanN2 + 1).ToString()).Replace("{groupKey}", group.Key.SectionTitle) + ConstantsQA.cteTBody + ConstantsQA.cteColsT15 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //                break;
        //            case 16:
        //                int colspanN = group.GroupBy(g => g.ErrCode).Max().Count();
        //                foreach (var row in group.GroupBy(g => g.ErrCode))
        //                {
        //                    string rowCabecera = "";
        //                    string rowSumA = "";
        //                    string rowSumB = "";
        //                    string rowTotal = "";
        //                    string rowError = "";

        //                    foreach (var substance in myModel.Substances)
        //                    {
        //                        //string sectionRowsTitle = "";
        //                        string fullName = (substance.Code + ((substance.Virgin) ? " (virgin)" : " (non - virgin)")).ToLower();
        //                        if (row.Select(r => r.Substance.ToLower().Replace(" ", "")).Contains(fullName.ToLower().Replace(" ", "")))
        //                        {
        //                            var row2 = row.Where(r => r.Substance.ToLower().Replace(" ", "") == fullName.ToLower().Replace(" ", "")).First();
        //                            rowCabecera += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
                                    
        //                            if ( (Decimal.Parse(row2.Quantity) % 1) != 0 )
        //                            {
        //                                rowSumA += ConstantsQA.cteTD + decimal.Parse(row2.Quantity) + ConstantsQA.cteTDFin;
        //                            }
        //                            else
        //                            {
        //                                rowSumA += ConstantsQA.cteTD + ((int)(Decimal.Parse(row2.Quantity) / 1)).ToString() + ConstantsQA.cteTDFin;
        //                            }
        //                            if ( (Decimal.Parse(row2.CorrectQuantity) % 1) != 0 )
        //                            {
        //                                rowSumB += ConstantsQA.cteTD + decimal.Parse(row2.CorrectQuantity) + ConstantsQA.cteTDFin;
        //                            }
        //                            else
        //                            {
        //                                rowSumB += ConstantsQA.cteTD + ((int)(Decimal.Parse(row2.CorrectQuantity) / 1)).ToString() + ConstantsQA.cteTDFin;
        //                            }

        //                            //if ( (row2.CorrectQuantity != "0" && !row2.CorrectQuantity.Split('.')[1].Contains("0000000")) || (row2.Quantity != "0" && !row2.Quantity.Split('.')[1].Contains("0000000")) )
        //                            if ( ((Decimal.Parse(row2.CorrectQuantity) % 1) != 0) || ((Decimal.Parse(row2.Quantity) % 1) != 0) )
        //                            {
        //                                rowTotal += ConstantsQA.cteTD + (decimal.Parse(row2.Quantity) - decimal.Parse(row2.CorrectQuantity)) + ConstantsQA.cteTDFin;
        //                            }
        //                            else
        //                            {
        //                                rowTotal += ConstantsQA.cteTD + ((int)((decimal.Parse(row2.Quantity) - decimal.Parse(row2.CorrectQuantity)) / 1)).ToString() + ConstantsQA.cteTDFin;
        //                            }
                                    
        //                            rowError += ConstantsQA.cteTD + row2.ErrCode + " (" + row2.ErrLevel.ToLower() +")" + ConstantsQA.cteTDFin;
        //                        }
        //                    }

        //                    rowCabecera = ConstantsQA.cteTR + ConstantsQA.cte16CabTD + rowCabecera + ConstantsQA.cteTRFin;
        //                    rowSumA =  ConstantsQA.cteTR + ConstantsQA.cte16CabATD + rowSumA + ConstantsQA.cteTRFin;
        //                    rowSumB =  ConstantsQA.cteTR + ConstantsQA.cte16CabBTD + rowSumB + ConstantsQA.cteTRFin;
        //                    rowTotal = ConstantsQA.cteTR + ConstantsQA.cte16CabTotalTD + rowTotal + ConstantsQA.cteTRFin;
        //                    rowError = ConstantsQA.cteTR + ConstantsQA.cte16CabErrorTD + rowError + ConstantsQA.cteTRFin;
        //                    string rowErrorM = ConstantsQA.cteT16ErrorMessage + ((row.FirstOrDefault().ErrLevel == "BLOCKER") ? " " + ConstantsQA.cteT16ErrorMessageExtend: "");
        //                    rowErrorM =ConstantsQA.cteTR + ConstantsQA.cte16CabErrorMTD + ConstantsQA.cteTDSpan.Replace("{Span}", colspanN.ToString()) + rowErrorM + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin;
                            
        //                    sectionRows = rowCabecera + rowSumA + rowSumB + rowTotal + rowError + rowErrorM;
        //                }
        //                section = ConstantsQA.cteSeparator + ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", (colspanN+1).ToString()).Replace("{groupKey}", group.Key.SectionTitle) + ConstantsQA.cteTBody + ConstantsQA.cteColsT16 + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //                break;
        //            default:
        //                foreach (var row in group.GroupBy(g => g.ErrCode))
        //                {
        //                    foreach (var row2 in row)
        //                    {
        //                        var correctQuantity = row2.CorrectQuantity.Equals("-1.0000000") ? "0" : ((int)(Decimal.Parse(row2.CorrectQuantity) / 1)).ToString();
        //                        var quantity = row2.Quantity.Equals("-1.0000000") ? "0" : ((int)(Decimal.Parse(row2.Quantity) / 1)).ToString();
        //                        sectionRows += ConstantsQA.cteTR;
        //                        sectionRows += ConstantsQA.cteTD + row2.Substance + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.UseType + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTDClassed.Replace("{Class}", row2.ErrLevel) + quantity + " (" + correctQuantity + ")" + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.ErrCode + ((row2.ErrLevel == "BLOCKER") ? " (Blocker)" : " (Warning)") + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTD + row2.Message + ConstantsQA.cteTDFin;
        //                        sectionRows += ConstantsQA.cteTRFin;
        //                    }
        //                }
        //                section = ConstantsQA.cteTable + ConstantsQA.cteHeadGroupKey.Replace("{Cols}", "5").Replace("{groupKey}", group.Key.SectionTitle) + ConstantsQA.cteTBody + ConstantsQA.cteColsCommon + sectionRows + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //                break;
        //        }
        //        html += section;
        //    }
        //    string rowComment = ConstantsQA.cteTable + ConstantsQA.cteHeadComments;
        //    rowComment += ConstantsQA.cteTBody + ConstantsQA.cteTR + ConstantsQA.cteTD + myModel.Comment + ConstantsQA.cteTDFin + ConstantsQA.cteTRFin + ConstantsQA.cteTBodyFin + ConstantsQA.cteTableFin;
        //    html += rowComment;
        //    htmlpathern = htmlpathern.Replace("{errorTableBody}", html);

        //    PdfDocument pdfDocument = new PdfDocument();
        //    PdfDocument pdf = PdfGenerator.GeneratePdf(htmlpathern, PageSize.A4, 70);
        //    MemoryStream stream = new MemoryStream();
        //    pdf.Save(stream, false);
        //    stream.Position = 0;
        //    return File(stream, "application/pdf", "Ozone_Depleting_SubstancesQAResult.pdf");
        //}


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


