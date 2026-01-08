using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ODSEntities;
using System.Data;
using ODSForms.Objects;
using ODSForms.Models;
using System.Data.Entity;
using System.IO;
using System.Xml.Serialization;
using System.Text;
using System.Configuration;

namespace ODSForms.Controllers
{
    public class GenerateXMLController : ControllerBase
    {
        // GET: GenerateXML
        public ActionResult Index(long? pid)
        {
            Log.info("Starting the XML file generation");
            ODSEntities.ODSReporting odsReporting = db.ODSReporting.Find(pid);
            MemoryStream stream;
            if ((bool)odsReporting.actor_NoReporting)
            {
                stream = generateNILReport(odsReporting);
            }
            else
            {
                stream = generateReport(odsReporting);
            }
            return File(stream, "application/xml", ((Traveler)Session["TRAVELER"]).FileName);

        }



        private MemoryStream generateReport(ODSEntities.ODSReporting pODSReporting) {

            Models.ODSReporting gXML = new Models.ODSReporting();
            Models.ODSReporting xml = new Models.ODSReporting();

            //
            xml.NoNamespaceSchemaLocation = ConfigurationManager.AppSettings["ODSXSD"];


            // Create GeneralReportData
            xml.GeneralReportData = new Models.ODSReportingGeneralReportData();

            xml.GeneralReportData.status = pODSReporting.M_Status.status;
            xml.GeneralReportData.lang = "en";

            xml.GeneralReportData.Company = new Models.ODSReportingGeneralReportDataCompany();
            xml.GeneralReportData.Company.status = pODSReporting.Companies.M_Status.status;
            xml.GeneralReportData.Company.CompanyId = pODSReporting.Companies.companyId;
            xml.GeneralReportData.Company.CompanyName = pODSReporting.Companies.name;

            xml.GeneralReportData.Company.PostalAddress = new Models.ODSReportingGeneralReportDataCompanyPostalAddress();

            xml.GeneralReportData.Company.PostalAddress.StreetAddress = pODSReporting.Companies.address;
            xml.GeneralReportData.Company.PostalAddress.City = pODSReporting.Companies.city;
            xml.GeneralReportData.Company.PostalAddress.Region = pODSReporting.Companies.region.Trim();
            xml.GeneralReportData.Company.PostalAddress.PostalCode = pODSReporting.Companies.postalCode;

            xml.GeneralReportData.Company.Country = new Models.ODSReportingGeneralReportDataCompanyCountry();

            xml.GeneralReportData.Company.Country.Value = pODSReporting.Companies.Countries.code;
            xml.GeneralReportData.Company.Country.desc = pODSReporting.Companies.Countries.name;


            foreach (ContactInfo contactInfo in db.ContactInfo.Where(ci => ci.idODSReporting == pODSReporting.idODSReporting).ToList())
            {
                ODSReportingGeneralReportDataCompanyContactInfo contacInfoXML = new ODSReportingGeneralReportDataCompanyContactInfo();
                contacInfoXML.ContactPerson = contactInfo.ContactPerson;
                contacInfoXML.FaxNumber = contactInfo.FaxNumber;
                contacInfoXML.Email = contactInfo.Email;
                contacInfoXML.Telephone = contactInfo.Telephone;


                xml.GeneralReportData.Company.ContactInfo.Add(contacInfoXML); //add data to the ContactInfo
            }
            xml.GeneralReportData.Company.EoriCode = pODSReporting.Companies.EoriCode;
            xml.GeneralReportData.Company.VatCode = pODSReporting.Companies.VatCode;

            xml.GeneralReportData.Company.Actor = new ODSReportingGeneralReportDataCompanyActor();

            xml.GeneralReportData.Company.Actor.NoReporting = ((bool)pODSReporting.actor_NoReporting);
            xml.GeneralReportData.Company.Actor.Producer = ((bool)pODSReporting.actor_Producer);
            xml.GeneralReportData.Company.Actor.Importer = ((bool)pODSReporting.actor_Importer);
            xml.GeneralReportData.Company.Actor.Exporter = ((bool)pODSReporting.actor_Exporter);
            xml.GeneralReportData.Company.Actor.ProcessAgent = ((bool)pODSReporting.actor_ProcessAgent);
            xml.GeneralReportData.Company.Actor.Feedstock = ((bool)pODSReporting.actorFeedstock);
            xml.GeneralReportData.Company.Actor.Destruction = ((bool)pODSReporting.actor_Destruction);

            string submissionDate = "";
            if (((DateTime?)pODSReporting.submissionDate).ToString() != null && ((DateTime?)pODSReporting.submissionDate).ToString() != "")
            {
                submissionDate = ((DateTime)pODSReporting.submissionDate).ToString("yyyy-MM-dd");
            }

            xml.GeneralReportData.SubmissionDate = submissionDate;

            xml.GeneralReportData.TransactionYear = new Models.ODSReportingGeneralReportDataTransactionYear();

            xml.GeneralReportData.TransactionYear.valid = ((bool)pODSReporting.transactionYear_valid);
            xml.GeneralReportData.TransactionYear.Value = pODSReporting.transactionYear.ToString();

            //ODSSubstances

            foreach (SubstancesInReport reportSubstances in db.SubstancesInReport.Where(sir => sir.reportId == pODSReporting.idODSReporting).OrderBy(sir => sir.col).ToList())
            {
                ODSReportingSubstance reportingSubstanceXML = new ODSReportingSubstance();

                var substanceCode = "";
                if (reportSubstances.Substances.virgin == true)
                {
                    substanceCode = reportSubstances.Substances.code + "(virgin)";
                }
                else
                {
                    substanceCode = reportSubstances.Substances.code + "(non-virgin)";
                }

                reportingSubstanceXML.Code = substanceCode;

                reportingSubstanceXML.virgin = reportSubstances.Substances.virgin;
                xml.ODSSubstances.Add(reportingSubstanceXML);
            }

            //ODSQuantities
            xml.ODSQuantities = new ODSReportingODSQuantities();
            //TotalProduction
            xml.ODSQuantities.TotalProduction.ProductionQuantity = new List<ODSReportingODSQuantitiesTotalProductionProductionQuantity>();
            foreach (var useType in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 10).Select(rs => new { rs.useType, rs.subject, rs.col }).Distinct().OrderBy(rs => rs.col).ToList())
            {
                ODSReportingODSQuantitiesTotalProductionProductionQuantity oDSReportingODSQuantitiesTotalProduction = new ODSReportingODSQuantitiesTotalProductionProductionQuantity();
                oDSReportingODSQuantitiesTotalProduction.Subject = new ODSReportingODSQuantitiesTotalProductionProductionQuantitySubject();
                string ut = "";
                string utod = "";
                oDSReportingODSQuantitiesTotalProduction.Quantity = new List<ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity>();

                //var reportSubstanceList =  db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 10 && rs.useType == useType.useType && rs.subject == useType.subject).OrderBy(p => p.idSubstance).ToList();

                var reportSubstanceList = (
                                           from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                                           join rs in db.ReportSubstances.Where(rs => rs.ODSReporting.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 10 && rs.useType == useType.useType && rs.subject == useType.subject) on sir.substanceId equals rs.idSubstance into listSub
                                           from ls in listSub.DefaultIfEmpty()

                                           select new
                                           {
                                               usetype = useType.useType,
                                               subject = (useType.useType != 15 ? string.Empty : useType.subject),
                                               code = sir.Substances.code,
                                               quantity = (ls == null ? -1 : ls.quantity),
                                               virgin = sir.Substances.virgin,
                                               col = sir.col
                                           }
                                           ).OrderBy(p => p.col).ToList();

                foreach (var reportSubstances in reportSubstanceList)
                {

                    ut = db.UseTypes.Where(p => p.id == reportSubstances.usetype).FirstOrDefault().usetype;
                    utod = reportSubstances.subject;



                    ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity = new ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity();
                    oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantitySubstanceCode();


                    // foreach (ReportSubstances reportSubstances2 in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 3 && rs.useType == reportSubstances.useType).ToList())
                    //{

                    var substanceCode = "";
                    if (reportSubstances.virgin == true)
                    {
                        substanceCode = reportSubstances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstances.code + "(non-virgin)";
                    }

                    var quantity = "";
                    if (reportSubstances.quantity != null && reportSubstances.quantity != -1  && reportSubstances.quantity != (decimal)-1.0000000)
                    {
                        if (ut == Constants.cteUseTypeLabUseInEUText || ut == Constants.cteUseTypeLabUseOutsideEUText)
                        {

                            quantity = (reportSubstances.quantity).Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                            
                        } else if (ut == Constants.cteUseTypeEmissions)
                        {
                            quantity = (reportSubstances.quantity).Value.ToString("G29", System.Globalization.CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            quantity = ((int)reportSubstances.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                            
                    }
                    oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity.SubstanceCode.virgin = reportSubstances.virgin;

                    oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity.Value = quantity;

                    oDSReportingODSQuantitiesTotalProduction.Quantity.Add(oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity);
                    //}
                }
                oDSReportingODSQuantitiesTotalProduction.Subject.usetype = ut;
                oDSReportingODSQuantitiesTotalProduction.Subject.Value = utod;
                //oDSReportingODSQuantitiesTotalProduction.Subject.usetype = db.UseTypes.Find(useType).usetype;

                //oDSReportingODSQuantitiesTotalProduction.Subject.Value = reportSubstances.comment;

                xml.ODSQuantities.TotalProduction.ProductionQuantity.Add(oDSReportingODSQuantitiesTotalProduction);
            }

            xml.ODSQuantities.TotalProduction.Comments = pODSReporting.Table3Comments;
            //IndustrialRationalisation

            // 278687. Webform adjustments - delete table 4.
            /*foreach (var company in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 3).Select(rs => new { rs.useType, rs.company, rs.subject, rs.col }).Distinct().OrderBy(rs => rs.col).ToList())
            {
                ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity();
                //Company
                oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity.Company = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompany();
                oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity.Company.Country = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompanyCountry();
                string companyName = "";
                string companyAddress = "";
                string countryValue = "";
                string countryDesc = "";

                //Subject 
                oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity.Subject = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity.Quantity = new List<ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity>();

                var reportSubstanceList = (
                                           from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                                           join rs in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 3 && rs.company == company.company && rs.useType == company.useType && rs.subject == company.subject) on sir.substanceId equals rs.idSubstance into listSub
                                           from ls in listSub.DefaultIfEmpty()

                                           select new
                                           {
                                               usetype = company.useType,
                                               subject = (company.useType != 15 ? string.Empty : company.subject),
                                               code = sir.Substances.code,
                                               quantity = (ls == null ? -1 : ls.quantity),
                                               virgin = sir.Substances.virgin,
                                               companyLazyId = company.company,
                                               col = sir.col
                                           }

                                           ).OrderBy(p => p.col).ToList();


                foreach (var reportSubstance in reportSubstanceList)
                {

                    var comp = db.CompaniesLazy.Where(p => p.id == reportSubstance.companyLazyId).FirstOrDefault();
                    companyName = comp.name;
                    companyAddress = comp.address;
                    countryValue = comp.Countries.code;
                    countryDesc = comp.Countries.name.Trim();

                    //Subject
                    subjectUsetype = db.UseTypes.Where(p => p.id == reportSubstance.usetype).FirstOrDefault().usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity();

                    var substanceCode = "";
                    if (reportSubstance.virgin == true)
                    {
                        substanceCode = reportSubstance.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.code + "(non-virgin)";
                    }

                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1 && reportSubstance.quantity != (decimal)-1.0000000)
                    {
                        if (subjectUsetype == Constants.cteUseTypeLabUseInEUText || subjectUsetype == Constants.cteUseTypeLabUseOutsideEUText)
                        {
                            quantity = (reportSubstance.quantity).Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            quantity = ((int)reportSubstance.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }
                    oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity.SubstanceCode.virgin = reportSubstance.virgin;
                    oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity.Value = quantity;

                    oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity.Quantity.Add(oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity);


                }
                oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity.Company.CompanyName = companyName;
                oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity.Company.CompanyAddress = companyAddress;
                oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity.Company.Country.Value = countryValue;
                oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity.Company.Country.desc = countryDesc;

                oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity.Subject.usetype = subjectUsetype;
                oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity.Subject.Value = subjectValue;

                xml.ODSQuantities.IndustrialRationalisation.CompanyQuantity.Add(oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity);

            }*/

            //RecycledReclaimed

            foreach (int useType in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 7).Select(rs => rs.useType).Distinct().ToList())
            {
                ODSReportingODSQuantitiesRecycledReclaimedQuantity oDSQuantitiesRecycledReclaimedQuantity = new ODSReportingODSQuantitiesRecycledReclaimedQuantity();

                //Subject 
                oDSQuantitiesRecycledReclaimedQuantity.Subject = new ODSReportingODSQuantitiesRecycledReclaimedQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                oDSQuantitiesRecycledReclaimedQuantity.Quantity = new List<ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity>();

                var reportSubstanceList = (
                                          from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                                          join rs in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 7 && rs.useType == useType) on sir.substanceId equals rs.idSubstance into listSub
                                          from ls in listSub.DefaultIfEmpty()

                                          select new
                                          {
                                              usetype = useType,
                                              subject = (ls == null ? string.Empty : ls.subject),
                                              code = sir.Substances.code,
                                              quantity = (ls == null ? -1 : ls.quantity),
                                              virgin = sir.Substances.virgin,
                                              col = sir.col
                                          }

                                          ).OrderBy(p => p.col).ToList();

                foreach (var reportSubstance in reportSubstanceList)
                {

                    //Subject
                    subjectUsetype = db.UseTypes.Where(p => p.id == reportSubstance.usetype).FirstOrDefault().usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity oDSQuantitiesRecycledReclaimedQuantityQuantity = new ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity();

                    oDSQuantitiesRecycledReclaimedQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantitySubstanceCode();
                    var substanceCode = "";
                    if (reportSubstance.virgin == true)
                    {
                        substanceCode = reportSubstance.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.code + "(non-virgin)";
                    }
                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1 && reportSubstance.quantity != (decimal)-1.0000000)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }
                    oDSQuantitiesRecycledReclaimedQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesRecycledReclaimedQuantityQuantity.SubstanceCode.virgin = reportSubstance.virgin;
                    oDSQuantitiesRecycledReclaimedQuantityQuantity.Value = quantity;

                    oDSQuantitiesRecycledReclaimedQuantity.Quantity.Add(oDSQuantitiesRecycledReclaimedQuantityQuantity);


                }

