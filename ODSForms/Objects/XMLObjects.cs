using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;
using ODSEntities;
using ODSForms.Models;

namespace ODSForms.Objects
{
    public class XMLObjects
    {

        ////List<StocksData> r = db.StocksData.Where(sd => sd.code == pReport.Companies.companyId && sd.stockYear == (pReport.transactionYear - 1).ToString() && sd.type == reportSubstance.UseTypes.usetype && sd.is_virgin == reportSubstance.Substances.virgin && sd.substance_name_form == substanceCode).ToList();

        public Models.ODSReporting generateXML(ODSEntities.ODSReporting pReport, List<StocksData> pStocksData) {
            
            

            //long idReporting = 25;
            //List<ODSEntities.pReport> pReports = db.pReport.Where(odsr => odsr.idpReport == idReporting).ToList();
            Models.ODSReporting xml = new Models.ODSReporting();
            XmlSerializer serializer = new XmlSerializer(typeof(Models.ODSReporting));

            // Create GeneralReportData

            xml.GeneralReportData = new Models.ODSReportingGeneralReportData();

            xml.GeneralReportData.status = pReport.M_Status.status;
            xml.GeneralReportData.lang = "en";

            xml.GeneralReportData.Company = new Models.ODSReportingGeneralReportDataCompany();
            xml.GeneralReportData.Company.status = pReport.Companies.M_Status.status;
            xml.GeneralReportData.Company.CompanyId = pReport.Companies.companyId;
            xml.GeneralReportData.Company.CompanyName = pReport.Companies.name;

            xml.GeneralReportData.Company.PostalAddress = new Models.ODSReportingGeneralReportDataCompanyPostalAddress();

            xml.GeneralReportData.Company.PostalAddress.StreetAddress = pReport.Companies.address;
            xml.GeneralReportData.Company.PostalAddress.City = pReport.Companies.city;
            xml.GeneralReportData.Company.PostalAddress.Region = pReport.Companies.region.Trim();
            xml.GeneralReportData.Company.PostalAddress.PostalCode = pReport.Companies.postalCode;

            xml.GeneralReportData.Company.Country = new Models.ODSReportingGeneralReportDataCompanyCountry();

            xml.GeneralReportData.Company.Country.Value = pReport.Companies.Countries.code;
            xml.GeneralReportData.Company.Country.desc = pReport.Companies.Countries.name;


            foreach (ContactInfo contactInfo in pReport.ContactInfo.ToList())
            {
                ODSReportingGeneralReportDataCompanyContactInfo contacInfoXML = new ODSReportingGeneralReportDataCompanyContactInfo();
                contacInfoXML.ContactPerson = contactInfo.ContactPerson;
                contacInfoXML.FaxNumber = contactInfo.FaxNumber;
                contacInfoXML.Email = contactInfo.Email;
                contacInfoXML.Telephone = contactInfo.Telephone;


                xml.GeneralReportData.Company.ContactInfo.Add(contacInfoXML); //add data to the ContactInfo
            }
            xml.GeneralReportData.Company.EoriCode = pReport.Companies.EoriCode;
            xml.GeneralReportData.Company.VatCode = pReport.Companies.VatCode;

            xml.GeneralReportData.Company.Actor = new ODSReportingGeneralReportDataCompanyActor();

            xml.GeneralReportData.Company.Actor.NoReporting = ((bool)pReport.actor_NoReporting);
            xml.GeneralReportData.Company.Actor.Producer = ((bool)pReport.actor_Producer);
            xml.GeneralReportData.Company.Actor.Importer = ((bool)pReport.actor_Importer);
            xml.GeneralReportData.Company.Actor.Exporter = ((bool)pReport.actor_Exporter);
            xml.GeneralReportData.Company.Actor.ProcessAgent = ((bool)pReport.actor_ProcessAgent);
            xml.GeneralReportData.Company.Actor.Feedstock = ((bool)pReport.actorFeedstock);
            xml.GeneralReportData.Company.Actor.Destruction = ((bool)pReport.actor_Destruction);

            string submissionDate = "";
            if (((DateTime?)pReport.submissionDate).ToString() != null && ((DateTime?)pReport.submissionDate).ToString() != "")
            {
                submissionDate = ((DateTime)pReport.submissionDate).ToString("yyyy-MM-dd");
            }

            xml.GeneralReportData.SubmissionDate = submissionDate;

            xml.GeneralReportData.TransactionYear = new Models.ODSReportingGeneralReportDataTransactionYear();

            xml.GeneralReportData.TransactionYear.valid = ((bool)pReport.transactionYear_valid);
            xml.GeneralReportData.TransactionYear.Value = pReport.transactionYear.ToString();

            //ODSSubstances

            foreach (SubstancesInReport reportSubstances in pReport.SubstancesInReport.ToList())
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
            foreach (var useType in pReport.ReportSubstances.Where(rs => rs.idSection == 10).Select(rs => new { rs.useType, rs.subject }).Distinct().ToList())
            {
                ODSReportingODSQuantitiesTotalProductionProductionQuantity TotalProduction = new ODSReportingODSQuantitiesTotalProductionProductionQuantity();
                TotalProduction.Subject = new ODSReportingODSQuantitiesTotalProductionProductionQuantitySubject();
                string ut = "";
                string utod = "";
                TotalProduction.Quantity = new List<ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity>();

                foreach (ReportSubstances reportSubstances in pReport.ReportSubstances.Where(rs => rs.idSection == 10 && rs.useType == useType.useType && rs.subject == useType.subject).ToList())
                {

                    ut = reportSubstances.UseTypes.usetype;
                    utod = reportSubstances.subject;



                    ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity TotalProductionQuantity = new ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity();
                    TotalProductionQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantitySubstanceCode();


                    // foreach (ReportSubstances reportSubstances2 in pReport.ReportSubstances.Where(rs => rs.idpReport == pReport.idpReport && rs.idSection == 3 && rs.useType == reportSubstances.useType).ToList())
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
                    if ((int?)reportSubstances.quantity != -1 && reportSubstances.quantity != null)
                    {
                        quantity = ((int)reportSubstances.quantity).ToString();
                    }
                    TotalProductionQuantity.SubstanceCode.Value = substanceCode;
                    TotalProductionQuantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;

                    TotalProductionQuantity.Value = quantity;

                    TotalProduction.Quantity.Add(TotalProductionQuantity);
                    //}
                }
                TotalProduction.Subject.usetype = ut;
                TotalProduction.Subject.Value = utod;
                //ODSReportingODSQuantitiesTotalProduction.Subject.usetype = db.UseTypes.Find(useType).usetype;

                //ODSReportingODSQuantitiesTotalProduction.Subject.Value = reportSubstances.comment;

                xml.ODSQuantities.TotalProduction.ProductionQuantity.Add(TotalProduction);
            }

            //IndustrialRationalisation

            foreach (var company in pReport.ReportSubstances.Where(rs => rs.idSection == 3).Select(rs => new { rs.useType, rs.company, rs.subject }).Distinct().ToList())
            {
                ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity IndustrialRationalisation= new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity();
                //Company
                IndustrialRationalisation.Company = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompany();
                IndustrialRationalisation.Company.Country = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompanyCountry();
                string companyName = "";
                string companyAddress = "";
                string countryValue = "";
                string countryDesc = "";

                //Subject 
                IndustrialRationalisation.Subject = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                IndustrialRationalisation.Quantity = new List<ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in pReport.ReportSubstances.Where(rs => rs.idSection == 3 && rs.company == company.company && rs.useType == company.useType && rs.subject == company.subject).ToList())
                {

                    companyName = reportSubstance.CompaniesLazy1.name;
                    companyAddress = reportSubstance.CompaniesLazy1.address;
                    countryValue = reportSubstance.CompaniesLazy1.Countries.code;
                    countryDesc = reportSubstance.CompaniesLazy1.Countries.name.Trim();

                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity IndustrialRationalisationQuantity = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity();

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
                    if ((int?)reportSubstance.quantity != -1 && reportSubstance.quantity != null)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }
                    IndustrialRationalisationQuantity.SubstanceCode.Value = substanceCode;
                    IndustrialRationalisationQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;
                    IndustrialRationalisationQuantity.Value = quantity;

                    IndustrialRationalisation.Quantity.Add(IndustrialRationalisationQuantity);


                }
                IndustrialRationalisation.Company.CompanyName = companyName;
                IndustrialRationalisation.Company.CompanyAddress = companyAddress;
                IndustrialRationalisation.Company.Country.Value = countryValue;
                IndustrialRationalisation.Company.Country.desc = countryDesc;

