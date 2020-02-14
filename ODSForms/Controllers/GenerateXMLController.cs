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

            // Create GeneralReportData

            xml.GeneralReportData = new Models.ODSReportingGeneralReportData();

            xml.GeneralReportData.status = odsReporting.M_Status.status;
            xml.GeneralReportData.lang = odsReporting.Companies.code;

            xml.GeneralReportData.Company = new Models.ODSReportingGeneralReportDataCompany();
            xml.GeneralReportData.Company.status = odsReporting.Companies.status.ToString();
            xml.GeneralReportData.Company.CompanyId = odsReporting.Companies.companyId;
            xml.GeneralReportData.Company.CompanyName = odsReporting.Companies.name;

            xml.GeneralReportData.Company.PostalAddress = new Models.ODSReportingGeneralReportDataCompanyPostalAddress();

            xml.GeneralReportData.Company.PostalAddress.StreetAddress = odsReporting.Companies.address;
            xml.GeneralReportData.Company.PostalAddress.City = odsReporting.Companies.city;
            xml.GeneralReportData.Company.PostalAddress.Region = odsReporting.Companies.region;
            xml.GeneralReportData.Company.PostalAddress.PostalCode = odsReporting.Companies.postalCode;

            xml.GeneralReportData.Company.Country = new Models.ODSReportingGeneralReportDataCompanyCountry();

            xml.GeneralReportData.Company.Country.Value = odsReporting.Companies.Countries.code;
            xml.GeneralReportData.Company.Country.desc = odsReporting.Companies.Countries.name;

            
            foreach (ContactInfo contactInfo in db.ContactInfo.Where(ci => ci.idODSReporting == odsReporting.idODSReporting).ToList())
            {
                ODSReportingGeneralReportDataCompanyContactInfo contacInfoXML = new ODSReportingGeneralReportDataCompanyContactInfo();
                contacInfoXML.ContactPerson = contactInfo.ContactPerson;
                contacInfoXML.Email = contactInfo.Email;
                contacInfoXML.FaxNumber = contactInfo.FaxNumber;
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
            
            // xml.GeneralReportData.SubmissionDate = ((DateTime)odsReporting.submissionDate);

            xml.GeneralReportData.TransactionYear = new Models.ODSReportingGeneralReportDataTransactionYear();

            xml.GeneralReportData.TransactionYear.valid = ((bool)odsReporting.transactionYear_valid);
            xml.GeneralReportData.TransactionYear.Value = odsReporting.transactionYear.ToString();

            //ODSSubstances

            foreach (SubstancesInReport reportSubstances in db.SubstancesInReport.Where(sir => sir.reportId == odsReporting.idODSReporting).ToList())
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

            xml.ODSQuantities.TotalProduction = new List<ODSReportingODSQuantitiesTotalProduction>();

            //xml.ODSQuantities.TotalProduction.ProductionQuantity = new List<ODSReportingODSQuantitiesTotalProductionProductionQuantity>();
            //xml.ODSQuantities.TotalProduction.ProductionQuantity.Quantity = new List<ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity>();
            
            foreach (int useType in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 3).Select(rs => rs.useType).Distinct().ToList())
            {
                 ODSReportingODSQuantitiesTotalProduction oDSReportingODSQuantitiesTotalProduction = new ODSReportingODSQuantitiesTotalProduction();
                foreach(ReportSubstances reportSubstances in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 3 && rs.useType == useType).ToList())
                {

                    oDSReportingODSQuantitiesTotalProduction.ProductionQuantity = new ODSReportingODSQuantitiesTotalProductionProductionQuantity();
                    oDSReportingODSQuantitiesTotalProduction.ProductionQuantity.Subject = new ODSReportingODSQuantitiesTotalProductionProductionQuantitySubject();

                    oDSReportingODSQuantitiesTotalProduction.ProductionQuantity.Subject.usetype = reportSubstances.UseTypes.usetype;

                    oDSReportingODSQuantitiesTotalProduction.ProductionQuantity.Subject.Value = reportSubstances.comment;

                    

                    ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity = new ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity();
                    oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity.SubstanceCode = new ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantitySubstanceCode();
                    oDSReportingODSQuantitiesTotalProduction.ProductionQuantity.Quantity = new List<ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity>();

                    foreach (ReportSubstances reportSubstances2 in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 3 && rs.useType == reportSubstances.useType).ToList())
                    {

                        var substanceCode = "";
                        if (reportSubstances2.Substances.virgin == true)
                        {
                            substanceCode = reportSubstances2.Substances.code + "(virgin)";
                        }
                        else
                        {
                            substanceCode = reportSubstances2.Substances.code + "(non-virgin)";
                        }
                        oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity.SubstanceCode.Value = substanceCode;
                        oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity.SubstanceCode.virgin = reportSubstances2.Substances.virgin;

                        oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity.Value = (int)reportSubstances2.quantity;

                        oDSReportingODSQuantitiesTotalProduction.ProductionQuantity.Quantity.Add(oDSReportingODSQuantitiesTotalProductionProductionQuantityQuantity);
                    }
                    
                }
                xml.ODSQuantities.TotalProduction.Add(oDSReportingODSQuantitiesTotalProduction);
            }

            //IndustrialRationalisation

            xml.ODSQuantities.IndustrialRationalisation = new List<ODSReportingODSQuantitiesIndustrialRationalisation>();

            foreach (ReportSubstances reportSubstance in db.ReportSubstances.Where(rs => rs.idODSReporting == odsReporting.idODSReporting && rs.idSection == 4).ToList())
            {
                ODSReportingODSQuantitiesIndustrialRationalisation oDSReportingODSQuantitiesIndustrialRationalisation = new ODSReportingODSQuantitiesIndustrialRationalisation();
                oDSReportingODSQuantitiesIndustrialRationalisation.CompanyQuantity = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity();
                oDSReportingODSQuantitiesIndustrialRationalisation.CompanyQuantity.Company = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompany();
                oDSReportingODSQuantitiesIndustrialRationalisation.CompanyQuantity.Company.Country = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompanyCountry();

                oDSReportingODSQuantitiesIndustrialRationalisation.CompanyQuantity.Company.CompanyName = reportSubstance.CompaniesLazy1.name;
                oDSReportingODSQuantitiesIndustrialRationalisation.CompanyQuantity.Company.CompanyAddress = reportSubstance.CompaniesLazy1.address;
                oDSReportingODSQuantitiesIndustrialRationalisation.CompanyQuantity.Company.Country.desc = reportSubstance.CompaniesLazy1.Countries.code;
                oDSReportingODSQuantitiesIndustrialRationalisation.CompanyQuantity.Company.Country.Value = reportSubstance.CompaniesLazy1.Countries.name;

                xml.ODSQuantities.IndustrialRationalisation.Add(oDSReportingODSQuantitiesIndustrialRationalisation);

            }


                //create the XML File

                MemoryStream stream = new MemoryStream();

                 serializer.Serialize(stream, xml);

            stream.Position = 0;
            return File(stream, "application/xml", "TestODS.xml");

        }
    }
}