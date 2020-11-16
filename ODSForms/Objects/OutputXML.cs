using ODSEntities;
using ODSForms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class OutputXML
    {
        private ODSDB db = new ODSDB();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pReportId"></param>
        /// <returns></returns>
        private List<ODSReportingGeneralReportDataCompanyContactInfo> getContactInfo(long pReportId) {
            List<ODSReportingGeneralReportDataCompanyContactInfo> contacts = new List<ODSReportingGeneralReportDataCompanyContactInfo>();
            foreach (ContactInfo contactInfo in db.ContactInfo.Where(ci => ci.idODSReporting == pReportId).ToList())
            {
                ODSReportingGeneralReportDataCompanyContactInfo contacInfoXML = new ODSReportingGeneralReportDataCompanyContactInfo();
                contacInfoXML.ContactPerson = contactInfo.ContactPerson;
                contacInfoXML.FaxNumber = contactInfo.FaxNumber;
                contacInfoXML.Email = contactInfo.Email;
                contacInfoXML.Telephone = contactInfo.Telephone;
                contacts.Add(contacInfoXML); //add data to the ContactInfo
            }
            return contacts;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pReport"></param>
        /// <returns></returns>
        private ODSReportingGeneralReportDataCompanyActor getActor(ODSEntities.ODSReporting pReport) {
            ODSReportingGeneralReportDataCompanyActor actor = new ODSReportingGeneralReportDataCompanyActor();

            actor.NoReporting = ((bool)pReport.actor_NoReporting);
            actor.Producer = ((bool)pReport.actor_Producer);
            actor.Importer = ((bool)pReport.actor_Importer);
            actor.Exporter = ((bool)pReport.actor_Exporter);
            actor.ProcessAgent = ((bool)pReport.actor_ProcessAgent);
            actor.Feedstock = ((bool)pReport.actorFeedstock);
            actor.Destruction = ((bool)pReport.actor_Destruction);

            return actor;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pReportId"></param>
        /// <param name="pCompany"></param>
        /// <returns></returns>
        private ODSReportingGeneralReportDataCompany getCompany(long pReportId, Companies pCompany) {
            ODSReportingGeneralReportDataCompany company = new ODSReportingGeneralReportDataCompany();

            company.status = pCompany.M_Status.status;
            company.CompanyId = pCompany.companyId;
            company.CompanyName = pCompany.name;

            company.PostalAddress = new Models.ODSReportingGeneralReportDataCompanyPostalAddress();
            company.PostalAddress.StreetAddress = pCompany.address;
            company.PostalAddress.City = pCompany.city;
            company.PostalAddress.Region = pCompany.region.Trim();
            company.PostalAddress.PostalCode = pCompany.postalCode;

            company.Country = new Models.ODSReportingGeneralReportDataCompanyCountry();
            company.Country.Value = pCompany.Countries.code;
            company.Country.desc = pCompany.Countries.name;
            company.EoriCode = pCompany.EoriCode;
            company.VatCode = pCompany.VatCode;
            company.ContactInfo = getContactInfo(pReportId);

            return company;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pReport"></param>
        /// <returns></returns>
        private ODSReportingGeneralReportData getGeneralData(ODSEntities.ODSReporting pReport) {

            ODSReportingGeneralReportData generalReportData = new ODSReportingGeneralReportData();
            generalReportData.status = pReport.M_Status.status;
            generalReportData.lang = "en";
            generalReportData.Company = getCompany(pReport.idODSReporting, pReport.Companies);
            generalReportData.Company.Actor = getActor(pReport);

            string submissionDate = "";
            if (pReport.submissionDate != null && ((DateTime?)pReport.submissionDate).ToString() != "")
            {
                submissionDate = ((DateTime)pReport.submissionDate).ToString("yyyy-MM-dd");
            }
            generalReportData.SubmissionDate = submissionDate;

            generalReportData.TransactionYear = new Models.ODSReportingGeneralReportDataTransactionYear();
            generalReportData.TransactionYear.valid = ((bool)pReport.transactionYear_valid);
            generalReportData.TransactionYear.Value = pReport.transactionYear.ToString();


            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pSubstances"></param>
        /// <returns></returns>
        private List<ODSReportingSubstance> getSubstances(List<SubstancesInReport> pSubstances) {
            List<ODSReportingSubstance> substances = new List<ODSReportingSubstance>();
            foreach (SubstancesInReport substance in pSubstances) {
                ODSReportingSubstance reportingSubstanceXML = new ODSReportingSubstance();
                reportingSubstanceXML.Code = substance.Substances.code + ((substance.Substances.virgin)?"(virgin)": "(non-virgin)");
                reportingSubstanceXML.virgin = substance.Substances.virgin;
                substances.Add(reportingSubstanceXML);
            }
            return substances;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdReportId"></param>
        /// <returns></returns>
        private ODSReportingODSQuantitiesTotalProduction getTotalProduction(long pIdReportId) {
            ODSReportingODSQuantitiesTotalProduction totalProduction = new ODSReportingODSQuantitiesTotalProduction();
            totalProduction.ProductionQuantity = new List<ODSReportingODSQuantitiesTotalProductionProductionQuantity>();
            ODSReportingODSQuantitiesTotalProductionProductionQuantity quantities = null;
            foreach (var useType in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 3).Select(rs => new { rs.useType, rs.subject, rs.UseTypes.usetype }).Distinct().ToList())
            {
                quantities = new ODSReportingODSQuantitiesTotalProductionProductionQuantity();
                quantities.Subject = new ODSReportingODSQuantitiesTotalProductionProductionQuantitySubject();
                quantities.Subject.usetype = useType.usetype;
                quantities.Subject.Value = useType.subject;

                quantities.Quantity = new List<ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity>();
                ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity quantity = null;
                foreach (ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 3 && rs.useType == useType.useType && rs.subject == useType.subject).ToList())
                {
                    quantity = new ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity();
                    quantity.SubstanceCode = new ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantitySubstanceCode();
                    quantity.SubstanceCode.Value = reportSubstances.Substances.code + ((reportSubstances.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;
                    quantity.Value = ((int?)reportSubstances.quantity != -1 && reportSubstances.quantity != null) ? ((int)reportSubstances.quantity).ToString() : "";
                    quantities.Quantity.Add(quantity);
                    //}
                }
                totalProduction.ProductionQuantity.Add(quantities);
            }
            return totalProduction;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdReportId"></param>
        /// <returns></returns>
        private ODSReportingODSQuantitiesIndustrialRationalisation getTotalIndustrial(long pIdReportId) {

            ODSReportingODSQuantitiesIndustrialRationalisation totalIndusttrial = new ODSReportingODSQuantitiesIndustrialRationalisation();
            totalIndusttrial.CompanyQuantity = new List<ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity>();
            ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity quantities = null;
            foreach (var row in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 4).Select(rs => new { rs.useType, rs.company, rs.subject, rs.UseTypes.usetype }).Distinct().ToList())
            {
                quantities = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity();
                //Subject 
                quantities.Subject = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantitySubject();
                quantities.Subject.usetype = row.usetype;
                quantities.Subject.Value = row.subject;
                //Company
                CompaniesLazy company = db.CompaniesLazy.Find(row.company);
                quantities.Company = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompany();
                quantities.Company.CompanyName = company.name;
                quantities.Company.CompanyAddress = company.address;
                quantities.Company.Country = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompanyCountry();
                quantities.Company.Country.Value = company.Countries.code;
                quantities.Company.Country.desc = company.Countries.name.Trim();
                //Quantity
                quantities.Quantity = new List<ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity>();
                ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity quantity = null;
                foreach (ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 4 && rs.company == row.company && rs.useType == row.useType && rs.subject == row.subject).ToList())
                {
                    //Quantity
                    quantity = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity();
                    quantity.SubstanceCode.Value = reportSubstances.Substances.code + ((reportSubstances.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;
                    quantity.Value = ((int?)reportSubstances.quantity != -1 && reportSubstances.quantity != null) ? ((int)reportSubstances.quantity).ToString() : "";
                    quantities.Quantity.Add(quantity);
                }

                totalIndusttrial.CompanyQuantity.Add(quantities);

            }
            return totalIndusttrial;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdReportId"></param>
        /// <returns></returns>
        private List<ODSReportingODSQuantitiesRecycledReclaimedQuantity> getTotalRecicled(long pIdReportId) {
            List<ODSReportingODSQuantitiesRecycledReclaimedQuantity> totalRRQ = new List<ODSReportingODSQuantitiesRecycledReclaimedQuantity>();
            ODSReportingODSQuantitiesRecycledReclaimedQuantity quantities = null;
            foreach (var row in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 5).Select(rs => new { rs.useType, rs.UseTypes.usetype }).Distinct().ToList())
            {
                quantities = new ODSReportingODSQuantitiesRecycledReclaimedQuantity();
                //Subject 
                quantities.Subject = new ODSReportingODSQuantitiesRecycledReclaimedQuantitySubject();
                quantities.Subject.usetype = row.usetype;
                quantities.Subject.Value = "";
                //Quantity
                quantities.Quantity = new List<ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity>();
                ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity quantity = null;
                foreach (ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 5 && rs.useType == row.useType).ToList())
                {
                    quantity = new ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity();
                    quantity.SubstanceCode = new ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantitySubstanceCode();
                    quantity.SubstanceCode.Value = reportSubstances.Substances.code + ((reportSubstances.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;
                    quantity.Value = ((int?)reportSubstances.quantity != -1 && reportSubstances.quantity != null) ? ((int)reportSubstances.quantity).ToString() : "";
                    quantities.Quantity.Add(quantity);
                }
                totalRRQ.Add(quantities);
            }
            return totalRRQ;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdReportId"></param>
        /// <returns></returns>
        private ODSReportingODSQuantitiesTotalRecieved getTotalRecieved(long pIdReportId) {
            ODSReportingODSQuantitiesTotalRecieved totalRecieved = new ODSReportingODSQuantitiesTotalRecieved();
            totalRecieved.CompanyQuantity = new List<ODSReportingODSQuantitiesTotalRecievedCompanyQuantity>();
            ODSReportingODSQuantitiesTotalRecievedCompanyQuantity quantities = null;
            
            foreach (var row in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 6).Select(rs => new { rs.useType, rs.company, rs.subject, rs.UseTypes.usetype }).Distinct().ToList())
            {
                quantities = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantity();
                //Subject 
                quantities.Subject = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantitySubject();
                quantities.Subject.usetype = row.usetype;
                quantities.Subject.Value = row.subject;
                //Company
                quantities.Company = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompany();
                Companies company = db.Companies.Find(row.company);
                quantities.Company.CompanyName = company.name;
                quantities.Company.CompanyAddress = company.address;
                quantities.Company.Country = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompanyCountry();
                quantities.Company.Country.Value = company.Countries.code;
                quantities.Company.Country.desc = company.Countries.name;
                //Quantity
                quantities.Quantity = new List<ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity>();
                ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity quantity = null;
                foreach (ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 6 && rs.company == row.company && rs.useType == row.useType && rs.subject == row.subject).ToList())
                {
                    //Quantity
                    quantity = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity();
                    quantity.SubstanceCode = new ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantitySubstanceCode();
                    quantity.SubstanceCode.Value = reportSubstances.Substances.code + ((reportSubstances.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;
                    quantity.Value = ((int?)reportSubstances.quantity != -1 && reportSubstances.quantity != null) ? ((int)reportSubstances.quantity).ToString() : "";
                    quantities.Quantity.Add(quantity);
                }
                totalRecieved.CompanyQuantity.Add(quantities);
            }

            return totalRecieved;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdReportId"></param>
        /// <returns></returns>
        private ODSReportingODSQuantitiesTotalImports getTotalImport(long pIdReportId) {
            ODSReportingODSQuantitiesTotalImports totalImport = new ODSReportingODSQuantitiesTotalImports();
            totalImport.ImportQuantity = new List<ODSReportingODSQuantitiesTotalImportsImportQuantity>();
            ODSReportingODSQuantitiesTotalImportsImportQuantity quantities = null;
            foreach (var row in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 7).Select(rs => new { rs.useType, rs.country, rs.subject, rs.UseTypes.usetype }).Distinct().ToList())
            {
                quantities = new ODSReportingODSQuantitiesTotalImportsImportQuantity();
                //Subject 
                quantities.Subject = new ODSReportingODSQuantitiesTotalImportsImportQuantitySubject();
                quantities.Subject.usetype = row.usetype;
                quantities.Subject.Value = row.subject;
                //Country
                quantities.Country = new ODSReportingODSQuantitiesTotalImportsImportQuantityCountry();
                Countries country = db.Countries.Find(row.country);
                quantities.Country.Value = country.code;
                quantities.Country.desc = country.name.Trim();
                //Quantity
                quantities.Quantity = new List<ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity>();
                ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity quantity = null;
                foreach (ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 7 && rs.country == row.country && rs.useType == row.useType && rs.subject == row.subject).ToList())
                {
                    //Quantity
                    quantity = new ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity();
                    quantity.SubstanceCode = new ODSReportingODSQuantitiesTotalImportsImportQuantityQuantitySubstanceCode();
                    quantity.SubstanceCode.Value = reportSubstances.Substances.code + ((reportSubstances.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;
                    quantity.Value = ((int?)reportSubstances.quantity != -1 && reportSubstances.quantity != null) ? ((int)reportSubstances.quantity).ToString() : "";
                    quantities.Quantity.Add(quantity);

                }
                totalImport.ImportQuantity.Add(quantities);
            }
            return totalImport;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdReportId"></param>
        /// <param name="pCompanyCode"></param>
        /// <param name="pYear"></param>
        /// <returns></returns>
        private ODSReportingODSQuantitiesTotalStocks getTotalStocks(long pIdReportId, string pCompanyCode, int pYear) {
            ODSReportingODSQuantitiesTotalStocks totalStocks = new ODSReportingODSQuantitiesTotalStocks();
            totalStocks.StocksQuantity = new List<ODSReportingODSQuantitiesTotalStocksStockQuantity>();

            ODSReportingODSQuantitiesTotalStocksStockQuantity quantities = null;
            foreach (var row in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 8).Select(rs => new { rs.useType, rs.stocksDate, rs.UseTypes.usetype }).Distinct().OrderBy(rs => rs.stocksDate).ToList())
            {
                quantities = new ODSReportingODSQuantitiesTotalStocksStockQuantity();
                //Subject 
                quantities.Subject = new ODSReportingODSQuantitiesTotalStocksStockQuantitySubject();
                quantities.Subject.usetype = row.usetype;
                quantities.date = row.stocksDate;

                //Quantity
                quantities.Quantity = new List<ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity>();
                ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity quantity = null;
                foreach (ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 8 && rs.useType == row.useType && rs.stocksDate == row.stocksDate).ToList())
                {
                    //Quantity
                    quantity = new ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity();
                    quantity.SubstanceCode = new ODSReportingODSQuantitiesTotalStocksStockQuantityQuantitySubstanceCode();
                    quantity.SubstanceCode.Value = reportSubstances.Substances.code + ((reportSubstances.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;
                    quantity.Value = ((int?)reportSubstances.quantity != -1 && reportSubstances.quantity != null) ? ((int)reportSubstances.quantity).ToString() : "";
                    List<StocksData> r = db.StocksData.Where(sd => sd.code == pCompanyCode && sd.stockYear == (pYear - 1).ToString() && sd.type == row.usetype && sd.is_virgin == reportSubstances.Substances.virgin && sd.substance_name_form == reportSubstances.Substances.code).ToList();
                    var previousYear = (r != null && r.Count > 0) ? r.Select(sd => sd.result).First().ToString() : "";
                    quantity.Description = reportSubstances.comment;
                    if (reportSubstances.stocksDate == "01-01")
                    {
                        quantity.stocksPrevYear = previousYear;
                    }
                    quantities.Quantity.Add(quantity);
                }

                totalStocks.StocksQuantity.Add(quantities);
            }
            return totalStocks;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdReportId"></param>
        /// <returns></returns>
        private ODSReportingODSQuantitiesProducerStocks getProducerStocks(long pIdReportId) {
            ODSReportingODSQuantitiesProducerStocks producerStocks = new ODSReportingODSQuantitiesProducerStocks();
            producerStocks.StocksQuantity = new List<ODSReportingODSQuantitiesProducerStocksStockQuantity>();
            ODSReportingODSQuantitiesProducerStocksStockQuantity quantities = null;

            foreach (var row in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 9).Select(rs => new { rs.useType, rs.subject, rs.stocksDate, rs.UseTypes.usetype }).Distinct().ToList())
            {
                quantities = new ODSReportingODSQuantitiesProducerStocksStockQuantity();
                //Subject 
                quantities.Subject = new ODSReportingODSQuantitiesProducerStocksStockQuantitySubject();
                quantities.Subject.usetype = row.usetype;
                quantities.Subject.Value = row.subject;
                quantities.date = row.stocksDate;

                //Quantity
                quantities.Quantity = new List<ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity>();
                ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity quantity = null;
                foreach (ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 9 && rs.useType == row.useType && rs.stocksDate == row.stocksDate).ToList())
                {
                    //Quantity
                    quantity = new ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity();
                    quantity.SubstanceCode = new ODSReportingODSQuantitiesProducerStocksStockQuantityQuantitySubstanceCode();
                    quantity.SubstanceCode.Value = reportSubstances.Substances.code + ((reportSubstances.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;
                    quantity.Value = ((int?)reportSubstances.quantity != -1 && reportSubstances.quantity != null) ? ((int)reportSubstances.quantity).ToString() : "";
                    quantities.Quantity.Add(quantity);
                }
                producerStocks.StocksQuantity.Add(quantities);
            }
            return producerStocks;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdReportId"></param>
        /// <returns></returns>
        private ODSReportingODSQuantitiesSalesEUMarket getSalesEUMarket(long pIdReportId) {
            ODSReportingODSQuantitiesSalesEUMarket salesEUMarket = new ODSReportingODSQuantitiesSalesEUMarket();
            salesEUMarket.SaleEUQuantity = new List<ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity>();
            ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity quantities = null;
            foreach (var row in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 10).Select(rs => new { rs.useType, rs.subject, rs.company, rs.UseTypes.usetype }).Distinct().ToList())
            {
                quantities = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity();
                //Subject 
                quantities.Subject = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantitySubject();
                quantities.Subject.usetype = row.usetype;
                quantities.Subject.Value = row.subject;
                //Company
                quantities.Company = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompany();
                CompaniesLazy company = db.CompaniesLazy.Find(row.company);
                quantities.Company.CompanyName = company.name;
                quantities.Company.CompanyAddress = company.address;
                quantities.Company.Country = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompanyCountry();
                quantities.Company.Country.Value = company.Countries.code;
                quantities.Company.Country.desc = company.Countries.name;
                //Quantity
                quantities.Quantity = new List<ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity>();
                ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity quantity = null;
                foreach (ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 10 && rs.company == row.company && rs.useType == row.useType).ToList())
                {
                    //Quantity
                    quantity = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity();
                    quantity.SubstanceCode = new ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantitySubstanceCode();
                    quantity.SubstanceCode.Value = reportSubstances.Substances.code + ((reportSubstances.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;
                    quantity.Value = ((int?)reportSubstances.quantity != -1 && reportSubstances.quantity != null) ? ((int)reportSubstances.quantity).ToString() : "";
                    quantities.Quantity.Add(quantity);

                }
                salesEUMarket.SaleEUQuantity.Add(quantities);

            }
            return salesEUMarket;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdReportId"></param>
        /// <returns></returns>
        private ODSReportingODSQuantitiesExportFromEU getExportFromEU(long pIdReportId) {
            ODSReportingODSQuantitiesExportFromEU exportFromEU = new ODSReportingODSQuantitiesExportFromEU();
            exportFromEU.ExportQuantity = new List<ODSReportingODSQuantitiesExportFromEUExportQuantity>();
            ODSReportingODSQuantitiesExportFromEUExportQuantity quantities = null;

            foreach (var row in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 11).Select(rs => new {rs.useType, rs.UseTypes.usetype, rs.country, rs.Countries.code,rs.Countries.name, rs.subject }).Distinct().ToList())
            {
                quantities = new ODSReportingODSQuantitiesExportFromEUExportQuantity();
                //Subject 
                quantities.Subject = new ODSReportingODSQuantitiesExportFromEUExportQuantitySubject();
                quantities.Subject.usetype = row.usetype;
                quantities.Subject.Value = row.subject;
                //Company
                quantities.Country = new ODSReportingODSQuantitiesExportFromEUExportQuantityCountry();
                quantities.Country.Value = row.code;
                quantities.Country.desc = row.name;

                //Quantity
                quantities.Quantity = new List<ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity>();
                ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity quantity = null;
                foreach (ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 11 && rs.country == row.country && rs.subject == row.subject).ToList())
                {

                    //Quantity
                    quantity = new ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity();
                    quantity.SubstanceCode = new ODSReportingODSQuantitiesExportFromEUExportQuantityQuantitySubstanceCode();
                    quantity.SubstanceCode.Value = reportSubstances.Substances.code + ((reportSubstances.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;
                    quantity.Value = ((int?)reportSubstances.quantity != -1 && reportSubstances.quantity != null) ? ((int)reportSubstances.quantity).ToString() : "";
                    quantities.Quantity.Add(quantity);
                }
                exportFromEU.ExportQuantity.Add(quantities);
            }
            return exportFromEU;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdReportId"></param>
        /// <returns></returns>
        private ODSReportingODSQuantitiesPauFdst getPauFdst(long pIdReportId) {
            ODSReportingODSQuantitiesPauFdst pauFdst = new ODSReportingODSQuantitiesPauFdst();
            pauFdst.ProcessQuantity = new List<ODSReportingODSQuantitiesPauFdstProcessQuantity>();
            ODSReportingODSQuantitiesPauFdstProcessQuantity quantities = null;
            foreach (ProcessByQyt paufdst in db.ProcessByQyt.Where(pbq => pbq.idODSReporting == pIdReportId).ToList())
            {
                quantities = new ODSReportingODSQuantitiesPauFdstProcessQuantity();
                quantities.Process = new ODSReportingODSQuantitiesPauFdstProcessQuantityProcess();

                quantities.Process.code = paufdst.Process.shortdesc;
                quantities.Process.comment = paufdst.comment;
                quantities.Process.containment = paufdst.containment;
                quantities.Process.substance = paufdst.Process.SubstanceCode;
                quantities.Process.Value = paufdst.Process.description;

                quantities.Emissions = new List<ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity>();
                ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity quantityE = null;
                foreach (ReportSubstancesProcess reportSubstaceProcess in db.ReportSubstancesProcess.Where(rsp => rsp.idProcessByQty == paufdst.id && rsp.idSection == 5).ToList())
                {
                    quantityE = new ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity();
                    quantityE.SubstanceCode = new ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityEmissionsSubstanceCode();
                    quantityE.SubstanceCode.Value = reportSubstaceProcess.Substances.code + ((reportSubstaceProcess.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantityE.SubstanceCode.virgin = reportSubstaceProcess.Substances.virgin;
                    quantityE.Value = ((int?)reportSubstaceProcess.quantity != -1 && reportSubstaceProcess.quantity != null) ? ((int)reportSubstaceProcess.quantity).ToString() : "";
                    quantityE.EstimatedValue = ((int?)reportSubstaceProcess.estimatedQuantity != -1 && reportSubstaceProcess.estimatedQuantity != null) ? ((int)reportSubstaceProcess.estimatedQuantity).ToString() : "";
                    quantities.Emissions.Add(quantityE);
                }

                quantities.MakeUp = new List<ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity>();
                ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity quantityM = null;
                foreach (ReportSubstancesProcess reportSubstaceProcess in db.ReportSubstancesProcess.Where(rsp => rsp.idProcessByQty == paufdst.id && rsp.idSection == 4).ToList())
                {
                    quantityM = new ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity();
                    quantityM.SubstanceCode = new ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityMakeUpSubstanceCode();
                    quantityM.SubstanceCode.Value = reportSubstaceProcess.Substances.code + ((reportSubstaceProcess.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantityM.SubstanceCode.virgin = reportSubstaceProcess.Substances.virgin;
                    quantityM.Value = ((int?)reportSubstaceProcess.quantity != -1 && reportSubstaceProcess.quantity != null) ? ((int)reportSubstaceProcess.quantity).ToString() : "";
                    quantityM.EstimatedValue = ((int?)reportSubstaceProcess.estimatedQuantity != -1 && reportSubstaceProcess.estimatedQuantity != null) ? ((int)reportSubstaceProcess.estimatedQuantity).ToString() : "";
                    quantities.MakeUp.Add(quantityM);
                }


                pauFdst.ProcessQuantity.Add(quantities);
                pauFdst.Comments = "";

            }

            return pauFdst;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string getUseWithinReporting()
        {
            return "";
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pIdReportId"></param>
        /// <returns></returns>
        private ODSReportingODSQuantitiesDestruction getDestructionTech(long pIdReportId) {
            ODSReportingODSQuantitiesDestruction destruction = new ODSReportingODSQuantitiesDestruction();
            destruction.DestructionQuantity = new List<ODSReportingODSQuantitiesDestructionDestructionQuantity>();
            ODSReportingODSQuantitiesDestructionDestructionQuantity quantities = null;
            foreach (var row in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 14).Select(rs => new { rs.destructionCode, rs.DestructionTechs.code ,rs.subject }).Distinct().ToList())
            {
                quantities = new ODSReportingODSQuantitiesDestructionDestructionQuantity();

                //DestructionTech 
                quantities.DestructionTechnology = new ODSReportingODSQuantitiesDestructionDestructionQuantityDestructionTechnology();
                quantities.DestructionTechnology.code = row.code;
                quantities.DestructionTechnology.Value = row.subject;
                //Quantity
                quantities.Quantity = new List<ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity>();
                ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity quantity = null;
                foreach (ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == pIdReportId && rs.idSection == 14 && rs.destructionCode == row.destructionCode && rs.subject == row.subject).ToList())
                {
                    //Quantity
                    quantity = new ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity();
                    quantity.SubstanceCode = new ODSReportingODSQuantitiesDestructionDestructionQuantityQuantitySubstanceCode();
                    quantity.SubstanceCode.Value = reportSubstances.Substances.code + ((reportSubstances.Substances.virgin) ? "(virgin)" : "(non-virgin)");
                    quantity.SubstanceCode.virgin = reportSubstances.Substances.virgin;
                    quantity.Value = ((int?)reportSubstances.quantity != -1 && reportSubstances.quantity != null) ? ((int)reportSubstances.quantity).ToString() : "";
                    quantities.Quantity.Add(quantity);
                }
                destruction.DestructionQuantity.Add(quantities);
            }
            return destruction;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pODSReportId"></param>
        /// <returns></returns>
        public System.IO.MemoryStream generateXML(long pODSReportId) {

            ODSEntities.ODSReporting report = db.ODSReporting.Find(pODSReportId);
            Models.ODSReporting gXML = new Models.ODSReporting();
            gXML.GeneralReportData = getGeneralData(report);
            gXML.ODSSubstances = getSubstances(db.SubstancesInReport.Where(sir => sir.reportId == pODSReportId).OrderBy(sir => sir.col).ToList());

            gXML.ODSQuantities = new ODSReportingODSQuantities();
            gXML.ODSQuantities.TotalProduction = getTotalProduction(pODSReportId); //Table3
            gXML.ODSQuantities.IndustrialRationalisation = getTotalIndustrial(pODSReportId); //Table4
            gXML.ODSQuantities.RecycledReclaimed = getTotalRecicled(pODSReportId); //Table5
            gXML.ODSQuantities.TotalRecieved = getTotalRecieved(pODSReportId); //Table6
            gXML.ODSQuantities.TotalImports = getTotalImport(pODSReportId); //Table7
            gXML.ODSQuantities.TotalStocks = getTotalStocks(pODSReportId, report.Companies.code,report.transactionYear); //Table8
            gXML.ODSQuantities.ProducerStocks = getProducerStocks(pODSReportId); //Table9
            gXML.ODSQuantities.SalesEUMarket = getSalesEUMarket(pODSReportId); //Table10
            gXML.ODSQuantities.ExportFromEU = getExportFromEU(pODSReportId); //Table11
            gXML.ODSQuantities.PauFdst = getPauFdst(pODSReportId); //Table12
            gXML.ODSQuantities.UseWithinReporting = getUseWithinReporting(); //Table13
            gXML.ODSQuantities.Destruction = getDestructionTech(pODSReportId); //Table14
            gXML.Comments = (report.comments != null)?report.comments:"";

            System.IO.MemoryStream stream = new System.IO.MemoryStream();
            System.Xml.Serialization.XmlSerializer serializer = new System.Xml.Serialization.XmlSerializer(typeof(Models.ODSReporting));
            serializer.Serialize(stream, gXML);

            stream.Position = 0;
            return stream;

        }

    }
}