                IndustrialRationalisation.Subject.usetype = subjectUsetype;
                IndustrialRationalisation.Subject.Value = subjectValue;

                xml.ODSQuantities.IndustrialRationalisation.CompanyQuantity.Add(IndustrialRationalisation);

            }

            //RecycledReclaimed

            foreach (int useType in pReport.ReportSubstances.Where(rs => rs.idSection == 7).Select(rs => rs.useType).Distinct().ToList())
            {
                ODSReportingODSQuantitiesRecycledReclaimedQuantity RecycledReclaimed = new ODSReportingODSQuantitiesRecycledReclaimedQuantity();

                //Subject 
                RecycledReclaimed.Subject = new ODSReportingODSQuantitiesRecycledReclaimedQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                RecycledReclaimed.Quantity = new List<ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in pReport.ReportSubstances.Where(rs => rs.idSection == 7 && rs.useType == useType).ToList())
                {

                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity RecycledReclaimedQuantity = new ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity();

                    RecycledReclaimedQuantity.SubstanceCode = new ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantitySubstanceCode();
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
                    if ((int?)reportSubstance.quantity != -1 && reportSubstance.quantity != null)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }
                    RecycledReclaimedQuantity.SubstanceCode.Value = substanceCode;
                    RecycledReclaimedQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;
                    RecycledReclaimedQuantity.Value = quantity;

