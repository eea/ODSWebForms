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
           Models.ODSReporting gXML = new Models.ODSReporting();
            ODSEntities.ODSReporting odsReporting = db.ODSReporting.Find(pid);
           
            //long idReporting = 25;
            //List<ODSEntities.ODSReporting> odsReportings = db.ODSReporting.Where(odsr => odsr.idODSReporting == idReporting).ToList();
            Models.ODSReporting xml = new Models.ODSReporting();
            XmlSerializer serializer = new XmlSerializer(typeof(Models.ODSReporting));

            //
            xml.NoNamespaceSchemaLocation = ((bool)odsReporting.actor_NoReporting)? ConfigurationManager.AppSettings["NILXSD"]: ConfigurationManager.AppSettings["ODSXSD"];


            // Create GeneralReportData
            xml.GeneralReportData = new Models.ODSReportingGeneralReportData();

            xml.GeneralReportData.status = odsReporting.M_Status.status;
            xml.GeneralReportData.lang = "en";

            xml.GeneralReportData.Company = new Models.ODSReportingGeneralReportDataCompany();
            xml.GeneralReportData.Company.status = odsReporting.Companies.M_Status.status;
            xml.GeneralReportData.Company.CompanyId = odsReporting.Companies.companyId;
            xml.GeneralReportData.Company.CompanyName = odsReporting.Companies.name;

            xml.GeneralReportData.Company.PostalAddress = new Models.ODSReportingGeneralReportDataCompanyPostalAddress();

            xml.GeneralReportData.Company.PostalAddress.StreetAddress = odsReporting.Companies.address;
            xml.GeneralReportData.Company.PostalAddress.City = odsReporting.Companies.city;
            xml.GeneralReportData.Company.PostalAddress.Region = odsReporting.Companies.region.Trim();
            xml.GeneralReportData.Company.PostalAddress.PostalCode = odsReporting.Companies.postalCode;

            xml.GeneralReportData.Company.Country = new Models.ODSReportingGeneralReportDataCompanyCountry();

            xml.GeneralReportData.Company.Country.Value = odsReporting.Companies.Countries.code;
            xml.GeneralReportData.Company.Country.desc = odsReporting.Companies.Countries.name;

            
            foreach (ContactInfo contactInfo in db.ContactInfo.Where(ci => ci.idODSReporting == odsReporting.idODSReporting).ToList())
            {
                ODSReportingGeneralReportDataCompanyContactInfo contacInfoXML = new ODSReportingGeneralReportDataCompanyContactInfo();
                contacInfoXML.ContactPerson = contactInfo.ContactPerson;
                contacInfoXML.FaxNumber = contactInfo.FaxNumber;
                contacInfoXML.Email = contactInfo.Email;
                contacInfoXML.Telephone = contactInfo.Telephone;


                xml.GeneralReportData.Company.ContactInfo.Add(contacInfoXML); //add data to the ContactInfo
            }
            xml.GeneralReportData.Company.EoriCode = odsReporting.Companies.EoriCode;
            xml.GeneralReportData.Company.VatCode = odsReporting.Companies.VatCode;

            xml.GeneralReportData.Company.Actor = new ODSReportingGeneralReportDataCompanyActor();

            xml.GeneralReportData.Company.Actor.NoReporting = ((bool)odsReporting.actor_NoReporting);
            xml.GeneralReportData.Company.Actor.Producer = ((bool)odsReporting.actor_Producer);
            xml.GeneralReportData.Company.Actor.Importer = ((bool)odsReporting.actor_Importer);
            xml.GeneralReportData.Company.Actor.Exporter = ((bool)odsReporting.actor_Exporter);
            xml.GeneralReportData.Company.Actor.ProcessAgent = ((bool)odsReporting.actor_ProcessAgent);
            xml.GeneralReportData.Company.Actor.Feedstock = ((bool)odsReporting.actorFeedstock);
            xml.GeneralReportData.Company.Actor.Destruction = ((bool)odsReporting.actor_Destruction);

            string submissionDate = "";
            if(((DateTime?)odsReporting.submissionDate).ToString() != null && ((DateTime?)odsReporting.submissionDate).ToString() != "")
            {
                submissionDate = ((DateTime)odsReporting.submissionDate).ToString("yyyy-MM-dd");
            }
                
            xml.GeneralReportData.SubmissionDate = submissionDate;

            xml.GeneralReportData.TransactionYear = new Models.ODSReportingGeneralReportDataTransactionYear();

            xml.GeneralReportData.TransactionYear.valid = ((bool)odsReporting.transactionYear_valid);
            xml.GeneralReportData.TransactionYear.Value = odsReporting.transactionYear.ToString();
            
            //ODSSubstances

            foreach (SubstancesInReport reportSubstances in db.SubstancesInReport.Where(sir => sir.reportId == odsReporting.idODSReporting).OrderBy(sir => sir.col).ToList())
            {
                ODSReportingSubstance reportingSubstanceXML = new ODSReportingSubstance();

                var substanceCode = "";
                if(reportSubstances.Substances.virgin == true)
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
            
            foreach (var useType in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 10).Select(rs => new { rs.useType, rs.subject, rs.col}).Distinct().OrderBy(rs => rs.col).ToList())
            {
                ODSReportingODSQuantitiesTotalProductionProductionQuantity oDSReportingODSQuantitiesTotalProduction = new ODSReportingODSQuantitiesTotalProductionProductionQuantity();
                oDSReportingODSQuantitiesTotalProduction.Subject = new ODSReportingODSQuantitiesTotalProductionProductionQuantitySubject();
                string ut = "";
                string utod = "";
                oDSReportingODSQuantitiesTotalProduction.Quantity = new List<ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity>();

                foreach (ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 10 && rs.useType == useType.useType && rs.subject == useType.subject).ToList())
                {

                    ut = reportSubstances.UseTypes.usetype;
                    utod = reportSubstances.subject;



                    ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity = new ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity();
                    oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantitySubstanceCode();
                    

                   // foreach (ReportSubstances reportSubstances2 in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 3 && rs.useType == reportSubstances.useType).ToList())
                    //{

                        var substanceCode = "";
                        if (reportSubstances.Substances.virgin == true)
                        {
                            substanceCode = reportSubstances.Substances.code + "(virgin)";
                        }
                        else
                        {
                            substanceCode = reportSubstances.Substances.code + "(non-virgin)";
                        }

                        var quantity = "";
                        if (reportSubstances.quantity != null && reportSubstances.quantity != -1)
                        {
                            quantity = ((int)reportSubstances.quantity).ToString();
                        }
                        oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity.SubstanceCode.Value = substanceCode;
                        oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;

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

            //IndustrialRationalisation

            foreach (var company in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 3).Select(rs => new { rs.useType, rs.company, rs.subject, rs.col}).Distinct().OrderBy(rs => rs.col).ToList())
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

                foreach (ReportSubstances reportSubstance in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 3 && rs.company == company.company && rs.useType == company.useType && rs.subject == company.subject).ToList())
                {

                    companyName = reportSubstance.CompaniesLazy1.name;
                    companyAddress = reportSubstance.CompaniesLazy1.address;
                    countryValue = reportSubstance.CompaniesLazy1.Countries.code;
                    countryDesc = reportSubstance.CompaniesLazy1.Countries.name.Trim();

                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity();

                        var substanceCode = "";
                        if (reportSubstance.Substances.virgin == true)
                        {
                            substanceCode = reportSubstance.Substances.code + "(virgin)";
                        }
                        else
                        {
                            substanceCode = reportSubstance.Substances.code + "(non-virgin)";
                        }

                        var quantity = "";
                        if (reportSubstance.quantity != null && reportSubstance.quantity != -1)
                        {
                            quantity = ((int)reportSubstance.quantity).ToString();
                        }
                        oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity.SubstanceCode.Value = substanceCode;
                        oDSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;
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

            }

            //RecycledReclaimed

            foreach (int useType in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 7).Select(rs => rs.useType).Distinct().ToList())
            {
                ODSReportingODSQuantitiesRecycledReclaimedQuantity oDSQuantitiesRecycledReclaimedQuantity = new ODSReportingODSQuantitiesRecycledReclaimedQuantity();

                //Subject 
                oDSQuantitiesRecycledReclaimedQuantity.Subject = new ODSReportingODSQuantitiesRecycledReclaimedQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                oDSQuantitiesRecycledReclaimedQuantity.Quantity = new List<ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 7 && rs.useType == useType).ToList())
                {
                    
                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity oDSQuantitiesRecycledReclaimedQuantityQuantity = new ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity();

                    oDSQuantitiesRecycledReclaimedQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantitySubstanceCode();
                    var substanceCode = "";
                    if (reportSubstance.Substances.virgin == true)
                    {
                        substanceCode = reportSubstance.Substances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.Substances.code + "(non-virgin)";
                    }
                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }
                    oDSQuantitiesRecycledReclaimedQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesRecycledReclaimedQuantityQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;
                    oDSQuantitiesRecycledReclaimedQuantityQuantity.Value = quantity;

                    oDSQuantitiesRecycledReclaimedQuantity.Quantity.Add(oDSQuantitiesRecycledReclaimedQuantityQuantity);


                }
                
                oDSQuantitiesRecycledReclaimedQuantity.Subject.usetype = subjectUsetype;
                oDSQuantitiesRecycledReclaimedQuantity.Subject.Value = subjectValue;

                xml.ODSQuantities.RecycledReclaimed.Add(oDSQuantitiesRecycledReclaimedQuantity);

            }

            //TotalRecived

            foreach (var company in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 11).Select(rs => new { rs.useType, rs.company, rs.subject, rs.col }).Distinct().OrderBy(rs => rs.col).ToList())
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

                foreach (ReportSubstances reportSubstance in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 11 && rs.company == company.company && rs.useType == company.useType && rs.subject == company.subject).ToList())
                {

                    companyName = reportSubstance.CompaniesLazy1.name;
                    companyAddress = reportSubstance.CompaniesLazy1.address;
                    countryValue = reportSubstance.CompaniesLazy1.Countries.code;
                    countryDesc = reportSubstance.CompaniesLazy1.Countries.name.Trim();

                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity oDSQuantitiesTotalRecievedCompanyQuantityQuantity = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity();
                    oDSQuantitiesTotalRecievedCompanyQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.Substances.virgin == true)
                    {
                        substanceCode = reportSubstance.Substances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.Substances.code + "(non-virgin)";
                    }
                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }
                    oDSQuantitiesTotalRecievedCompanyQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesTotalRecievedCompanyQuantityQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;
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
            
            foreach (var company in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 9).Select(rs => new { rs.useType, rs.country, rs.subject, rs.customProcedure, rs.col }).Distinct().OrderBy(rs => rs.col).ToList())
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

                foreach (ReportSubstances reportSubstance in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 9 && rs.country == company.country && rs.useType == company.useType && rs.subject == company.subject && rs.customProcedure == company.customProcedure).ToList())
                {

                    //Country
                    countryVal = reportSubstance.Countries.code;
                    countryDesc = reportSubstance.Countries.name.Trim();

                    //CustomProcedure
                    customProcedure = reportSubstance.customProcedure;

                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity oDSQuantitiesTotalImportsImportQuantityQuantity = new ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity();
                    oDSQuantitiesTotalImportsImportQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalImportsImportQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.Substances.virgin == true)
                    {
                        substanceCode = reportSubstance.Substances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.Substances.code + "(non-virgin)";
                    }
                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }
                    oDSQuantitiesTotalImportsImportQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesTotalImportsImportQuantityQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;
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

            //TotalStocks

            foreach (var stocks in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 12).Select(rs => new { rs.useType, rs.stocksDate}).Distinct().OrderBy(rs => rs.stocksDate).ToList())
            {
                ODSReportingODSQuantitiesTotalStocksStockQuantity oDSReportingODSQuantitiesTotalStocksStockQuantity = new ODSReportingODSQuantitiesTotalStocksStockQuantity();



                string date = "";

                //Subject 
                oDSReportingODSQuantitiesTotalStocksStockQuantity.Subject = new ODSReportingODSQuantitiesTotalStocksStockQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                oDSReportingODSQuantitiesTotalStocksStockQuantity.Quantity = new List<ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 12 && rs.useType == stocks.useType && rs.stocksDate == stocks.stocksDate).ToList())
                {
                    date = reportSubstance.stocksDate;

                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity oDSQuantitiesTotalStocksStockQuantityQuantity = new ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity();
                    oDSQuantitiesTotalStocksStockQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalStocksStockQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.Substances.virgin == true)
                    {
                        substanceCode = reportSubstance.Substances.code + " (virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.Substances.code + " (non-virgin)";
                    }

                    oDSQuantitiesTotalStocksStockQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesTotalStocksStockQuantityQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;

                    var quantity = "";
                    if(reportSubstance.quantity != null && reportSubstance.quantity != -1)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }

                    List<StocksData> r = db.StocksData.Where(sd => sd.code == odsReporting.Companies.companyId
                                                                                    && sd.stockYear == (odsReporting.transactionYear - 1).ToString() && sd.type == reportSubstance.UseTypes.usetype
                                                                                    && sd.is_virgin == reportSubstance.Substances.virgin && sd.substance_name_form == substanceCode).ToList();

                    var previousYear = (r!=null && r.Count > 0)? r.Select(sd => sd.result).First().ToString(): "";

                    oDSQuantitiesTotalStocksStockQuantityQuantity.Value = quantity;
                    oDSQuantitiesTotalStocksStockQuantityQuantity.Description = reportSubstance.comment;

                    if (reportSubstance.stocksDate == "01-01") {
                        oDSQuantitiesTotalStocksStockQuantityQuantity.stocksPrevYear = previousYear;
                    }

                    oDSReportingODSQuantitiesTotalStocksStockQuantity.Quantity.Add(oDSQuantitiesTotalStocksStockQuantityQuantity);
                }

                oDSReportingODSQuantitiesTotalStocksStockQuantity.date = date;
                oDSReportingODSQuantitiesTotalStocksStockQuantity.Subject.usetype = subjectUsetype;

                xml.ODSQuantities.TotalStocks.StocksQuantity.Add(oDSReportingODSQuantitiesTotalStocksStockQuantity);

            }


            //ProducerStocks

            foreach (var stocks in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 6).Select(rs => new { rs.useType, rs.stocksDate }).Distinct().ToList())
            {
                ODSReportingODSQuantitiesProducerStocksStockQuantity oDSReportingODSQuantitiesProducerStocksStockQuantity = new ODSReportingODSQuantitiesProducerStocksStockQuantity();


                //Subject 
                oDSReportingODSQuantitiesProducerStocksStockQuantity.Subject = new ODSReportingODSQuantitiesProducerStocksStockQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";


                //Quantity
                oDSReportingODSQuantitiesProducerStocksStockQuantity.Quantity = new List<ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 6 && rs.useType == stocks.useType && rs.stocksDate == stocks.stocksDate).ToList())
                {
                    oDSReportingODSQuantitiesProducerStocksStockQuantity.date = reportSubstance.stocksDate;
                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity oDSQuantitiesProducerStocksStockQuantityQuantity = new ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity();
                    oDSQuantitiesProducerStocksStockQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesProducerStocksStockQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.Substances.virgin == true)
                    {
                        substanceCode = reportSubstance.Substances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.Substances.code + "(non-virgin)";
                    }

                    var quantity = "";
                    if ( reportSubstance.quantity != null && reportSubstance.quantity != -1)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }
                    oDSQuantitiesProducerStocksStockQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesProducerStocksStockQuantityQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;



                    oDSQuantitiesProducerStocksStockQuantityQuantity.Value = quantity;

                    oDSReportingODSQuantitiesProducerStocksStockQuantity.Quantity.Add(oDSQuantitiesProducerStocksStockQuantityQuantity);
                }
                oDSReportingODSQuantitiesProducerStocksStockQuantity.Subject.usetype = subjectUsetype;
                oDSReportingODSQuantitiesProducerStocksStockQuantity.Subject.Value = subjectValue;

                xml.ODSQuantities.ProducerStocks.StocksQuantity.Add(oDSReportingODSQuantitiesProducerStocksStockQuantity);

            }


            //SaleEUMarquet

            foreach (var company in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 8).Select(rs => new { rs.useType, rs.company, rs.subject, rs.col }).Distinct().OrderBy(rs => rs.col).ToList())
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

                foreach (ReportSubstances reportSubstance in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 8 && rs.company == company.company && rs.useType == company.useType && rs.subject == company.subject ).ToList())
                {

                    //Company
                    companyName = reportSubstance.CompaniesLazy1.name;
                    companyAddress = reportSubstance.CompaniesLazy1.address;
                    countryValue = reportSubstance.CompaniesLazy1.Countries.code;
                    countryDesc = reportSubstance.CompaniesLazy1.Countries.name.Trim();

                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity oDSQuantitiesSalesEUMarketSaleEUQuantityQuantity = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity();
                    oDSQuantitiesSalesEUMarketSaleEUQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.Substances.virgin == true)
                    {
                        substanceCode = reportSubstance.Substances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.Substances.code + "(non-virgin)";
                    }
                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1 )
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }
                    oDSQuantitiesSalesEUMarketSaleEUQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesSalesEUMarketSaleEUQuantityQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;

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

            foreach (var country in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 2).Select(rs => new { rs.country, rs.subject, rs.useType, rs.col}).Distinct().OrderBy(rs => rs.col).ToList())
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

                //Quantity
                oDSReportingODSQuantitiesExportFromEUExportQuantity.Quantity = new List<ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 2 && rs.country == country.country && rs.subject == country.subject && rs.useType == country.useType).ToList())
                {

                    //Country                   
                    countryValue = reportSubstance.Countries.code;
                    countryDesc = reportSubstance.Countries.name.Trim();

                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity oDSQuantitiesExportFromEUExportQuantityQuantity = new ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity();
                    oDSQuantitiesExportFromEUExportQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesExportFromEUExportQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.Substances.virgin == true)
                    {
                        substanceCode = reportSubstance.Substances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.Substances.code + "(non-virgin)";
                    }

                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }

                    oDSQuantitiesExportFromEUExportQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSQuantitiesExportFromEUExportQuantityQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;

                    oDSQuantitiesExportFromEUExportQuantityQuantity.Value = quantity;

                    oDSReportingODSQuantitiesExportFromEUExportQuantity.Quantity.Add(oDSQuantitiesExportFromEUExportQuantityQuantity);
                }

                oDSReportingODSQuantitiesExportFromEUExportQuantity.Country.Value = countryValue;
                oDSReportingODSQuantitiesExportFromEUExportQuantity.Country.desc = countryDesc;

                oDSReportingODSQuantitiesExportFromEUExportQuantity.Subject.usetype = subjectUsetype;
                oDSReportingODSQuantitiesExportFromEUExportQuantity.Subject.Value = subjectValue;

                xml.ODSQuantities.ExportFromEU.ExportQuantity.Add(oDSReportingODSQuantitiesExportFromEUExportQuantity);

            }


            //PauFdst
            foreach(ProcessByQyt paufdst in db.ProcessByQyt.Where(pbq => pbq.idODSReporting == odsReporting.idODSReporting).ToList())
            {
                ODSReportingODSQuantitiesPauFdstProcessQuantity reportingODSQuantitiesPauFdstProcessQuantity = new ODSReportingODSQuantitiesPauFdstProcessQuantity();
                reportingODSQuantitiesPauFdstProcessQuantity.Process = new ODSReportingODSQuantitiesPauFdstProcessQuantityProcess();

                reportingODSQuantitiesPauFdstProcessQuantity.Process.code = paufdst.Process.shortdesc;
                reportingODSQuantitiesPauFdstProcessQuantity.Process.comment = paufdst.comment;
                reportingODSQuantitiesPauFdstProcessQuantity.Process.containment = paufdst.containment;
                reportingODSQuantitiesPauFdstProcessQuantity.Process.substance = paufdst.Process.SubstanceCode;
                reportingODSQuantitiesPauFdstProcessQuantity.Process.Value = paufdst.Process.description;

                reportingODSQuantitiesPauFdstProcessQuantity.Emissions = new List<ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity>();

                foreach (ReportSubstancesProcess reportSubstaceProcess in db.ReportSubstancesProcess.Where(rsp => rsp.idProcessByQty == paufdst.id && rsp.idSection == 5).ToList())
                {
                    ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity = new ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity();
                    reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity.SubstanceCode = new ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityEmissionsSubstanceCode();
                    var substanceCode = "";
                    if (reportSubstaceProcess.Substances.virgin == true)
                    {
                        substanceCode = reportSubstaceProcess.Substances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstaceProcess.Substances.code + "(non-virgin)";
                    }
                    reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity.SubstanceCode.Value = substanceCode;
                    reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity.SubstanceCode.virgin = reportSubstaceProcess.Substances.virgin;

                    var emissionsValue = "";
                    //-1 is a value like the null
                    if (reportSubstaceProcess.quantity != null && reportSubstaceProcess.quantity != -1)
                    {
                        emissionsValue = ((int)reportSubstaceProcess.quantity).ToString();
                    }

                    var emissionsEstimatedValue = "";
                    //-1 is a value like the null
                    if (reportSubstaceProcess.estimatedQuantity != null && reportSubstaceProcess.estimatedQuantity != -1)
                    {
                        emissionsEstimatedValue = ((int)reportSubstaceProcess.estimatedQuantity).ToString();
                    }

                    reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity.Value = emissionsValue;
                    reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity.EstimatedValue = emissionsEstimatedValue;

                    reportingODSQuantitiesPauFdstProcessQuantity.Emissions.Add(reportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity);


                }

                reportingODSQuantitiesPauFdstProcessQuantity.MakeUp = new List<ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity>();
                foreach (ReportSubstancesProcess reportSubstaceProcess in db.ReportSubstancesProcess.Where(rsp => rsp.idProcessByQty == paufdst.id && rsp.idSection == 4).ToList())
                {
                    ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity = new ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity();
                    reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity.SubstanceCode = new ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityMakeUpSubstanceCode();
                    var substanceCode = "";
                    if (reportSubstaceProcess.Substances.virgin == true)
                    {
                        substanceCode = reportSubstaceProcess.Substances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstaceProcess.Substances.code + "(non-virgin)";
                    }
                    reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity.SubstanceCode.Value = substanceCode;
                    reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity.SubstanceCode.virgin = reportSubstaceProcess.Substances.virgin;

                    var makeUpValue = "";
                    //-1 is like null
                    if(reportSubstaceProcess.quantity != null && reportSubstaceProcess.quantity != -1)
                    {
                        makeUpValue = ((int)reportSubstaceProcess.quantity).ToString();
                    }

                    var makeUpEstimatedValue = "";
                    //-1 is like null
                    if (reportSubstaceProcess.estimatedQuantity!= null && reportSubstaceProcess.estimatedQuantity != -1)
                    {
                        makeUpEstimatedValue = ((int)reportSubstaceProcess.estimatedQuantity).ToString();
                    }
                    reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity.Value = makeUpValue;
                    reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity.EstimatedValue = makeUpEstimatedValue;

                    reportingODSQuantitiesPauFdstProcessQuantity.MakeUp.Add(reportingODSQuantitiesPauFdstProcessQuantityMakeUpsQuantity);
                }


                xml.ODSQuantities.PauFdst.ProcessQuantity.Add(reportingODSQuantitiesPauFdstProcessQuantity);
                //xml.ODSQuantities.PauFdst.Comments = odsReporting.PauFdstcomments;

            }

            xml.ODSQuantities.PauFdst.Comments = odsReporting.PauFdstcomments; //saving comments written in #txtPauFsdtComments with or without data on the table

            xml.ODSQuantities.UseWithinReporting = "";

            //Destruction

            foreach (var destruction in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 1).Select(rs => new { rs.destructionCode, rs.subject, rs.col }).Distinct().OrderBy(rs => rs.col).ToList())
            {
                ODSReportingODSQuantitiesDestructionDestructionQuantity oDSReportingODSQuantitiesDestructionDestructionQuantity = new ODSReportingODSQuantitiesDestructionDestructionQuantity();



                //DestructionTech 
                oDSReportingODSQuantitiesDestructionDestructionQuantity.DestructionTechnology = new ODSReportingODSQuantitiesDestructionDestructionQuantityDestructionTechnology();

                string destructionTech = "";
                string destructionTechCode = "";

                //Quantity
                oDSReportingODSQuantitiesDestructionDestructionQuantity.Quantity = new List<ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 1 && rs.destructionCode == destruction.destructionCode && rs.subject == destruction.subject).ToList())
                {

                    //Subject
                    destructionTechCode = reportSubstance.DestructionTechs.code;

                    if(reportSubstance.DestructionTechs.code == "other")
                    {

                        destructionTech = reportSubstance.subject;
                    }else
                    {
                        destructionTech = reportSubstance.DestructionTechs.desc;
                    }


                    //Quantity
                    ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity = new ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity();
                    oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesDestructionDestructionQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.Substances.virgin == true)
                    {
                        substanceCode = reportSubstance.Substances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.Substances.code + "(non-virgin)";
                    }

                    var quantity = "";
                    if (reportSubstance.quantity != null && reportSubstance.quantity != -1)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }

                    oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.SubstanceCode.Value = substanceCode;
                    oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;

                    oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity.Value = quantity;

                    oDSReportingODSQuantitiesDestructionDestructionQuantity.Quantity.Add(oDSReportingODSQuantitiesDestructionDestructionQuantityQuantity);
                }


                oDSReportingODSQuantitiesDestructionDestructionQuantity.DestructionTechnology.Value = destructionTech;
                oDSReportingODSQuantitiesDestructionDestructionQuantity.DestructionTechnology.code = destructionTechCode;

                xml.ODSQuantities.Destruction.DestructionQuantity.Add(oDSReportingODSQuantitiesDestructionDestructionQuantity);

            }

            string comments = "";
            if(odsReporting.comments != "" && odsReporting.comments != null)
            {
                comments = odsReporting.comments;
            }
            xml.Comments = comments;
            //create the XML File

            MemoryStream stream = new MemoryStream();

            serializer.Serialize(stream, xml);

            stream.Position = 0;
            return File(stream, "application/xml", ((bool)odsReporting.actor_NoReporting) ? "Ozone_Depleting_Substances_NIL.xml" : "Ozone_Depleting_Substances.xml");

        }
    }
}