                oDSQuantitiesRecycledReclaimedQuantity.Subject.usetype = subjectUsetype;
                oDSQuantitiesRecycledReclaimedQuantity.Subject.Value = subjectValue;

                xml.ODSQuantities.RecycledReclaimed.Add(oDSQuantitiesRecycledReclaimedQuantity);

            }

            //TotalRecived

            foreach (var company in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 11).Select(rs => new { rs.useType, rs.company, rs.subject, rs.col }).Distinct().OrderBy(rs => rs.col).ToList())
            {
                ODSReportingODSQuantitiesTotalRecievedCompanyQuantity oDSReportingODSQuantitiesTotalRecievedCompanyQuantity = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantity();
                //Company
                oDSReportingODSQuantitiesTotalRecievedCompanyQuantity.Company = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompany();
                oDSReportingODSQuantitiesTotalRecievedCompanyQuantity.Company.Country = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompanyCountry();
                string companyName = "";
                string companyAddress = "";
                string countryValue = "";
                string countryDesc = "";

                //Subject 
                oDSReportingODSQuantitiesTotalRecievedCompanyQuantity.Subject = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                oDSReportingODSQuantitiesTotalRecievedCompanyQuantity.Quantity = new List<ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity>();

                var reportSubstanceList = (
                                        from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                                        join rs in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 11 && rs.company == company.company && rs.useType == company.useType && rs.subject == company.subject) on sir.substanceId equals rs.idSubstance into listSub
                                        from ls in listSub.DefaultIfEmpty()

                                        select new
                                        {
                                            usetype = company.useType,
                                            subject = (company.useType != 15 ? string.Empty : company.subject),
                                            code = sir.Substances.code,
                                            quantity = (ls == null ? -1 : ls.quantity),
                                            virgin = sir.Substances.virgin,
                                            col = sir.col,
                                            companiesLazyId = company.company
                                        }

                                        ).OrderBy(p => p.col).ToList();

                foreach (var reportSubstance in reportSubstanceList)
                {

                    var companyLazy = db.CompaniesLazy.Where(p => p.id == reportSubstance.companiesLazyId).FirstOrDefault();
                    companyName = companyLazy.name;
                    companyAddress = companyLazy.address;
                    countryValue = companyLazy.Countries.code;
                    countryDesc = companyLazy.Countries.name.Trim();

                    //Subject
                    subjectUsetype = db.UseTypes.Where(p => p.id == reportSubstance.usetype).FirstOrDefault().usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity oDSQuantitiesTotalRecievedCompanyQuantityQuantity = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity();
                    oDSQuantitiesTotalRecievedCompanyQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.virgin == true)
                    {
                        substanceCode = reportSubstance.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.code + "(non-virgin)";
                    }
                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1 && reportSubstance.quantity != (decimal)-1.0000000)
                    {
                        if (subjectUsetype == Constants.cteUseTypeLabUseText)
                        {
                            quantity = (reportSubstance.quantity).Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            quantity = ((int)reportSubstance.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }
                    oDSQuantitiesTotalRecievedCompanyQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesTotalRecievedCompanyQuantityQuantity.SubstanceCode.virgin = reportSubstance.virgin;
                    oDSQuantitiesTotalRecievedCompanyQuantityQuantity.Value = quantity;

                    oDSReportingODSQuantitiesTotalRecievedCompanyQuantity.Quantity.Add(oDSQuantitiesTotalRecievedCompanyQuantityQuantity);


                }
                oDSReportingODSQuantitiesTotalRecievedCompanyQuantity.Company.CompanyName = companyName;
                oDSReportingODSQuantitiesTotalRecievedCompanyQuantity.Company.CompanyAddress = companyAddress;
                oDSReportingODSQuantitiesTotalRecievedCompanyQuantity.Company.Country.Value = countryValue;
                oDSReportingODSQuantitiesTotalRecievedCompanyQuantity.Company.Country.desc = countryDesc;

                oDSReportingODSQuantitiesTotalRecievedCompanyQuantity.Subject.usetype = subjectUsetype;
                oDSReportingODSQuantitiesTotalRecievedCompanyQuantity.Subject.Value = subjectValue;

                xml.ODSQuantities.TotalRecieved.CompanyQuantity.Add(oDSReportingODSQuantitiesTotalRecievedCompanyQuantity);

            }


            //TotalImports
            foreach (var company in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 9).Select(rs => new { rs.useType, rs.Countries.code, rs.Countries.name, rs.country, rs.subject, rs.customProcedure, rs.col }).Distinct().OrderBy(rs => rs.col).ToList())
            {
                ODSReportingODSQuantitiesTotalImportsImportQuantity oDSQuantitiesTotalImportsImportQuantity = new ODSReportingODSQuantitiesTotalImportsImportQuantity();
                //Country
                oDSQuantitiesTotalImportsImportQuantity.Country = new ODSReportingODSQuantitiesTotalImportsImportQuantityCountry();

                string countryVal = "";
                string countryDesc = "";


                //Customprocedure
                string customProcedure = "";

                //Subject 
                oDSQuantitiesTotalImportsImportQuantity.Subject = new ODSReportingODSQuantitiesTotalImportsImportQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                oDSQuantitiesTotalImportsImportQuantity.Quantity = new List<ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity>();

                var reportSubstanceList = (
                                       from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                                       join rs in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 9 && rs.country == company.country && rs.useType == company.useType && rs.subject == company.subject && rs.customProcedure == company.customProcedure) on sir.substanceId equals rs.idSubstance into listSub
                                       from ls in listSub.DefaultIfEmpty()

                                       select new
                                       {
                                           usetype = company.useType,
                                           subject = (company.useType != 15 ? string.Empty : company.subject),
                                           code = sir.Substances.code,
                                           quantity = (ls == null ? -1 : ls.quantity),
                                           virgin = sir.Substances.virgin,
                                           col = sir.col

                                       }

                                       ).OrderBy(p => p.col).ToList();

                foreach (var reportSubstance in reportSubstanceList)
                {

                    //Country
                    countryVal = company.code;
                    countryDesc = company.name.Trim();

                    //CustomProcedure
                    customProcedure = company.customProcedure;

                    //Subject
                    subjectUsetype = db.UseTypes.Where(p => p.id == reportSubstance.usetype).FirstOrDefault().usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity oDSQuantitiesTotalImportsImportQuantityQuantity = new ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity();
                    oDSQuantitiesTotalImportsImportQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalImportsImportQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.virgin == true)
                    {
                        substanceCode = reportSubstance.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.code + "(non-virgin)";
                    }
                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1 && reportSubstance.quantity != (decimal)-1.0000000)
                    {
                        if (subjectUsetype == Constants.cteUseTypeLaboratoryUsesText)
                        {
                            quantity = (reportSubstance.quantity).Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            quantity = ((int)reportSubstance.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }
                    oDSQuantitiesTotalImportsImportQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesTotalImportsImportQuantityQuantity.SubstanceCode.virgin = reportSubstance.virgin;
                    oDSQuantitiesTotalImportsImportQuantityQuantity.Value = quantity;

                    oDSQuantitiesTotalImportsImportQuantity.Quantity.Add(oDSQuantitiesTotalImportsImportQuantityQuantity);


                }

                oDSQuantitiesTotalImportsImportQuantity.Country.Value = countryVal;
                oDSQuantitiesTotalImportsImportQuantity.Country.desc = countryDesc;

                oDSQuantitiesTotalImportsImportQuantity.CustomsProcedure = customProcedure;

                oDSQuantitiesTotalImportsImportQuantity.Subject.usetype = subjectUsetype;
                oDSQuantitiesTotalImportsImportQuantity.Subject.Value = subjectValue;

                xml.ODSQuantities.TotalImports.ImportQuantity.Add(oDSQuantitiesTotalImportsImportQuantity);

            }
            xml.ODSQuantities.TotalImports.Comments = pODSReporting.table7Comments;
            //TotalStocks
            foreach (var stocks in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 12).Select(rs => new { rs.useType, rs.stocksDate }).Distinct().OrderBy(rs => rs.stocksDate).ToList())
            {
                ODSReportingODSQuantitiesTotalStocksStockQuantity oDSReportingODSQuantitiesTotalStocksStockQuantity = new ODSReportingODSQuantitiesTotalStocksStockQuantity();



                string date = "";

                //Subject 
                oDSReportingODSQuantitiesTotalStocksStockQuantity.Subject = new ODSReportingODSQuantitiesTotalStocksStockQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                oDSReportingODSQuantitiesTotalStocksStockQuantity.Quantity = new List<ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity>();

                var reportSubstanceList = (
                                      from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                                      join rs in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 12 && rs.useType == stocks.useType && rs.stocksDate == stocks.stocksDate) on sir.substanceId equals rs.idSubstance into listSub
                                      from ls in listSub.DefaultIfEmpty()

                                      select new
                                      {
                                          stocksDate = stocks.stocksDate,
                                          subject = (ls == null ? string.Empty : ls.subject),
                                          code = sir.Substances.code,
                                          quantity = (ls == null ? -1 : ls.quantity),
                                          virgin = sir.Substances.virgin,
                                          col = sir.col,
                                          usetype = stocks.useType,
                                          comment = (ls == null ? string.Empty : ls.comment)
                                      }

                                      ).OrderBy(p => p.col).ToList();

                foreach (var reportSubstance in reportSubstanceList)
                {
                    date = reportSubstance.stocksDate;

                    //Subject
                    subjectUsetype = db.UseTypes.Where(p => p.id == reportSubstance.usetype).FirstOrDefault().usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity oDSQuantitiesTotalStocksStockQuantityQuantity = new ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity();
                    oDSQuantitiesTotalStocksStockQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalStocksStockQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.virgin == true)
                    {
                        substanceCode = reportSubstance.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.code + "(non-virgin)";
                    }

                    oDSQuantitiesTotalStocksStockQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesTotalStocksStockQuantityQuantity.SubstanceCode.virgin = reportSubstance.virgin;

                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1 && reportSubstance.quantity != (decimal)-1.0000000)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }

                    var usetype = db.UseTypes.Where(p => p.id == reportSubstance.usetype).FirstOrDefault().usetype;
                    List<StocksData> r = db.StocksData.Where(sd => sd.code == pODSReporting.Companies.companyId
                                                                                    && sd.stockYear == (pODSReporting.transactionYear - 1).ToString() && sd.type == usetype
                                                                                    && sd.is_virgin == reportSubstance.virgin && sd.substance_name_form == substanceCode).ToList();

                    var previousYear = (r != null && r.Count > 0) ? r.Select(sd => sd.result).First().ToString() : "";

                    oDSQuantitiesTotalStocksStockQuantityQuantity.Value = quantity;
                    oDSQuantitiesTotalStocksStockQuantityQuantity.Description = reportSubstance.comment;

                    if (reportSubstance.stocksDate == "01-01")
                    {
                        oDSQuantitiesTotalStocksStockQuantityQuantity.stocksPrevYear = previousYear;
                    }

                    oDSReportingODSQuantitiesTotalStocksStockQuantity.Quantity.Add(oDSQuantitiesTotalStocksStockQuantityQuantity);
                }

                oDSReportingODSQuantitiesTotalStocksStockQuantity.date = date;
                oDSReportingODSQuantitiesTotalStocksStockQuantity.Subject.usetype = subjectUsetype;

                if(subjectUsetype == "Emissions from storage" || subjectUsetype == "Emissions from transport")
                    xml.ODSQuantities.TotalStocks.Emissions.Add(oDSReportingODSQuantitiesTotalStocksStockQuantity);
                else
                    xml.ODSQuantities.TotalStocks.StocksQuantity.Add(oDSReportingODSQuantitiesTotalStocksStockQuantity);

            }
            //ProducerStocks
            foreach (var stocks in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 6).Select(rs => new { rs.useType, rs.stocksDate }).Distinct().ToList())
            {
                ODSReportingODSQuantitiesProducerStocksStockQuantity oDSReportingODSQuantitiesProducerStocksStockQuantity = new ODSReportingODSQuantitiesProducerStocksStockQuantity();


                //Subject 
                oDSReportingODSQuantitiesProducerStocksStockQuantity.Subject = new ODSReportingODSQuantitiesProducerStocksStockQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";


                //Quantity
                oDSReportingODSQuantitiesProducerStocksStockQuantity.Quantity = new List<ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity>();

                var reportSubstanceList = (
                                     from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                                     join rs in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 6 && rs.useType == stocks.useType && rs.stocksDate == stocks.stocksDate) on sir.substanceId equals rs.idSubstance into listSub
                                     from ls in listSub.DefaultIfEmpty()

                                     select new
                                     {
                                         stocksDate = stocks.stocksDate,
                                         subject = (ls == null ? string.Empty : ls.subject),
                                         code = sir.Substances.code,
                                         quantity = (ls == null ? -1 : ls.quantity),
                                         virgin = sir.Substances.virgin,
                                         col = sir.col,
                                         usetype = stocks.useType,
                                         comment = (ls == null ? string.Empty : ls.comment)
                                     }

                                     ).OrderBy(p => p.col).ToList();

                foreach (var reportSubstance in reportSubstanceList)
                {
                    oDSReportingODSQuantitiesProducerStocksStockQuantity.date = reportSubstance.stocksDate;
                    //Subject
                    subjectUsetype = db.UseTypes.Where(p => p.id == reportSubstance.usetype).FirstOrDefault().usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity oDSQuantitiesProducerStocksStockQuantityQuantity = new ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity();
                    oDSQuantitiesProducerStocksStockQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesProducerStocksStockQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.virgin == true)
                    {
                        substanceCode = reportSubstance.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.code + "(non-virgin)";
                    }

                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1 && reportSubstance.quantity != (decimal)-1.0000000)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }
                    oDSQuantitiesProducerStocksStockQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesProducerStocksStockQuantityQuantity.SubstanceCode.virgin = reportSubstance.virgin;



                    oDSQuantitiesProducerStocksStockQuantityQuantity.Value = quantity;

                    oDSReportingODSQuantitiesProducerStocksStockQuantity.Quantity.Add(oDSQuantitiesProducerStocksStockQuantityQuantity);
                }
                oDSReportingODSQuantitiesProducerStocksStockQuantity.Subject.usetype = subjectUsetype;
                oDSReportingODSQuantitiesProducerStocksStockQuantity.Subject.Value = subjectValue;

                xml.ODSQuantities.ProducerStocks.StocksQuantity.Add(oDSReportingODSQuantitiesProducerStocksStockQuantity);

            }
            //SaleEUMarquet
            foreach (var company in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 8).Select(rs => new { rs.useType, rs.company, rs.subject, rs.col }).Distinct().OrderBy(rs => rs.col).ToList())
            {
                ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity oDSQuantitiesSalesEUMarketSaleEUQuantity = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity();

                //Company
                oDSQuantitiesSalesEUMarketSaleEUQuantity.Company = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompany();
                oDSQuantitiesSalesEUMarketSaleEUQuantity.Company.Country = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompanyCountry();
                string companyName = "";
                string companyAddress = "";
                string countryValue = "";
                string countryDesc = "";

                //Subject 
                oDSQuantitiesSalesEUMarketSaleEUQuantity.Subject = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                oDSQuantitiesSalesEUMarketSaleEUQuantity.Quantity = new List<ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity>();

                var reportSubstanceList = (
                                 from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                                 join rs in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 8 && rs.company == company.company && rs.useType == company.useType && rs.subject == company.subject) on sir.substanceId equals rs.idSubstance into listSub
                                 from ls in listSub.DefaultIfEmpty()

                                 select new
                                 {
                                     subject = (company.useType != 15 ? string.Empty : company.subject),
                                     code = sir.Substances.code,
                                     quantity = (ls == null ? -1 : ls.quantity),
                                     virgin = sir.Substances.virgin,
                                     col = sir.col,
                                     usetype = company.useType,
                                     comment = (ls == null ? string.Empty : ls.comment),
                                     companiesLazyId = company.company
                                 }

                                 ).OrderBy(p => p.col).ToList();

                foreach (var reportSubstance in reportSubstanceList)
                {

                    //Company
                    var companiesLazy = db.CompaniesLazy.Where(p => p.id == reportSubstance.companiesLazyId).FirstOrDefault();
                    companyName = companiesLazy.name;
                    companyAddress = companiesLazy.address;
                    countryValue = companiesLazy.Countries.code;
                    countryDesc = companiesLazy.Countries.name.Trim();

                    //Subject
                    subjectUsetype = db.UseTypes.Where(p => p.id == reportSubstance.usetype).FirstOrDefault().usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity oDSQuantitiesSalesEUMarketSaleEUQuantityQuantity = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity();
                    oDSQuantitiesSalesEUMarketSaleEUQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.virgin == true)
                    {
                        substanceCode = reportSubstance.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.code + "(non-virgin)";
                    }
                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1 && reportSubstance.quantity != (decimal)-1.0000000)
                    {
                        if (subjectUsetype == Constants.cteUseTypeLabUseText)
                        {
                            quantity = (reportSubstance.quantity).Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            quantity = ((int)reportSubstance.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }
                    oDSQuantitiesSalesEUMarketSaleEUQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesSalesEUMarketSaleEUQuantityQuantity.SubstanceCode.virgin = reportSubstance.virgin;

                    oDSQuantitiesSalesEUMarketSaleEUQuantityQuantity.Value = quantity;

                    oDSQuantitiesSalesEUMarketSaleEUQuantity.Quantity.Add(oDSQuantitiesSalesEUMarketSaleEUQuantityQuantity);
                }
                oDSQuantitiesSalesEUMarketSaleEUQuantity.Company.CompanyName = companyName;
                oDSQuantitiesSalesEUMarketSaleEUQuantity.Company.CompanyAddress = companyAddress;
                oDSQuantitiesSalesEUMarketSaleEUQuantity.Company.Country.Value = countryValue;
                oDSQuantitiesSalesEUMarketSaleEUQuantity.Company.Country.desc = countryDesc;

                oDSQuantitiesSalesEUMarketSaleEUQuantity.Subject.usetype = subjectUsetype;
                oDSQuantitiesSalesEUMarketSaleEUQuantity.Subject.Value = subjectValue;

                xml.ODSQuantities.SalesEUMarket.SaleEUQuantity.Add(oDSQuantitiesSalesEUMarketSaleEUQuantity);

            }
            //ExportFromEU
            foreach (var country in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 2).Select(rs => new { rs.country, rs.Countries.code, rs.Countries.name, rs.subject, rs.useType, rs.customProcedure, rs.col }).Distinct().OrderBy(rs => rs.col).ToList())
            {
                ODSReportingODSQuantitiesExportFromEUExportQuantity oDSReportingODSQuantitiesExportFromEUExportQuantity = new ODSReportingODSQuantitiesExportFromEUExportQuantity();

                //Company
                oDSReportingODSQuantitiesExportFromEUExportQuantity.Country = new ODSReportingODSQuantitiesExportFromEUExportQuantityCountry();

                string countryValue = "";
                string countryDesc = "";

                //Subject 
                oDSReportingODSQuantitiesExportFromEUExportQuantity.Subject = new ODSReportingODSQuantitiesExportFromEUExportQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Customprocedure
                string customProcedure = "";

                //Quantity
                oDSReportingODSQuantitiesExportFromEUExportQuantity.Quantity = new List<ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity>();

                var reportSubstanceList = (
                                from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                                join rs in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 2 && rs.country == country.country && rs.subject == country.subject && rs.useType == country.useType && rs.customProcedure == country.customProcedure) on sir.substanceId equals rs.idSubstance into listSub
                                from ls in listSub.DefaultIfEmpty()

                                select new
                                {
                                    subject = (country.useType != 15 ? string.Empty : country.subject),
                                    code = sir.Substances.code,
                                    quantity = (ls == null ? -1 : ls.quantity),
                                    virgin = sir.Substances.virgin,
                                    col = sir.col,
                                    usetype = country.useType,
                                    comment = (ls == null ? string.Empty : ls.comment),
                                    customProcedure = country.customProcedure,
                                    countryName = country.name,
                                    countryCode = country.code
                                }

                                ).OrderBy(p => p.col).ToList();

                foreach (var reportSubstance in reportSubstanceList)
                {

                    //Country                   
                    countryValue = reportSubstance.countryCode;
                    countryDesc = reportSubstance.countryName.Trim();

                    //Subject
                    subjectUsetype = db.UseTypes.Where(p => p.id == reportSubstance.usetype).FirstOrDefault().usetype;
                    subjectValue = reportSubstance.subject;

                    //CustomProcedure
                    customProcedure = reportSubstance.customProcedure;

                    //Quantity
                    ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity oDSQuantitiesExportFromEUExportQuantityQuantity = new ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity();
                    oDSQuantitiesExportFromEUExportQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesExportFromEUExportQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.virgin == true)
                    {
                        substanceCode = reportSubstance.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.code + "(non-virgin)";
                    }

                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1 && reportSubstance.quantity != (decimal)-1.0000000)
                    {
                        if (subjectUsetype == Constants.cteUseTypeLaboratoryUsesText)
                        { 
                            quantity = (reportSubstance.quantity).Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            quantity = ((int)reportSubstance.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }

                    oDSQuantitiesExportFromEUExportQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesExportFromEUExportQuantityQuantity.SubstanceCode.virgin = reportSubstance.virgin;
                    
                    oDSQuantitiesExportFromEUExportQuantityQuantity.Value = quantity;

                    oDSReportingODSQuantitiesExportFromEUExportQuantity.Quantity.Add(oDSQuantitiesExportFromEUExportQuantityQuantity);
                }
                oDSReportingODSQuantitiesExportFromEUExportQuantity.CustomsProcedure = customProcedure;
                oDSReportingODSQuantitiesExportFromEUExportQuantity.Country.Value = countryValue;
                oDSReportingODSQuantitiesExportFromEUExportQuantity.Country.desc = countryDesc;
                oDSReportingODSQuantitiesExportFromEUExportQuantity.Subject.usetype = subjectUsetype;
                oDSReportingODSQuantitiesExportFromEUExportQuantity.Subject.Value = subjectValue;

                xml.ODSQuantities.ExportFromEU.ExportQuantity.Add(oDSReportingODSQuantitiesExportFromEUExportQuantity);

            }
            xml.ODSQuantities.ExportFromEU.Comments = pODSReporting.table11Comments;
            //PauFdst
            foreach (ProcessByQyt paufdst in db.ProcessByQyt.Where(pbq => pbq.idODSReporting == pODSReporting.idODSReporting).ToList())
            {
                ODSReportingODSQuantitiesPauFdstProcessQuantity reportingODSQuantitiesPauFdstProcessQuantity = new ODSReportingODSQuantitiesPauFdstProcessQuantity();
                reportingODSQuantitiesPauFdstProcessQuantity.Process = new ODSReportingODSQuantitiesPauFdstProcessQuantityProcess();

                reportingODSQuantitiesPauFdstProcessQuantity.Process.code = paufdst.Process.shortdesc;
                reportingODSQuantitiesPauFdstProcessQuantity.Process.comment = paufdst.comment;
                reportingODSQuantitiesPauFdstProcessQuantity.Process.containment = paufdst.containment;
                reportingODSQuantitiesPauFdstProcessQuantity.Process.alternatives = paufdst.alternatives;
                reportingODSQuantitiesPauFdstProcessQuantity.Process.substance = paufdst.Process.SubstanceCode;
                reportingODSQuantitiesPauFdstProcessQuantity.Process.Value = paufdst.Process.description;

                reportingODSQuantitiesPauFdstProcessQuantity.Emissions = new List<ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity>();

                var reportSubstanceProcessList = (
                               from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                               join rs in db.ReportSubstancesProcess.Where(rsp => rsp.idProcessByQty == paufdst.id && rsp.idSection == 5) on sir.substanceId equals rs.idSubstance into listSub
                               from ls in listSub.DefaultIfEmpty()

                               select new
                               {
                                   estimatedQuantity = (ls == null ? null : ls.estimatedQuantity),
                                   code = sir.Substances.code,
                                   quantity = (ls == null ? -1 : ls.quantity),
                                   virgin = sir.Substances.virgin,
                                   col = sir.col
                               }

                               ).OrderBy(p => p.col).ToList();

                foreach (var reportSubstaceProcess in reportSubstanceProcessList)
                {
                    ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity = new ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity();
                    reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity.SubstanceCode = new ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityEmissionsSubstanceCode();
                    var substanceCode = "";
                    if (reportSubstaceProcess.virgin == true)
                    {
                        substanceCode = reportSubstaceProcess.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstaceProcess.code + "(non-virgin)";
                    }
                    reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity.SubstanceCode.Value = substanceCode;
                    reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity.SubstanceCode.virgin = reportSubstaceProcess.virgin;

                    var emissionsValue = "";
                    //-1 is a value like the null
                    if (reportSubstaceProcess.quantity != null && reportSubstaceProcess.quantity != -1 && reportSubstaceProcess.quantity != (decimal)-1.0000000)
                    {
                        emissionsValue = ((int)reportSubstaceProcess.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }

                    /*var emissionsEstimatedValue = "";
                    //-1 is a value like the null
                    if (reportSubstaceProcess.estimatedQuantity != null && reportSubstaceProcess.estimatedQuantity != -1 && reportSubstaceProcess.estimatedQuantity != (decimal)-1.0000000)
                    {
                        emissionsEstimatedValue = ((int)reportSubstaceProcess.estimatedQuantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }*/

                    reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity.Value = emissionsValue;
                    //reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity.EstimatedValue = emissionsEstimatedValue;

                    reportingODSQuantitiesPauFdstProcessQuantity.Emissions.Add(reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity);


                }

                reportingODSQuantitiesPauFdstProcessQuantity.MakeUp = new List<ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity>();
                var reportSubstancePAUList = (
                              from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                              join rs in db.ReportSubstancesProcess.Where(rsp => rsp.idProcessByQty == paufdst.id && rsp.idSection == 4) on sir.substanceId equals rs.idSubstance into listSub
                              from ls in listSub.DefaultIfEmpty()

                              select new
                              {
                                  estimatedQuantity = (ls == null ? null : ls.estimatedQuantity),
                                  code = sir.Substances.code,
                                  quantity = (ls == null ? -1 : ls.quantity),
                                  virgin = sir.Substances.virgin,
                                  col = sir.col
                              }

                              ).OrderBy(p => p.col).ToList();

                foreach (var reportSubstaceProcess in reportSubstancePAUList)
                {
                    ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity = new ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity();
                    reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity.SubstanceCode = new ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityMakeUpSubstanceCode();
                    var substanceCode = "";
                    if (reportSubstaceProcess.virgin == true)
                    {
                        substanceCode = reportSubstaceProcess.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstaceProcess.code + "(non-virgin)";
                    }
                    reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity.SubstanceCode.Value = substanceCode;
                    reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity.SubstanceCode.virgin = reportSubstaceProcess.virgin;

                    var makeUpValue = "";
                    //-1 is like null
                    if (reportSubstaceProcess.quantity != null && reportSubstaceProcess.quantity != -1 && reportSubstaceProcess.quantity != (decimal)-1.0000000)
                    {
                        makeUpValue = ((int)reportSubstaceProcess.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }

                    /*var makeUpEstimatedValue = "";
                    //-1 is like null
                    if (reportSubstaceProcess.estimatedQuantity != null && reportSubstaceProcess.estimatedQuantity != -1 && reportSubstaceProcess.estimatedQuantity != (decimal)-1.0000000)
                    {
                        makeUpEstimatedValue = ((int)reportSubstaceProcess.estimatedQuantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }*/
                    reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity.Value = makeUpValue;
                    //reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity.EstimatedValue = makeUpEstimatedValue;

                    reportingODSQuantitiesPauFdstProcessQuantity.MakeUp.Add(reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity);
                }


                xml.ODSQuantities.PauFdst.ProcessQuantity.Add(reportingODSQuantitiesPauFdstProcessQuantity);
                //xml.ODSQuantities.PauFdst.Comments = odsReporting.PauFdstcomments;

            }
            xml.ODSQuantities.PauFdst.Comments = pODSReporting.PauFdstcomments; //saving comments written in #txtPauFsdtComments with or without data on the table
            xml.ODSQuantities.UseWithinReporting = "";

            //Destruction
            foreach (var destruction in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 1).Select(rs => new { rs.destructionCode, rs.subject, rs.col }).Distinct().OrderBy(rs => rs.col).ToList())
            {
                ODSReportingODSQuantitiesDestructionDestructionQuantity oDSReportingODSQuantitiesDestructionDestructionQuantity = new ODSReportingODSQuantitiesDestructionDestructionQuantity();



                //DestructionTech 
                oDSReportingODSQuantitiesDestructionDestructionQuantity.DestructionTechnology = new ODSReportingODSQuantitiesDestructionDestructionQuantityDestructionTechnology();

                string destructionTech = "";
                string destructionTechCode = "";

                //Quantity
                oDSReportingODSQuantitiesDestructionDestructionQuantity.Quantity = new List<ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity>();

                var reportSubstanceList = (
                            from sir in db.SubstancesInReport.Where(p => p.reportId == pODSReporting.idODSReporting)
                            join rs in db.ReportSubstances.Where(rs => rs.idODSReporting == pODSReporting.idODSReporting && rs.idSection == 1 && rs.destructionCode == destruction.destructionCode && rs.subject == destruction.subject) on sir.substanceId equals rs.idSubstance into listSub
                            from ls in listSub.DefaultIfEmpty()

                            select new
                            {
                                estimatedQuantity = (ls == null ? null : ls.estimatedQuantity),
                                code = sir.Substances.code,
                                quantity = (ls == null ? -1 : ls.quantity),
                                byP = (ls == null ? -1 : ls.DestructionByq),
                                eq = (ls == null ? -1 : ls.DestructionEq),
                                virgin = sir.Substances.virgin,
                                col = sir.col,
                                destructionTechs_code = destruction.destructionCode,
                                subject = (ls == null && destruction.destructionCode != 12 ? string.Empty : destruction.subject),
                                emissions = ls.Table14Emissions,
                                emissionsComment = ls.Table14EmissionsComment
                            }

                            ).OrderBy(p => p.col).ToList();

                foreach (var reportSubstance in reportSubstanceList)
                {

                    //Subject
                    var destTech = db.DestructionTechs.Where(p => p.id == reportSubstance.destructionTechs_code).FirstOrDefault();
                    destructionTechCode = destTech.code;

                    if (destTech.code == "other")
                    {

                        destructionTech = reportSubstance.subject;
                    }
                    else
                    {
                        destructionTech = destTech.desc;
                    }


                    //Quantity
                    ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity = new ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity();
                    oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesDestructionDestructionQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.virgin == true)
                    {
                        substanceCode = reportSubstance.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.code + "(non-virgin)";
                    }

                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1 && reportSubstance.quantity != (decimal)-1.0000000)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }

                    var emissions = "";
                    if (reportSubstance.emissions != null && reportSubstance.emissions != -1 && reportSubstance.emissions != (decimal)-1.0000000)
                    {
                        emissions = (reportSubstance.emissions).Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }

                    var byP = "";
                    if (reportSubstance.byP != null && reportSubstance.byP != -1 && reportSubstance.byP != (decimal)-1.0000000)
                    {
                        byP = ((int)reportSubstance.byP).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }

                    var eq = "";
                    if (reportSubstance.eq != null && reportSubstance.eq != -1 && reportSubstance.eq != (decimal)-1.0000000)
                    {
                        eq = ((int)reportSubstance.eq).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    }

                    oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.SubstanceCode.virgin = reportSubstance.virgin;

                    oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.Value = quantity;
                    oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.Table14Emissions = emissions;
                    //oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.Table14EmissionsComment = reportSubstance.emissionsComment != null ? reportSubstance.emissionsComment : "";
                    oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.ByP = byP;
                    oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.Eq = eq;

                    oDSReportingODSQuantitiesDestructionDestructionQuantity.Quantity.Add(oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity);
                }


                oDSReportingODSQuantitiesDestructionDestructionQuantity.DestructionTechnology.Value = destructionTech;
                oDSReportingODSQuantitiesDestructionDestructionQuantity.DestructionTechnology.code = destructionTechCode;

                xml.ODSQuantities.Destruction.DestructionQuantity.Add(oDSReportingODSQuantitiesDestructionDestructionQuantity);

            }

            xml.ODSQuantities.Destruction.Comments = pODSReporting.Table14Comments;
            string comments = "";
            if (pODSReporting.comments != "" && pODSReporting.comments != null)
            {
                comments = pODSReporting.comments;
            }
            xml.Comments = comments;

            MemoryStream stream = new MemoryStream();
            XmlSerializer serializer = new XmlSerializer(typeof(Models.ODSReporting));
            serializer.Serialize(stream, xml);
            stream.Position = 0;            
            return stream;
        }

        private MemoryStream generateNILReport(ODSEntities.ODSReporting pODSReporting)
        {
            Models.Reporting gXML = new Models.Reporting();
            Models.Reporting xml = new Models.Reporting();
            xml.NoNamespaceSchemaLocation = ConfigurationManager.AppSettings["NILXSD"];
            XmlSerializer serializer = new XmlSerializer(typeof(Models.Reporting));
            xml.GeneralReportData = new ReportingGeneralReportData();
            xml.obligation = ConfigurationManager.AppSettings["OBLIGATION"];
            
            xml.type = "ods";
            xml.GeneralReportData.status = pODSReporting.M_Status.status;
            xml.GeneralReportData.lang = "en";

            xml.GeneralReportData.Company = new ReportingGeneralReportDataCompany();
            xml.GeneralReportData.Company.status = pODSReporting.Companies.M_Status.status;
            xml.GeneralReportData.Company.CompanyId = pODSReporting.Companies.companyId;
            xml.GeneralReportData.Company.CompanyName = pODSReporting.Companies.name;

            xml.GeneralReportData.Company.PostalAddress = new ReportingGeneralReportDataCompanyPostalAddress();

            xml.GeneralReportData.Company.PostalAddress.StreetAddress = pODSReporting.Companies.address;
            xml.GeneralReportData.Company.PostalAddress.City = pODSReporting.Companies.city;
            xml.GeneralReportData.Company.PostalAddress.Region = pODSReporting.Companies.region.Trim();
            xml.GeneralReportData.Company.PostalAddress.PostalCode = pODSReporting.Companies.postalCode;

            xml.GeneralReportData.Company.Country = new ReportingGeneralReportDataCompanyCountry();

            xml.GeneralReportData.Company.Country.Value = pODSReporting.Companies.Countries.code;
            xml.GeneralReportData.Company.Country.desc = pODSReporting.Companies.Countries.name;

            foreach (ContactInfo contactInfo in db.ContactInfo.Where(ci => ci.idODSReporting == pODSReporting.idODSReporting).ToList())
            {
                ReportingGeneralReportDataCompanyContactInfo oDSReportingContactInfo = new ReportingGeneralReportDataCompanyContactInfo();
                oDSReportingContactInfo.ContactPerson = contactInfo.ContactPerson;
                oDSReportingContactInfo.Email = contactInfo.Email;
                oDSReportingContactInfo.FaxNumber = contactInfo.FaxNumber;
                oDSReportingContactInfo.Telephone = contactInfo.Telephone;

                xml.GeneralReportData.Company.ContactInfo.Add(oDSReportingContactInfo);
            }

            xml.GeneralReportData.Company.EoriCode = pODSReporting.Companies.EoriCode;
            xml.GeneralReportData.Company.VatCode = pODSReporting.Companies.VatCode;
            xml.GeneralReportData.Company.NoReporting = ((bool)pODSReporting.actor_NoReporting);

            string submissionDate = "";
            if (((DateTime?)pODSReporting.submissionDate).ToString() != null && ((DateTime?)pODSReporting.submissionDate).ToString() != "")
            {
                submissionDate = ((DateTime)pODSReporting.submissionDate).ToString("yyyy-MM-dd");
            }

            xml.GeneralReportData.SubmissionDate = submissionDate;

            xml.GeneralReportData.TransactionYear = new ReportingGeneralReportDataTransactionYear();
            xml.GeneralReportData.TransactionYear.valid = ((bool)pODSReporting.transactionYear_valid);
            xml.GeneralReportData.TransactionYear.Value = ((ushort)pODSReporting.transactionYear);

            xml.GeneralReportData.Comments = pODSReporting.comments;
            MemoryStream stream = new MemoryStream();

            serializer.Serialize(stream, xml);
            stream.Position = 0;
            return stream;
        }

    }

}