                    RecycledReclaimed.Quantity.Add(RecycledReclaimedQuantity);


                }

                RecycledReclaimed.Subject.usetype = subjectUsetype;
                RecycledReclaimed.Subject.Value = subjectValue;

                xml.ODSQuantities.RecycledReclaimed.Add(RecycledReclaimed);

            }

            //TotalRecived

            foreach (var company in pReport.ReportSubstances.Where(rs => rs.idSection == 11).Select(rs => new { rs.useType, rs.company, rs.subject }).Distinct().ToList())
            {
                ODSReportingODSQuantitiesTotalRecievedCompanyQuantity TotalRecieved = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantity();
                //Company
                TotalRecieved.Company = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompany();
                TotalRecieved.Company.Country = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompanyCountry();
                string companyName = "";
                string companyAddress = "";
                string countryValue = "";
                string countryDesc = "";

                //Subject 
                TotalRecieved.Subject = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                TotalRecieved.Quantity = new List<ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in pReport.ReportSubstances.Where(rs => rs.idSection == 11 && rs.company == company.company && rs.useType == company.useType && rs.subject == company.subject).ToList())
                {

                    companyName = reportSubstance.CompaniesLazy1.name;
                    companyAddress = reportSubstance.CompaniesLazy1.address;
                    countryValue = reportSubstance.CompaniesLazy1.Countries.code;
                    countryDesc = reportSubstance.CompaniesLazy1.Countries.name.Trim();

                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity TotalRecievedQuantity = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity();
                    TotalRecievedQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantitySubstanceCode();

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
                    if ((int?)reportSubstance.quantity != -1 && reportSubstance.quantity != null)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }
                    TotalRecievedQuantity.SubstanceCode.Value = substanceCode;
                    TotalRecievedQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;
                    TotalRecievedQuantity.Value = quantity;

                    TotalRecieved.Quantity.Add(TotalRecievedQuantity);


                }
                TotalRecieved.Company.CompanyName = companyName;
                TotalRecieved.Company.CompanyAddress = companyAddress;
                TotalRecieved.Company.Country.Value = countryValue;
                TotalRecieved.Company.Country.desc = countryDesc;

                TotalRecieved.Subject.usetype = subjectUsetype;
                TotalRecieved.Subject.Value = subjectValue;

                xml.ODSQuantities.TotalRecieved.CompanyQuantity.Add(TotalRecieved);

            }


            //TotalImports

            foreach (var company in pReport.ReportSubstances.Where(rs => rs.idSection == 9).Select(rs => new { rs.useType, rs.country, rs.subject }).Distinct().ToList())
            {
                ODSReportingODSQuantitiesTotalImportsImportQuantity TotalImports = new ODSReportingODSQuantitiesTotalImportsImportQuantity();
                //Country
                TotalImports.Country = new ODSReportingODSQuantitiesTotalImportsImportQuantityCountry();

                string countryVal = "";
                string countryDesc = "";


                //Customprocedure
                string customProcedure = "";

                //Subject 
                TotalImports.Subject = new ODSReportingODSQuantitiesTotalImportsImportQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                TotalImports.Quantity = new List<ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in pReport.ReportSubstances.Where(rs => rs.idSection == 9 && rs.country == company.country && rs.useType == company.useType && rs.subject == company.subject).ToList())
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
                    ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity TotalImportsQuantity = new ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity();
                    TotalImportsQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalImportsImportQuantityQuantitySubstanceCode();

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
                    if ((int?)reportSubstance.quantity != -1 && reportSubstance.quantity != null)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }
                    TotalImportsQuantity.SubstanceCode.Value = substanceCode;
                    TotalImportsQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;
                    TotalImportsQuantity.Value = quantity;

                    TotalImports.Quantity.Add(TotalImportsQuantity);


                }

                TotalImports.Country.Value = countryVal;
                TotalImports.Country.desc = countryDesc;

                TotalImports.CustomsProcedure = customProcedure;

                TotalImports.Subject.usetype = subjectUsetype;
                TotalImports.Subject.Value = subjectValue;

                xml.ODSQuantities.TotalImports.ImportQuantity.Add(TotalImports);

            }

            //TotalStocks

            foreach (var stocks in pReport.ReportSubstances.Where(rs =>  rs.idSection == 12).Select(rs => new { rs.useType, rs.stocksDate }).Distinct().OrderBy(rs => rs.stocksDate).ToList())
            {
                ODSReportingODSQuantitiesTotalStocksStockQuantity TotalStocks = new ODSReportingODSQuantitiesTotalStocksStockQuantity();



                string date = "";

                //Subject 
                TotalStocks.Subject = new ODSReportingODSQuantitiesTotalStocksStockQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                TotalStocks.Quantity = new List<ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in pReport.ReportSubstances.Where(rs => rs.idSection == 12 && rs.useType == stocks.useType && rs.stocksDate == stocks.stocksDate).ToList())
                {
                    date = reportSubstance.stocksDate;

                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity TotalStocksQuantity = new ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity();
                    TotalStocksQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalStocksStockQuantityQuantitySubstanceCode();

                    var substanceCode = "";
                    if (reportSubstance.Substances.virgin == true)
                    {
                        substanceCode = reportSubstance.Substances.code + " (virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstance.Substances.code + " (non-virgin)";
                    }

                    TotalStocksQuantity.SubstanceCode.Value = substanceCode;
                    TotalStocksQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;

                    var quantity = "";
                    if ((int?)reportSubstance.quantity != -1 && reportSubstance.quantity != null)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }

                    //List<StocksData> r = db.StocksData.Where(sd => sd.code == pReport.Companies.companyId && sd.stockYear == (pReport.transactionYear - 1).ToString() && sd.type == reportSubstance.UseTypes.usetype && sd.is_virgin == reportSubstance.Substances.virgin && sd.substance_name_form == substanceCode).ToList();
                    List<StocksData> stockData = pStocksData.Where(sd => sd.type == reportSubstance.UseTypes.usetype && sd.is_virgin == reportSubstance.Substances.virgin && sd.substance_name_form == substanceCode).ToList();
                    var previousYear = (stockData != null && stockData.Count > 0) ? stockData.Select(sd => sd.result).First().ToString() : "";

                    TotalStocksQuantity.Value = quantity;
                    TotalStocksQuantity.Description = reportSubstance.comment;

                    if (reportSubstance.stocksDate == "01-01")
                    {
                        TotalStocksQuantity.stocksPrevYear = previousYear;
                    }

                   TotalStocks.Quantity.Add(TotalStocksQuantity);
                }

                TotalStocks.date = date;
                TotalStocks.Subject.usetype = subjectUsetype;

                xml.ODSQuantities.TotalStocks.StocksQuantity.Add(TotalStocks);
            }


            //ProducerStocks

            foreach (var stocks in pReport.ReportSubstances.Where(rs => rs.idSection == 6).Select(rs => new { rs.useType, rs.stocksDate }).Distinct().ToList())
            {
                ODSReportingODSQuantitiesProducerStocksStockQuantity ProducerStocks = new ODSReportingODSQuantitiesProducerStocksStockQuantity();


                //Subject 
                ProducerStocks.Subject = new ODSReportingODSQuantitiesProducerStocksStockQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";


                //Quantity
                ProducerStocks.Quantity = new List<ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in pReport.ReportSubstances.Where(rs => rs.idSection == 6 && rs.useType == stocks.useType && rs.stocksDate == stocks.stocksDate).ToList())
                {
                    ProducerStocks.date = reportSubstance.stocksDate;
                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity ProducerStocksQuantity = new ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity();
                    ProducerStocksQuantity.SubstanceCode = new ODSReportingODSQuantitiesProducerStocksStockQuantityQuantitySubstanceCode();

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
                    if ((int?)reportSubstance.quantity != -1 && reportSubstance.quantity != null)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }
                    ProducerStocksQuantity.SubstanceCode.Value = substanceCode;
                    ProducerStocksQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;



                    ProducerStocksQuantity.Value = quantity;

                    ProducerStocks.Quantity.Add(ProducerStocksQuantity);
                }
                ProducerStocks.Subject.usetype = subjectUsetype;
                ProducerStocks.Subject.Value = subjectValue;

                xml.ODSQuantities.ProducerStocks.StocksQuantity.Add(ProducerStocks);

            }


            //SaleEUMarquet

            foreach (var company in pReport.ReportSubstances.Where(rs => rs.idSection == 8).Select(rs => new { rs.useType, rs.company, rs.subject }).Distinct().ToList())
            {
                ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity SalesEUMarket = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity();

                //Company
                SalesEUMarket.Company = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompany();
                SalesEUMarket.Company.Country = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompanyCountry();
                string companyName = "";
                string companyAddress = "";
                string countryValue = "";
                string countryDesc = "";

                //Subject 
                SalesEUMarket.Subject = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                SalesEUMarket.Quantity = new List<ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in pReport.ReportSubstances.Where(rs => rs.idSection == 8 && rs.company == company.company && rs.useType == company.useType && rs.subject == company.subject).ToList())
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
                    ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity SalesEUMarketQuantity = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity();
                    SalesEUMarketQuantity.SubstanceCode = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantitySubstanceCode();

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
                    if ((int?)reportSubstance.quantity != -1 && reportSubstance.quantity != null)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }
                    SalesEUMarketQuantity.SubstanceCode.Value = substanceCode;
                    SalesEUMarketQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;

                    SalesEUMarketQuantity.Value = quantity;

                    SalesEUMarket.Quantity.Add(SalesEUMarketQuantity);
                }
                SalesEUMarket.Company.CompanyName = companyName;
                SalesEUMarket.Company.CompanyAddress = companyAddress;
                SalesEUMarket.Company.Country.Value = countryValue;
                SalesEUMarket.Company.Country.desc = countryDesc;

                SalesEUMarket.Subject.usetype = subjectUsetype;
                SalesEUMarket.Subject.Value = subjectValue;

                xml.ODSQuantities.SalesEUMarket.SaleEUQuantity.Add(SalesEUMarket);

            }

            //ExportFromEU

            foreach (var country in pReport.ReportSubstances.Where(rs => rs.idSection == 2).Select(rs => new { rs.country, rs.subject }).Distinct().ToList())
            {
                ODSReportingODSQuantitiesExportFromEUExportQuantity ExportFromEU= new ODSReportingODSQuantitiesExportFromEUExportQuantity();

                //Company
                ExportFromEU.Country = new ODSReportingODSQuantitiesExportFromEUExportQuantityCountry();

                string countryValue = "";
                string countryDesc = "";

                //Subject 
                ExportFromEU.Subject = new ODSReportingODSQuantitiesExportFromEUExportQuantitySubject();

                string subjectUsetype = "";
                string subjectValue = "";

                //Quantity
                ExportFromEU.Quantity = new List<ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in pReport.ReportSubstances.Where(rs =>  rs.idSection == 2 && rs.country == country.country && rs.subject == country.subject).ToList())
                {

                    //Country                   
                    countryValue = reportSubstance.Countries.code;
                    countryDesc = reportSubstance.Countries.name.Trim();

                    //Subject
                    subjectUsetype = reportSubstance.UseTypes.usetype;
                    subjectValue = reportSubstance.subject;

                    //Quantity
                    ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity ExportFromEUQuantity = new ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity();
                    ExportFromEUQuantity.SubstanceCode = new ODSReportingODSQuantitiesExportFromEUExportQuantityQuantitySubstanceCode();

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
                    if ((int?)reportSubstance.quantity != -1 && reportSubstance.quantity != null)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }

                    ExportFromEUQuantity.SubstanceCode.Value = substanceCode;
                    ExportFromEUQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;

                    ExportFromEUQuantity.Value = quantity;

                    ExportFromEU.Quantity.Add(ExportFromEUQuantity);
                }

                ExportFromEU.Country.Value = countryValue;
                ExportFromEU.Country.desc = countryDesc;

                ExportFromEU.Subject.usetype = subjectUsetype;
                ExportFromEU.Subject.Value = subjectValue;

                xml.ODSQuantities.ExportFromEU.ExportQuantity.Add(ExportFromEU);

            }


            //PauFdst
            foreach (ProcessByQyt paufdst in pReport.ProcessByQyt.ToList())
            {
                ODSReportingODSQuantitiesPauFdstProcessQuantity PauFdst = new ODSReportingODSQuantitiesPauFdstProcessQuantity();
                PauFdst.Process = new ODSReportingODSQuantitiesPauFdstProcessQuantityProcess();

                PauFdst.Process.code = paufdst.Process.shortdesc;
                PauFdst.Process.comment = paufdst.comment;
                PauFdst.Process.containment = paufdst.containment;
                PauFdst.Process.substance = paufdst.Process.SubstanceCode;
                PauFdst.Process.Value = paufdst.Process.description;

                PauFdst.Emissions = new List<ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity>();

                foreach (ReportSubstancesProcess reportSubstaceProcess in paufdst.ReportSubstancesProcess.Where(rsp => rsp.idSection == 4).ToList())
                {
                    ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity EmissionsQuantity = new ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity();
                    EmissionsQuantity.SubstanceCode = new ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityEmissionsSubstanceCode();
                    var substanceCode = "";
                    if (reportSubstaceProcess.Substances.virgin == true)
                    {
                        substanceCode = reportSubstaceProcess.Substances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstaceProcess.Substances.code + "(non-virgin)";
                    }
                    EmissionsQuantity.SubstanceCode.Value = substanceCode;
                    EmissionsQuantity.SubstanceCode.virgin = reportSubstaceProcess.Substances.virgin;

                    var emissionsValue = "";
                    if (reportSubstaceProcess.quantity != null)
                    {
                        emissionsValue = ((int)reportSubstaceProcess.quantity).ToString();
                    }

                    var emissionsEstimatedValue = "";
                    if (reportSubstaceProcess.estimatedQuantity != null)
                    {
                        emissionsEstimatedValue = ((int)reportSubstaceProcess.estimatedQuantity).ToString();
                    }

                    EmissionsQuantity.Value = emissionsValue;
                    EmissionsQuantity.EstimatedValue = emissionsEstimatedValue;

                    PauFdst.Emissions.Add(EmissionsQuantity);


                }

                PauFdst.MakeUp = new List<ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity>();
                foreach (ReportSubstancesProcess reportSubstaceProcess in paufdst.ReportSubstancesProcess.Where(rsp => rsp.idSection == 5).ToList())
                {
                    ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity MakeUpsQuantity = new ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity();
                    MakeUpsQuantity.SubstanceCode = new ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityMakeUpSubstanceCode();
                    var substanceCode = "";
                    if (reportSubstaceProcess.Substances.virgin == true)
                    {
                        substanceCode = reportSubstaceProcess.Substances.code + "(virgin)";
                    }
                    else
                    {
                        substanceCode = reportSubstaceProcess.Substances.code + "(non-virgin)";
                    }
                    MakeUpsQuantity.SubstanceCode.Value = substanceCode;
                    MakeUpsQuantity.SubstanceCode.virgin = reportSubstaceProcess.Substances.virgin;

                    var makeUpValue = "";
                    if (reportSubstaceProcess.quantity != null)
                    {
                        makeUpValue = ((int)reportSubstaceProcess.quantity).ToString();
                    }

                    var makeUpEstimatedValue = "";
                    if (reportSubstaceProcess.estimatedQuantity != null)
                    {
                        makeUpEstimatedValue = ((int)reportSubstaceProcess.estimatedQuantity).ToString();
                    }
                    MakeUpsQuantity.Value = makeUpValue;
                    MakeUpsQuantity.EstimatedValue = makeUpEstimatedValue;

                    PauFdst.MakeUp.Add(MakeUpsQuantity);
                }


                xml.ODSQuantities.PauFdst.ProcessQuantity.Add(PauFdst);
                xml.ODSQuantities.PauFdst.Comments = pReport.PauFdstcomments;

            }


            xml.ODSQuantities.UseWithinReporting = "";

            //Destruction

            foreach (var destruction in pReport.ReportSubstances.Where(rs => rs.idSection == 1).Select(rs => new { rs.destructionCode, rs.subject }).Distinct().ToList())
            {
                ODSReportingODSQuantitiesDestructionDestructionQuantity Destruction = new ODSReportingODSQuantitiesDestructionDestructionQuantity();



                //DestructionTech 
                Destruction.DestructionTechnology = new ODSReportingODSQuantitiesDestructionDestructionQuantityDestructionTechnology();

                string destructionTech = "";
                string destructionTechCode = "";

                //Quantity
                Destruction.Quantity = new List<ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity>();

                foreach (ReportSubstances reportSubstance in pReport.ReportSubstances.Where(rs => rs.idSection == 1 && rs.destructionCode == destruction.destructionCode && rs.subject == destruction.subject).ToList())
                {

                    //Subject
                    destructionTechCode = reportSubstance.DestructionTechs.code;

                    if (reportSubstance.DestructionTechs.code == "other")
                    {

                        destructionTech = reportSubstance.subject;
                    }
                    else
                    {
                        destructionTech = reportSubstance.DestructionTechs.desc;
                    }


                    //Quantity
                    ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity DestructionQuantity = new ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity();
                    DestructionQuantity.SubstanceCode = new ODSReportingODSQuantitiesDestructionDestructionQuantityQuantitySubstanceCode();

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
                    if ((int?)reportSubstance.quantity != -1 && reportSubstance.quantity != null)
                    {
                        quantity = ((int)reportSubstance.quantity).ToString();
                    }

                    DestructionQuantity.SubstanceCode.Value = substanceCode;
                    DestructionQuantity.SubstanceCode.virgin = reportSubstance.Substances.virgin;

                    DestructionQuantity.Value = quantity;

                    Destruction.Quantity.Add(DestructionQuantity);
                }


                Destruction.DestructionTechnology.Value = destructionTech;
                Destruction.DestructionTechnology.code = destructionTechCode;

                xml.ODSQuantities.Destruction.DestructionQuantity.Add(Destruction);

            }

            string comments = "";
            if (pReport.comments != "" && pReport.comments != null)
            {
                comments = pReport.comments;
            }
            xml.Comments = comments;

            return xml;
        }




    }
}