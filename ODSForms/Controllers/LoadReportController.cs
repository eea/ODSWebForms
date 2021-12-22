using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Xml;
using System.Xml.Schema;
using ODSEntities;
using ODSForms.Models;
using ODSForms.Objects;

namespace ODSForms.Controllers
{
    public class LoadReportController : ControllerBase
    {
        private List<string> _errors;

        // GET: LoadReport
        public ActionResult Index()
        {
            Models.LoadReportModel myModel = new Models.LoadReportModel();
            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName;

            PageId = Objects.Constants.cteReportList;
            
            return View(myModel);
        }


        public JsonResult Upload()
        {
            JsonResult response = new JsonResult();
            JSONResponseModel resp = new JSONResponseModel();
            _errors = new List<string>();
            long reportId = -1;
            if (Request.Files.Count < 1)
            {
                resp.response = "FATAL";
                resp.message = "No files found in the request";
            }
            else {
                try
                {
                    HttpPostedFileBase file = Request.Files[0]; //Uploaded file
                                            
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                
                    BinaryReader b = new BinaryReader(file.InputStream);
                    byte[] binData = b.ReadBytes(file.ContentLength);
                    string xml = System.Text.Encoding.UTF8.GetString(binData);

                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(xml);
                   // XmlSecureResolver myResolver = new XmlSecureResolver(new XmlUrlResolver(), "http://serverName/data/");

                    XmlReaderSettings settings = new XmlReaderSettings();
                    settings.DtdProcessing = DtdProcessing.Ignore;
                    //settings.CloseInput = true;
                    settings.ValidationEventHandler += ValidationCallBack;
                    settings.ValidationType = ValidationType.Schema;
                    //System.Web.Hosting.HostingEnvironment.MapPath("~/SomePath")
                    settings.Schemas.Add(null, System.Web.Hosting.HostingEnvironment.MapPath(ConfigurationManager.AppSettings["LOADXSD"])); 

                    StringReader r = new StringReader(xml);
                    XmlReader validatingReader = XmlReader.Create(r, settings);
                    int countError = _errors.Count;
                    while (validatingReader.Read()) {


                    }
                    if (_errors.Count > countError) {
                        throw new XMLValidationException("");
                    }

                    reportId = loadFromXML(doc);
                    if (reportId == -1)
                    {
                        resp.response = "FATAL";
                        resp.message = "Report not loaded in the database. See the following errors.";
                        resp.data = _errors;
                    }
                    else if (_errors.Count>0) {
                        resp.response = "FAIL";
                        resp.message = "Report loaded in the database with the ID: " + reportId + " but it contains the following errors.";
                        resp.data = _errors;
                    }
                    else {
                        resp.response = "OK";
                        resp.message = "Report loaded in the database with the ID: " + reportId;
                    }
                    
                }
                catch (XmlException ex)
                {
                    removeData(reportId);
                    resp.response = "FATAL";
                    resp.message = "No well formated xml or similar error.";
                    if (ex.Message != "") resp.data.Add(ex.Message);
                    if (_errors.Count > 0)
                    {
                        resp.data.AddRange(_errors);
                    }
                }
                catch (XMLValidationException ex)
                {
                    removeData(reportId);
                    resp.response = "FATAL";
                    resp.message = "No valid xml.";
                    if (ex.Message != "") resp.data.Add(ex.Message);
                    if (_errors.Count > 0)
                    {
                        resp.data.AddRange(_errors);
                    }
                }
                catch (Exception ex) {
                    removeData(reportId);
                    resp.response = "FATAL";
                    resp.message = "Unkown error.";
                    if(ex.Message!="") resp.data.Add(ex.Message);
                    if (_errors.Count > 0) {
                        resp.data.AddRange(_errors);
                    }
                }
            }
            response = Json(resp, JsonRequestBehavior.AllowGet);
            return response;
        }

        private int getSectionId(int pNum) {
            return db.ReportSections.Where(rs => rs.num == pNum).First().id;
        }

        private void removeData(long pReportId) {

            if (pReportId > -1) {
                db.ODSReporting.Remove(db.ODSReporting.Find(pReportId));
            }
            
        }

        private long loadFromXML(XmlDocument pDoc) {
            XmlElement root = pDoc.DocumentElement;
            List<string> _errors = new List<string>();
            long reportId = -1;
            int nSubstances = 0;
            try
            {
                int companyId = checkCompany(root.SelectSingleNode("GeneralReportData/Company"));
                reportId = loadGralInfo(root.SelectSingleNode("GeneralReportData"), companyId);
                loadContacts(root.SelectNodes("GeneralReportData/Company/ContactInfo"), companyId, reportId);
                nSubstances = loadSubstances(root.SelectNodes("ODSSubstances/Substance"), reportId);

                loadTotalProduction(root.SelectSingleNode("ODSQuantities/TotalProduction"), reportId);
                loadIndustrialRationalisation(root.SelectSingleNode("ODSQuantities/IndustrialRationalisation"), reportId);
                loadRecycledReclaimed(root.SelectSingleNode("ODSQuantities/RecycledReclaimed"), reportId);
                loadTotalRecieved(root.SelectSingleNode("ODSQuantities/TotalRecieved"), reportId);
                loadTotalImports(root.SelectSingleNode("ODSQuantities/TotalImports"), reportId);
                loadTotalStocks(root.SelectSingleNode("ODSQuantities/TotalStocks"), reportId);
                loadProducerStocks(root.SelectSingleNode("ODSQuantities/ProducerStocks"), reportId);
                loadSalesEUMarket(root.SelectSingleNode("ODSQuantities/SalesEUMarket"), reportId);
                loadExportFromEU(root.SelectSingleNode("ODSQuantities/ExportFromEU"), reportId);
                loadPauFdst(root.SelectSingleNode("ODSQuantities/PauFdst"), reportId);
                loadDestruction(root.SelectSingleNode("ODSQuantities/Destruction"), reportId);

                storeInDB();

            }
            catch (Exception ex) {
                throw ex;
            }

            return reportId;

        }


        [Obsolete("loadObjectsFromXML is deprecated, please use loadFromXML instead.")]
        private XMLReport loadObjectsFromXML(XmlDocument pDoc) {
            XMLReport report = new XMLReport();
            XmlElement root = pDoc.DocumentElement;
            XmlNode gralNode = root.SelectSingleNode("ODSReporting/GeneralReportData");
            List<string> _errors = new List<string>();

            //1 GeneralReport Data
            report.General.Status = gralNode.Attributes["status"].Value;
            report.General.SubmissionDate = gralNode.SelectSingleNode("SubmissionDate").InnerText;
            report.General.TransactionYear = gralNode.SelectSingleNode("TransactionYear").InnerText;
            report.General.ValidYear = ((gralNode.SelectSingleNode("TransactionYear").Attributes["valid"].Value=="true")?true:false);
            XmlNode node = gralNode.SelectSingleNode("Company");
            //1.1 Company data
            report.General.Company.ID = node.SelectSingleNode("CompanyId").InnerText;
            report.General.Company.Name = node.SelectSingleNode("CompanyId").InnerText;
            report.General.Company.EoriCode = node.SelectSingleNode("EoriCode").InnerText;
            report.General.Company.VatCode = node.SelectSingleNode("EoriCode").InnerText;
            report.General.Company.Country.Desc = node.SelectSingleNode("Country").Attributes["desc"].Value;
            report.General.Company.Country.Code = node.SelectSingleNode("Country").InnerText;
            //1.1.1 Company postal data
            report.General.Company.PostalAddres.StreetAddress = node.SelectSingleNode("PostalAddress/StreetAddress").InnerText;
            report.General.Company.PostalAddres.City = node.SelectSingleNode("PostalAddress/City").InnerText;
            report.General.Company.PostalAddres.Region = node.SelectSingleNode("PostalAddress/Region").InnerText;
            report.General.Company.PostalAddres.PostalCode = node.SelectSingleNode("PostalAddress/PostalCode").InnerText;
            //1.1.2 Company contact info data
            XmlNodeList nodes = node.SelectNodes("ContactInfo");
            foreach (XmlNode contact in nodes) {
                XMLContactInfo myContact = new XMLContactInfo();
                myContact.Contactperson = contact.SelectSingleNode("ContactPerson").InnerText;
                myContact.Email = contact.SelectSingleNode("Email").InnerText;
                myContact.FaxNumber = contact.SelectSingleNode("FaxNumber").InnerText;
                myContact.Telephone = contact.SelectSingleNode("Telephone").InnerText;
                report.General.Company.Contacts.Add(myContact);
            }

            //1.1.3 Company actor data
            nodes = node.SelectSingleNode("Actor").ChildNodes;
            foreach (XmlNode actor in nodes)
            {
                report.General.Company.setActor(actor.Name, ((actor.InnerText == "true") ? true : false));
            }
            //2 Substances data
            nodes = root.SelectNodes("ODSSubstances/Substance");
            foreach (XmlNode substance in nodes)
            {
                XMLSubstance mySubstance = new XMLSubstance();
                mySubstance.Code = substance.SelectSingleNode("code").InnerText;
                mySubstance.Virgin = ((substance.Attributes["virgin"].Value == "true") ? true : false);
                report.Substances.Add(mySubstance);
            }

            //3 ODSQuantities
            //3.1 TotalProduction data
            nodes = root.SelectNodes("ODSQuantities/TotalProduction/ProductionQuantity");
            XMLTotalProduction totalProduction = new XMLTotalProduction();
            foreach (XmlNode element in nodes)
            {
                XMLProductionQuantity myQuantity = new XMLProductionQuantity();
                myQuantity.Code = element.SelectSingleNode("Subject").Attributes["usetype"].Value;
                myQuantity.OtherDesc = element.SelectSingleNode("Subject").InnerText;
                foreach (XmlNode quantity in element.SelectNodes("Quantity")) {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText)){
                        XMLQuantity mySubstance = new XMLQuantity();
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Quantities.Add(mySubstance);
                    }
                    else {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name  +  " (" + quantity.ParentNode.ParentNode.Name  + ") is not present in the substances list" );
                    }
                }
                totalProduction.addElement(myQuantity);
            }
            report.Nodes.Add(totalProduction);

            //3.2 IndustrialRationalisation data
            nodes = root.SelectNodes("ODSQuantities/IndustrialRationalisation/CompanyQuantity");
            XMLIndustrialRationalisation industrialRationalisation = new XMLIndustrialRationalisation();
            foreach (XmlNode element in nodes)
            {
                XMLCompanyQuantity myQuantity = new XMLCompanyQuantity();
                myQuantity.Company.Name = element.SelectSingleNode("Company/CompanyName").InnerText;
                myQuantity.Company.Address = element.SelectSingleNode("Company/CompanyAddress").InnerText;
                myQuantity.Company.Country.Code = element.SelectSingleNode("Company/Country").InnerText;
                myQuantity.Company.Country.Desc = element.SelectSingleNode("Company/Country").Attributes["desc"].Value;
                myQuantity.Code = element.SelectSingleNode("Subject").Attributes["usetype"].Value;
                myQuantity.OtherDesc = element.SelectSingleNode("Subject").InnerText;
                foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText))
                    {
                        XMLQuantity mySubstance = new XMLQuantity();
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Quantities.Add(mySubstance);
                    }
                    else
                    {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name + " (" + quantity.ParentNode.ParentNode.Name + ") is not present in the substances list");
                    }

                }
                industrialRationalisation.addElement(myQuantity);
            }
            report.Nodes.Add(industrialRationalisation);

            //3.3 RecycledReclaimed data
            nodes = root.SelectNodes("ODSQuantities/RecycledReclaimed/RecycledReclaimedQuantity");
            XMLRecycledReclaimed recycledReclaimed = new XMLRecycledReclaimed();
            foreach (XmlNode element in nodes)
            {
                XMLRecycledReclaimedQuantity myQuantity = new XMLRecycledReclaimedQuantity();
                myQuantity.Code = element.SelectSingleNode("Subject").Attributes["usetype"].Value;
                myQuantity.OtherDesc = element.SelectSingleNode("Subject").InnerText;
                foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText))
                    {
                        XMLQuantity mySubstance = new XMLQuantity();
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Quantities.Add(mySubstance);
                    }
                    else
                    {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name + " (" + quantity.ParentNode.ParentNode.Name + ") is not present in the substances list");
                    }
                }
                recycledReclaimed.addElement(myQuantity);
            }
            report.Nodes.Add(recycledReclaimed);

            //3.4 TotalRecieved data
            nodes = root.SelectNodes("ODSQuantities/TotalRecieved/CompanyQuantity");
            XMLTotalRecieved totalRecieved = new XMLTotalRecieved();
            foreach (XmlNode element in nodes)
            {
                XMLCompanyQuantity myQuantity = new XMLCompanyQuantity();
                myQuantity.Company.Name = element.SelectSingleNode("Company/CompanyName").InnerText;
                myQuantity.Company.Address = element.SelectSingleNode("Company/CompanyAddress").InnerText;
                myQuantity.Company.Country.Code = element.SelectSingleNode("Company/Country").InnerText;
                myQuantity.Company.Country.Desc = element.SelectSingleNode("Company/Country").Attributes["desc"].Value;
                myQuantity.Code = element.SelectSingleNode("Subject").Attributes["usetype"].Value;
                myQuantity.OtherDesc = element.SelectSingleNode("Subject").InnerText;
                foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText))
                    {
                        XMLQuantity mySubstance = new XMLQuantity();
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Quantities.Add(mySubstance);
                    }
                    else
                    {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name + " (" + quantity.ParentNode.ParentNode.Name + ") is not present in the substances list");
                    }
                }
                totalRecieved.addElement(myQuantity);
            }
            report.Nodes.Add(totalRecieved);

            //3.5 TotalImports data
            nodes = root.SelectNodes("ODSQuantities/TotalImports/ImportQuantity");
            XMLTotalImports totalImports = new XMLTotalImports();
            foreach (XmlNode element in nodes)
            {

                XMLImportQuantity myQuantity = new XMLImportQuantity();
                myQuantity.Country.Code = element.SelectSingleNode("Country").InnerText;
                myQuantity.Country.Desc = element.SelectSingleNode("Country").Attributes["desc"].Value;
                myQuantity.Code = element.SelectSingleNode("Subject").Attributes["usetype"].Value;
                myQuantity.OtherDesc = element.SelectSingleNode("Subject").InnerText;
                myQuantity.Customsprocedure = element.SelectSingleNode("CustomsProcedure").Value;
                foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText))
                    {
                        XMLQuantity mySubstance = new XMLQuantity();
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Quantities.Add(mySubstance);
                    }
                    else
                    {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name + " (" + quantity.ParentNode.ParentNode.Name + ") is not present in the substances list");
                    }
                }
                totalImports.addElement(myQuantity);
            }
            report.Nodes.Add(totalImports);
            //3.6 TotalStocks data
            nodes = root.SelectNodes("ODSQuantities/TotalStocks/StockQuantity");
            XMLTotalStocks totalStocks = new XMLTotalStocks();
            foreach (XmlNode element in nodes)
            {
                XMLStockQuantityExtended myQuantity = new XMLStockQuantityExtended();
                myQuantity.Date = element.Attributes["date"].Value;
                myQuantity.Code = element.SelectSingleNode("Subject").Attributes["usetype"].Value;
                myQuantity.OtherDesc = element.SelectSingleNode("Subject").InnerText;
                foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText))
                    {
                        XMLQuantityExtended mySubstance = new XMLQuantityExtended();
                        mySubstance.AditionalValue = quantity.Attributes["stocksPrevYear"].Value;
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Quantities.Add(mySubstance);
                    }
                    else
                    {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name + " (" + quantity.ParentNode.ParentNode.Name + ") is not present in the substances list");
                    }
                }
                totalStocks.addElement(myQuantity);
            }
            report.Nodes.Add(totalStocks);
            //3.7 ProducerStocks data
            nodes = root.SelectNodes("ODSQuantities/ProducerStocks/StockQuantity");
            XMLProducerStocks producerStocks = new XMLProducerStocks();
            foreach (XmlNode element in nodes)
            {
                XMLStockQuantity myQuantity = new XMLStockQuantity();
                myQuantity.Date = element.Attributes["date"].Value;
                myQuantity.Code = element.SelectSingleNode("Subject").Attributes["usetype"].Value;
                myQuantity.OtherDesc = element.SelectSingleNode("Subject").InnerText;
                foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText))
                    {
                        XMLQuantity mySubstance = new XMLQuantity();
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Quantities.Add(mySubstance);
                    }
                    else
                    {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name + " (" + quantity.ParentNode.ParentNode.Name + ") is not present in the substances list");
                    }
                }
                producerStocks.addElement(myQuantity);
            }
            report.Nodes.Add(producerStocks);
            //3.8 SalesEUMarket data
            nodes = root.SelectNodes("ODSQuantities/SalesEUMarket/SaleEUQuantity");
            XMLSalesEUMarket saleEUQuantity = new XMLSalesEUMarket();
            foreach (XmlNode element in nodes)
            {
                XMLSaleEUQuantity myQuantity = new XMLSaleEUQuantity();
                myQuantity.Company.Name = element.SelectSingleNode("Company/CompanyName").Value;
                myQuantity.Company.Address = element.SelectSingleNode("Company/CompanyAddress").Value;
                myQuantity.Company.Country.Code = element.SelectSingleNode("Company/Country").Value;
                myQuantity.Company.Country.Desc = element.SelectSingleNode("Company/Country").Attributes["desc"].Value;
                myQuantity.Code = element.SelectSingleNode("Subject").Attributes["usetype"].Value;
                myQuantity.OtherDesc = element.SelectSingleNode("Subject").InnerText;
                foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText))
                    {
                        XMLQuantity mySubstance = new XMLQuantity();
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Quantities.Add(mySubstance);
                    }
                    else
                    {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name + " (" + quantity.ParentNode.ParentNode.Name + ") is not present in the substances list");
                    }
                }
                saleEUQuantity.addElement(myQuantity);
            }
            report.Nodes.Add(saleEUQuantity);
            //3.9 ExportFromEU data
            nodes = root.SelectNodes("ODSQuantities/ExportFromEU/ExportQuantity");
            XMLExportFromEU exportFromEU = new XMLExportFromEU();
            foreach (XmlNode element in nodes)
            {
                XMLExportQuantity myQuantity = new XMLExportQuantity();
                myQuantity.Country.Code = element.SelectSingleNode("Company/Country").Value;
                myQuantity.Country.Desc = element.SelectSingleNode("Company/Country").Attributes["desc"].Value;
                myQuantity.Code = element.SelectSingleNode("Subject").Attributes["usetype"].Value;
                myQuantity.OtherDesc = element.SelectSingleNode("Subject").InnerText;
                foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText))
                    {
                        XMLQuantity mySubstance = new XMLQuantity();
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Quantities.Add(mySubstance);
                    }
                    else
                    {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name + " (" + quantity.ParentNode.ParentNode.Name + ") is not present in the substances list");
                    }
                }
                exportFromEU.addElement(myQuantity);
            }
            report.Nodes.Add(exportFromEU);
            //3.10 PauFdst data
            nodes = root.SelectNodes("ODSQuantities/PauFdst/ProcessQuantity");
            XMLPauFdst pauFdst = new XMLPauFdst();
            foreach (XmlNode element in nodes)
            {
                XMLProcessQuantity myQuantity = new XMLProcessQuantity();
                myQuantity.Code = element.SelectSingleNode("Process").Attributes["desc"].Value;
                myQuantity.Comment = element.SelectSingleNode("Process").Attributes["comment"].Value;
                myQuantity.Containment = element.SelectSingleNode("Process").Attributes["containment"].Value;
                myQuantity.Substance = element.SelectSingleNode("Process").Attributes["substance"].Value;

                foreach (XmlNode quantity in element.SelectNodes("Emissions/Quantity"))
                {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText))
                    {
                        XMLQuantityPauFdst mySubstance = new XMLQuantityPauFdst();
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Emissions.Add(mySubstance);
                    }
                    else
                    {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name + " (" + quantity.ParentNode.ParentNode.Name + ") is not present in the substances list");
                    }
                }
                foreach (XmlNode quantity in element.SelectNodes("Emissions/MakeUp"))
                {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText))
                    {
                        XMLQuantityPauFdst mySubstance = new XMLQuantityPauFdst();
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Emissions.Add(mySubstance);
                    }
                    else
                    {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name + " (" + quantity.ParentNode.ParentNode.Name + ") is not present in the substances list");
                    }
                }
                pauFdst.addElement(myQuantity);
            }
            report.Nodes.Add(pauFdst);
            //3.11 UseWithinReporting data
            //3.12 Destruction data
            nodes = root.SelectNodes("ODSQuantities/Destruction/DestructionQuantity");
            XMLDestruction destruction = new XMLDestruction();
            foreach (XmlNode element in nodes)
            {
                XMLDestructionQuantity myQuantity = new XMLDestructionQuantity();
                myQuantity.OtherDesc = element.SelectSingleNode("DestructionTechnology").Value;
                myQuantity.Code = element.SelectSingleNode("DestructionTechnology").Attributes["code"].Value;
                foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                {
                    if (report.Substances.Select(s => s.Code).ToList().Contains(quantity.SelectSingleNode("SubstanceCode").InnerText))
                    {
                        XMLQuantity mySubstance = new XMLQuantity();
                        mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                        mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                        mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                        myQuantity.Quantities.Add(mySubstance);
                    }
                    else
                        {
                        _errors.Add("The substance " + quantity.SelectSingleNode("SubstanceCode").InnerText + " in the " + quantity.ParentNode.Name + " (" + quantity.ParentNode.ParentNode.Name + ") is not present in the substances list");
                    }
                }
                destruction.addElement(myQuantity);
            }
            report.Nodes.Add(destruction);

            //4 Comments data
            report.Comments = root.SelectSingleNode("Comments").Value;


            return report;

        }

        /// <summary>
        /// Creates the new report 
        /// </summary>
        /// <param name="pNode">The GeneralReportData node in the XML</param>
        /// <returns></returns>
        private long loadGralInfo(XmlNode pNode, int pCompanyId)
        {

            ODSEntities.ODSReporting myReport = new ODSEntities.ODSReporting();
            //1 GeneralReport Data
            string code = pNode.Attributes["status"].Value;
            var result = db.M_Status.Where(s => s.status ==code);
            if (result == null || result.ToList().Count == 0)
            {
                myReport.status = 3;
                _errors.Add("The status described in the xml (" + pNode.Attributes["status"].Value  + ") doesn't exists. The status in the report will be set to INCOMPLETE.");
            }
            else {
                myReport.status = result.Select(r => r.id).First();
            }
            DateTime date;
            if (pNode.SelectSingleNode("SubmissionDate").InnerText != "")
            {
                if (!DateTime.TryParse(pNode.SelectSingleNode("SubmissionDate").InnerText, out date))
                {
                    _errors.Add("The submission date " + pNode.SelectSingleNode("SubmissionDate").InnerText + " is a wrong date.");
                }
                else
                {
                    myReport.submissionDate = date;
                }
            }
            else if(myReport.status==Constants.cteSubmitted)
            {
                _errors.Add("The submission date is mandatory because the status is submitted.");
                throw new XMLValidationException("Logical errror");
            }


            int year = 0;
            if (pNode.SelectSingleNode("TransactionYear").InnerText == "" || !int.TryParse(pNode.SelectSingleNode("TransactionYear").InnerText, out year))
            {
                _errors.Add("The transaction year " + pNode.SelectSingleNode("SubmissionDate").InnerText + " is a wrong or missing.");
                throw new Exception("Error with the transaction year.");
            }
            else {
                myReport.transactionYear = year;
            }
            if (pNode.Attributes["xml:lang"].Value == "")
            {
                myReport.xml_lang = "en";
                _errors.Add("Language not reported. Language will be set to english.");
            }
            else {
                myReport.xml_lang = pNode.Attributes["xml:lang"].Value;
            }
            myReport.transactionYear_valid = ((pNode.SelectSingleNode("TransactionYear").Attributes["valid"].Value == "true") ? true : false);
            //1.1.3 Company actor data
            myReport.actor_NoReporting = ((pNode.SelectSingleNode("Company/Actor/NoReporting").InnerText == "true") ? true : false);
            myReport.actor_Producer = ((pNode.SelectSingleNode("Company/Actor/Producer").InnerText == "true") ? true : false);
            myReport.actor_Importer = ((pNode.SelectSingleNode("Company/Actor/Importer").InnerText == "true") ? true : false);
            myReport.actor_Exporter = ((pNode.SelectSingleNode("Company/Actor/Exporter").InnerText == "true") ? true : false);
            myReport.actor_ProcessAgent = ((pNode.SelectSingleNode("Company/Actor/ProcessAgent").InnerText == "true") ? true : false);
            myReport.actorFeedstock = ((pNode.SelectSingleNode("Company/Actor/Feedstock").InnerText == "true") ? true : false);
            myReport.actor_Destruction = ((pNode.SelectSingleNode("Company/Actor/Destruction").InnerText == "true") ? true : false);
            myReport.company = pCompanyId;

            db.ODSReporting.Add(myReport);
            storeInDB();
            return myReport.idODSReporting;

        }
        
        /// <summary>
        /// Checks if the company exists
        /// </summary>
        /// <param name="pNode">The GeneralReportData/Company node in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private int checkCompany(XmlNode pNode)
        {
            string companyId = pNode.SelectSingleNode("CompanyId").InnerText;
            if (companyId != ((Traveler)Session["TRAVELER"]).CompanyCode)
            {
                //The company code reported in the XML doesn't exist. FATAL
                throw new Exception("Error. Company reported in the XML is not the same than the current company");
            }
            var result = db.Companies.Where(c => c.companyId == companyId);
            if (result == null || result.ToList().Count == 0)
            {
                //The company code reported in the XML doesn't exist. FATAL
                throw new Exception("Error. Company reported in the XML does't exist");
            }
            else
            {
                return result.ToList().First().id;
            }

        }

        /// <summary>
        /// Prepares and loads the contacts of the company in the ContactInfo table. 
        /// </summary>
        /// <param name="pNodes">List of the GeneralReportData/Company/ContactInfo nodes in the XML</param>
        /// <param name="pCompanyId">Id of the new company (must exists)</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadContacts(XmlNodeList pNodes, int pCompanyId, long pIdODSReporting) {
            foreach (XmlNode contact in pNodes)
            {
                string _contact = contact.SelectSingleNode("ContactPerson").InnerText;
                var result = db.ContactInfo.Where(ci => ci.ContactPerson == _contact && ci.idCompany == pCompanyId && ci.idODSReporting == pIdODSReporting);

                if (result == null || result.ToList().Count == 0)
                {
                    ContactInfo myContact = new ContactInfo();
                    myContact.idCompany = pCompanyId;
                    myContact.idODSReporting = pIdODSReporting;
                    myContact.ContactPerson = contact.SelectSingleNode("ContactPerson").InnerText;
                    myContact.Email = contact.SelectSingleNode("Email").InnerText;
                    myContact.FaxNumber = contact.SelectSingleNode("FaxNumber").InnerText;
                    myContact.Telephone = contact.SelectSingleNode("Telephone").InnerText;
                    db.ContactInfo.Add(myContact);
                }
                else {
                    //If the name exists do nothing
                }
               
            }
        }
        
        /// <summary>
        /// Prepares and loads the list of the substances in the table SubstancesInReport
        /// </summary>
        /// <param name="pNodes">List of the ODSSubstances/Substance nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private int loadSubstances(XmlNodeList pNodes,long pIdODSReporting) {
            foreach (XmlNode substance in pNodes)
            {
                long code = getSubstanceId(substance.SelectSingleNode("Code").InnerText, ((substance.Attributes["virgin"].Value == "true") ? true : false));
                if (code>-1)
                {
                    SubstancesInReport mySubstance = new SubstancesInReport();
                    mySubstance.substanceId= code;
                    mySubstance.reportId = pIdODSReporting;
                    db.SubstancesInReport.Add(mySubstance);
                }
                else
                {
                    _errors.Add("The substance " + substance.SelectSingleNode("code").InnerText + " (" + ((substance.Attributes["virgin"].Value == "true") ? "virgin" : "no virgin") + ") in the substances list in the XML doesn't exist in the database");
                    throw new Exception("Error loading the substance list");
                }
                storeInDB(); //We must store the list of the substances, because we will use to compare then following substances.
            }
            return pNodes.Count;
        }
        
        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the ProductionQuantity nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadTotalProduction(XmlNode pNode, long pIdODSReporting) {
            //Check if there are repeted usetypes.
            List<string> lst = pNode.SelectNodes("ProductionQuantity/Subject//@usetype").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();
            foreach (string value in lst)
            {
                if (pNode.SelectNodes("ProductionQuantity/Subject[@usetype='" + value + "']").Count > 1 && value !="other")
                {
                    throw new XMLValidationException("The usetype " + value + " appears more than one time in TotalProduction/ProductionQuantity.");
                }
            }
            foreach (XmlNode element in pNode.SelectNodes("ProductionQuantity"))
            {
                long usetype = getUseTypeId(element.SelectSingleNode("Subject").Attributes["usetype"].Value);
                if (usetype > -1)
                {
                    foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                    {
                        long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                        if (substance > -1)
                        {
                            if (isInSubstanceList(pIdODSReporting,substance)) {
                                ReportSubstances myElement = new ReportSubstances();
                                myElement.idODSReporting = pIdODSReporting;
                                myElement.idSection = getSectionId(Constants.cteScreen3);
                                myElement.useType = (int)usetype;
                                myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                myElement.idSubstance = substance;
                                myElement.quantity = (quantity.SelectSingleNode("Value").InnerText=="")? (decimal?)(null):decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                db.ReportSubstances.Add(myElement);
                            }
                            else {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                            }
                        }
                        else
                        {
                            _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                        }
                    }
                }
                else
                {
                    //Usetype doesn't exists, markit as error
                    _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                }
            }
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the IndustrialRationalisation nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadIndustrialRationalisation(XmlNode pNode, long pIdODSReporting)
        {
            //All the usetypes for this section
            List<string> lstUseTypes = pNode.SelectNodes("CompanyQuantity/Subject//@usetype").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();

            foreach (string value in lstUseTypes)
            {
                Log.info("loadIndustrialRationalisation lstUseTypes: " + value);
                XmlNodeList selectedSubects = pNode.SelectNodes("CompanyQuantity/Subject[@usetype='" + value + "']");
                if (selectedSubects.Count > 1 && value != "other")
                {
                    Log.info("loadIndustrialRationalisation lstUseTypes: " + value + "has more than 1 result");
                    //Ask for the country if the subject appears more than one times
                    foreach (XmlNode subject in selectedSubects)
                    {
                        XmlNode parent = subject.ParentNode;
                        string country = parent.SelectSingleNode("Company/Country").InnerText;
                        string company = parent.SelectSingleNode("Company/CompanyName").InnerText;
                        string address = parent.SelectSingleNode("Company/CompanyAddress").InnerText;
                        Log.info("loadIndustrialRationalisation Company: " + country + "/" + company + "/" + address);
                        //Should we check the subject description value when it is "other"??
                        XmlNodeList selectedCompanies = pNode.SelectNodes("CompanyQuantity[Subject/@usetype='" + value + "' and Company/Country='" + country + "' and Company/CompanyName='" + company + "' and Company/CompanyAddress='" + address + "']");
                        Log.info("loadIndustrialRationalisation selectedCompanies.Count: " + selectedCompanies.Count.ToString());
                        if (selectedCompanies.Count > 1)
                        {
                            throw new XMLValidationException("The usetype " + value + " for " + company + "(" + address + ") / " + country + " appears more than one time in IndustrialRationalisation/CompanyQuantity.");
                        }
                    }
                    //throw new XMLValidationException("The usetype " + value + " appears more than one time in IndustrialRationalisation/CompanyQuantity.");
                }
            }

            foreach (XmlNode element in pNode.SelectNodes("CompanyQuantity"))
            {
                long usetype = getUseTypeId(element.SelectSingleNode("Subject").Attributes["usetype"].Value);
                if (usetype > -1)
                {
                    //Search if the comany exists
                    int company = -1;
                    string companyName = element.SelectSingleNode("Company/CompanyName").InnerText;
                    string companyAddress = element.SelectSingleNode("Company/CompanyAddress").InnerText;
                    int country = getCountryId(element.SelectSingleNode("Company/Country").InnerText);
                    if (country > -1)
                    {
                        company = getCompanyId(companyName, companyAddress, country);
                        if (company < 0)
                        {
                            CompaniesLazy newCompany = new CompaniesLazy();
                            newCompany.name = companyName;
                            newCompany.address = companyAddress;
                            newCompany.country = country;
                            db.CompaniesLazy.Add(newCompany);
                            storeInDB();
                            company = newCompany.id;
                        }

                        foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                        {
                            long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                            if (substance > -1)
                            {
                                if (isInSubstanceList(pIdODSReporting, substance))
                                {
                                    ReportSubstances myElement = new ReportSubstances();
                                    myElement.idODSReporting = pIdODSReporting;
                                    myElement.idSection = getSectionId(Constants.cteScreen4);
                                    myElement.useType = (int)usetype;
                                    myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                    myElement.idSubstance = substance;
                                    myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(null) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    myElement.company = company;
                                    db.ReportSubstances.Add(myElement);
                                }
                                else
                                {
                                    _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                                }
                            }
                            else
                            {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                            }
                        }


                    }
                    else
                    {
                        _errors.Add("The country " + element.SelectSingleNode("Company/Country").InnerText + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't exist");
                    }
                }
                else
                {
                    _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                }
            }
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the RecycledReclaimed nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadRecycledReclaimed(XmlNode pNode, long pIdODSReporting) {

            List<string> lst = pNode.SelectNodes("RecycledReclaimedQuantity/Subject//@usetype").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();
            foreach (string value in lst)
            {
                if (pNode.SelectNodes("RecycledReclaimedQuantity/Subject[@usetype='" + value + "']").Count > 1 && value != "other")
                {
                    throw new XMLValidationException("The usetype " + value + " appears more than one time in RecycledReclaimed/RecycledReclaimedQuantity.");
                }
            }

            foreach (XmlNode element in pNode.SelectNodes("RecycledReclaimedQuantity"))
            {
                long usetype = getUseTypeId(element.SelectSingleNode("Subject").Attributes["usetype"].Value);
                if (usetype > -1)
                {
                    foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                    {
                        long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                        if (substance > -1)
                        {
                            if (isInSubstanceList(pIdODSReporting,substance)) {
                                ReportSubstances myElement = new ReportSubstances();
                                myElement.idODSReporting = pIdODSReporting;
                                myElement.idSection = getSectionId(Constants.cteScreen5);
                                myElement.useType = (int)usetype;
                                myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                myElement.idSubstance = substance;
                                myElement.quantity = (quantity.SelectSingleNode("Value").InnerText=="")? (decimal?)(null):decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                db.ReportSubstances.Add(myElement);
                            }
                            else {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                            }
                        }
                        else
                        {
                            _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                        }
                    }
                }
                else
                {
                    //Usetype doesn't exists, markit as error
                    _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                }
            }
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the TotalRecieved nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadTotalRecieved(XmlNode pNode, long pIdODSReporting)
        {
            //All the usetypes for this section
            List<string> lstUseTypes = pNode.SelectNodes("CompanyQuantity/Subject//@usetype").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();

            foreach (string value in lstUseTypes)
            {
                Log.info("loadTotalRecieved lstUseTypes: " + value);
                XmlNodeList selectedSubjects = pNode.SelectNodes("CompanyQuantity/Subject[@usetype='" + value + "']");
                if (selectedSubjects.Count > 1 && value != "other")
                {
                    Log.info("loadTotalRecieved lstUseTypes: " + value + "has more than 1 result");
                    //Ask for the country if the subject appears more than one times
                    foreach (XmlNode subject in selectedSubjects)
                    {
                        XmlNode parent = subject.ParentNode;
                        string country = parent.SelectSingleNode("Company/Country").InnerText;
                        string company = parent.SelectSingleNode("Company/CompanyName").InnerText;
                        string address = parent.SelectSingleNode("Company/CompanyAddress").InnerText;
                        Log.info("loadTotalRecieved Company: " + country + "/" + company + "/" + address);
                        //Should we check the subject description value when it is "other"??
                        XmlNodeList selectedCompanies = pNode.SelectNodes("CompanyQuantity[Subject/@usetype='" + value + "' and Company/Country='" + country + "' and Company/CompanyName='" + company + "' and Company/CompanyAddress='" + address + "']");
                        Log.info("loadTotalRecieved selectedCompanies.Count: " + selectedCompanies.Count.ToString());
                        if (selectedCompanies.Count > 1)
                        {
                            throw new XMLValidationException("The usetype " + value + " for " + company + "(" + address + ") / " + country + " appears more than one time in TotalRecieved/CompanyQuantity.");
                        }
                    }
                    //throw new XMLValidationException("The usetype " + value + " appears more than one time in TotalRecieved/CompanyQuantity.");
                }
            }

            foreach (XmlNode element in pNode.SelectNodes("CompanyQuantity"))
            {
                long usetype = getUseTypeId(element.SelectSingleNode("Subject").Attributes["usetype"].Value);
                if (usetype > -1)
                {
                    //Search if the comany exists
                    int company = -1;
                    string companyName = element.SelectSingleNode("Company/CompanyName").InnerText;
                    string companyAddress = element.SelectSingleNode("Company/CompanyAddress").InnerText;
                    int country = getCountryId(element.SelectSingleNode("Company/Country").InnerText);
                    if (country > -1)
                    {
                        company = getCompanyId(companyName, companyAddress, country);
                        if (company <0)
                        {
                            CompaniesLazy newCompany = new CompaniesLazy();
                            newCompany.name = companyName;
                            newCompany.address = companyAddress;
                            newCompany.country = country;
                            db.CompaniesLazy.Add(newCompany);
                            storeInDB();
                            company = newCompany.id;
                        }

                        foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                        {
                            long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                            if (substance > -1)
                            {
                                if (isInSubstanceList(pIdODSReporting, substance))
                                {
                                    ReportSubstances myElement = new ReportSubstances();
                                    myElement.idODSReporting = pIdODSReporting;
                                    myElement.idSection = getSectionId(Constants.cteScreen6);
                                    myElement.useType = (int)usetype;
                                    myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                    myElement.idSubstance = substance;
                                    myElement.quantity = (quantity.SelectSingleNode("Value").InnerText=="")? (decimal?)(null):decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    myElement.company = company;
                                    db.ReportSubstances.Add(myElement);
                                }
                                else
                                {
                                    _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                                }
                            }
                            else
                            {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                            }
                        }


                    }
                    else {
                        _errors.Add("The country " + element.SelectSingleNode("Company/Country").InnerText + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't exist");
                    }
                }
                else
                {
                    _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                }
            }
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the TotalImports nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadTotalImports(XmlNode pNode, long pIdODSReporting)
        {
            //All the usetypes for this section
            List<string> lstUseTypes = pNode.SelectNodes("ImportQuantity/Subject//@usetype").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();

            foreach (string value in lstUseTypes)
            {
                Log.info("loadTotalImports lstUseTypes: " + value);
                XmlNodeList selectedSubjects = pNode.SelectNodes("ImportQuantity/Subject[@usetype='" + value + "']");
                if (selectedSubjects.Count > 1 && value != "other")
                {
                    Log.info("loadTotalImports lstUseTypes: " + value + "has more than 1 result");
                    //Ask for the country if the subject appears more than one times
                    foreach (XmlNode subject in selectedSubjects)
                    {
                        XmlNode parent = subject.ParentNode;
                        string country = parent.SelectSingleNode("Country").InnerText;
                        string customsProcedure = parent.SelectSingleNode("CustomsProcedure").InnerText;
                        Log.info("loadTotalImports Country: " + country + "/ Customs Procedure: " + customsProcedure);
                        //Should we check the subject description value when it is "other"??
                        XmlNodeList selectedOptions = pNode.SelectNodes("ImportQuantity[Subject/@usetype='" + value + "' and Country='" + country + "' and CustomsProcedure='" + customsProcedure + "']");
                        Log.info("loadTotalImports selectedOptions.Count: " + selectedOptions.Count.ToString());
                        if (selectedOptions.Count > 1)
                        {
                            throw new XMLValidationException("The usetype " + value + " for " + country + " and " + customsProcedure + " appears more than one time in TotalImports/ImportQuantity.");
                        }
                    }
                    //throw new XMLValidationException("The usetype " + value + " appears more than one time in TotalImports/ImportQuantity.");
                }
            }

            foreach (XmlNode element in pNode.SelectNodes("ImportQuantity"))
            {
                long usetype = getUseTypeId(element.SelectSingleNode("Subject").Attributes["usetype"].Value);
                if (usetype > -1)
                {
                    int country = getCountryId(element.SelectSingleNode("Country").InnerText);
                    if (country > -1)
                    {
                        foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                        {
                            long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                            if (substance > -1)
                            {
                                if (isInSubstanceList(pIdODSReporting, substance))
                                {
                                    ReportSubstances myElement = new ReportSubstances();
                                    myElement.idODSReporting = pIdODSReporting;
                                    myElement.idSection = getSectionId(Constants.cteScreen7);
                                    myElement.useType = (int)usetype;
                                    myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                    myElement.idSubstance = substance;
                                    myElement.country = country;
                                    myElement.quantity = (quantity.SelectSingleNode("Value").InnerText=="")? (decimal?)(null):decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    myElement.customProcedure = element.SelectSingleNode("CustomsProcedure").InnerText;
                                    db.ReportSubstances.Add(myElement);
                                }
                                else
                                {
                                    _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                                }
                            }
                            else
                            {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                            }
                        }
                    }
                    else {
                        _errors.Add("The country " + element.SelectSingleNode("Country").InnerText + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't exist");
                    }
                }
                else
                {
                    //Usetype doesn't exists, markit as error
                    _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                }
            }
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the TotalStocks nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadTotalStocks(XmlNode pNode, long pIdODSReporting) {
            List<string> lst = pNode.SelectNodes("StockQuantity/Subject//@usetype").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();
            foreach (string value in lst)
            {
                if (pNode.SelectNodes("StockQuantity/Subject[@usetype='" + value + "']").Count != 2 && value != "other")
                {
                    throw new XMLValidationException("The usetype " + value + " appears more than one time in TotalStocks/StockQuantity.");
                }
            }

            foreach (XmlNode element in pNode.SelectNodes("StockQuantity"))
            {
                long usetype = getUseTypeId(element.SelectSingleNode("Subject").Attributes["usetype"].Value);
                if (usetype > -1)
                {
                    foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                    {
                        long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                        if (substance > -1)
                        {
                            if (isInSubstanceList(pIdODSReporting,substance)) {
                                ReportSubstances myElement = new ReportSubstances();
                                myElement.idODSReporting = pIdODSReporting;
                                myElement.idSection = getSectionId(Constants.cteScreen8);
                                myElement.useType = (int)usetype;
                                myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                myElement.idSubstance = substance;
                                //myElement.estimatedQuantity = (quantity.Attributes["stocksPrevYear"].Value == "")? (int?)(null) : int.Parse(quantity.Attributes["stocksPrevYear"].Value);
                                myElement.stocksDate= element.Attributes["date"].Value;
                                myElement.quantity = (quantity.SelectSingleNode("Value").InnerText=="")? (decimal?)(null):decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                db.ReportSubstances.Add(myElement);
                            }
                            else {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                            }
                        }
                        else
                        {
                            _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                        }
                    }
                }
                else
                {
                    //Usetype doesn't exists, markit as error
                    _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                }
            }
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the ProducerStocks nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadProducerStocks(XmlNode pNode, long pIdODSReporting) {
            List<string> lst = pNode.SelectNodes("StockQuantity/Subject//@usetype").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();
            foreach (string value in lst)
            {
                if (pNode.SelectNodes("StockQuantity/Subject[@usetype='" + value + "']").Count > 1 && value != "other")
                {
                    throw new XMLValidationException("The usetype " + value + " appears more than one time in ProducerStocks/StockQuantity.");
                }
            }

            foreach (XmlNode element in pNode.SelectNodes("StockQuantity"))
            {
                long usetype = getUseTypeId(element.SelectSingleNode("Subject").Attributes["usetype"].Value);
                if (usetype > -1)
                {
                    foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                    {
                        long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                        if (substance > -1)
                        {
                            if (isInSubstanceList(pIdODSReporting,substance)) {
                                ReportSubstances myElement = new ReportSubstances();
                                myElement.idODSReporting = pIdODSReporting;
                                myElement.idSection = getSectionId(Constants.cteScreen9);
                                myElement.useType = (int)usetype;
                                myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                myElement.idSubstance = substance;
                                //myElement.estimatedQuantity = int.Parse(quantity.Attributes["stocksPrevYear"].Value);
                                myElement.stocksDate= element.Attributes["date"].Value;
                                myElement.quantity = (quantity.SelectSingleNode("Value").InnerText=="")? (decimal?)(null):decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                db.ReportSubstances.Add(myElement);
                            }
                            else {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                            }
                        }
                        else
                        {
                            _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                        }
                    }
                }
                else
                {
                    //Usetype doesn't exists, markit as error
                    _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                }
            }
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the SalesEUMarket nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadSalesEUMarket(XmlNode pNode, long pIdODSReporting)
        {
            //All the usetypes for this section
            List<string> lstUseTypes = pNode.SelectNodes("SaleEUQuantity/Subject//@usetype").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();

            foreach (string value in lstUseTypes)
            {
                Log.info("loadSalesEUMarket lstUseTypes: " + value);
                XmlNodeList selectedSubjects = pNode.SelectNodes("SaleEUQuantity/Subject[@usetype='" + value + "']");
                if (selectedSubjects.Count > 1 && value != "other")
                {
                    Log.info("loadSalesEUMarket lstUseTypes: " + value + "has more than 1 result");
                    //Ask for the country if the subject appears more than one times
                    foreach (XmlNode subject in selectedSubjects)
                    {
                        XmlNode parent = subject.ParentNode;
                        string country = parent.SelectSingleNode("Company/Country").InnerText;
                        string company = parent.SelectSingleNode("Company/CompanyName").InnerText;
                        string address = parent.SelectSingleNode("Company/CompanyAddress").InnerText;
                        Log.info("loadSalesEUMarket Company: " + country + "/" + company + "/" + address);
                        //Should we check the subject description value when it is "other"??
                        XmlNodeList selectedCompanies = pNode.SelectNodes("SaleEUQuantity[Subject/@usetype='" + value + "' and Company/Country='" + country + "' and Company/CompanyName='" + company + "' and Company/CompanyAddress='" + address + "']");
                        Log.info("loadSalesEUMarket selectedCompanies.Count: " + selectedCompanies.Count.ToString());
                        if (selectedCompanies.Count > 1)
                        {
                            throw new XMLValidationException("The usetype " + value + " for " + company + "(" + address + ") / " + country + " appears more than one time in SalesEUMarket/SaleEUQuantity.");
                        }
                    }
                    //throw new XMLValidationException("The usetype " + value + " appears more than one time in SalesEUMarket/CompanyQuantity.");
                }
            }

            foreach (XmlNode element in pNode.SelectNodes("SaleEUQuantity"))
            {
                long usetype = getUseTypeId(element.SelectSingleNode("Subject").Attributes["usetype"].Value);
                if (usetype > -1)
                {
                    //Search if the comany exists
                    int company = -1;
                    string companyName = element.SelectSingleNode("Company/CompanyName").InnerText;
                    string companyAddress = element.SelectSingleNode("Company/CompanyAddress").InnerText;
                    int country = getCountryId(element.SelectSingleNode("Company/Country").InnerText);
                    if (country > -1)
                    {
                        company = getCompanyId(companyName, companyAddress, country);
                        if (company <0)
                        {
                            CompaniesLazy newCompany = new CompaniesLazy();
                            newCompany.name = companyName;
                            newCompany.address = companyAddress;
                            newCompany.country = country;
                            db.CompaniesLazy.Add(newCompany);
                            storeInDB();
                            company = newCompany.id;
                        }

                        foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                        {
                            long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                            if (substance > -1)
                            {
                                if (isInSubstanceList(pIdODSReporting, substance))
                                {
                                    ReportSubstances myElement = new ReportSubstances();
                                    myElement.idODSReporting = pIdODSReporting;
                                    myElement.idSection = getSectionId(Constants.cteScreen10);
                                    myElement.useType = (int)usetype;
                                    myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                    myElement.idSubstance = substance;
                                    myElement.quantity = (quantity.SelectSingleNode("Value").InnerText=="")? (decimal?)(null):decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    myElement.company = company;
                                    db.ReportSubstances.Add(myElement);
                                }
                                else
                                {
                                    _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                                }
                            }
                            else
                            {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                            }
                        }


                    }
                    else {
                        _errors.Add("The country " + element.SelectSingleNode("Company/Country").InnerText + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't exist");
                    }
                }
                else
                {
                    _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                }
            }
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the ExportFromEU nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadExportFromEU(XmlNode pNode, long pIdODSReporting) {
            //All the usetypes for this section
            List<string> lstUseTypes = pNode.SelectNodes("ExportQuantity/Subject//@usetype").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();

            foreach (string value in lstUseTypes)
            {
                Log.info("loadExportFromEU lstUseTypes: " + value);
                XmlNodeList selectedSubjects = pNode.SelectNodes("ExportQuantity/Subject[@usetype='" + value + "']");
                if (selectedSubjects.Count > 1 && value != "other")
                {
                    Log.info("loadExportFromEU lstUseTypes: " + value + "has more than 1 result");
                    //Ask for the country if the subject appears more than one times
                    foreach (XmlNode subject in selectedSubjects)
                    {
                        XmlNode parent = subject.ParentNode;
                        string country = parent.SelectSingleNode("Country").InnerText;
                        Log.info("loadExportFromEU Country: " + country);
                        //Should we check the subject description value when it is "other"??
                        XmlNodeList selectedCompanies = pNode.SelectNodes("ExportQuantity[Subject/@usetype='" + value + "' and Country='" + country + "']");
                        Log.info("loadExportFromEU selectedCompanies.Count: " + selectedCompanies.Count.ToString());
                        if (selectedCompanies.Count > 1)
                        {
                            throw new XMLValidationException("The usetype " + value + " for " + country + " appears more than one time in ExportFromEU/ExportQuantity.");
                        }
                    }
                    //throw new XMLValidationException("The usetype " + value + " appears more than one time in ExportFromEU/ExportQuantity.");
                }
            }

            foreach (XmlNode element in pNode.SelectNodes("ExportQuantity"))
            {
                long usetype = getUseTypeId(element.SelectSingleNode("Subject").Attributes["usetype"].Value);
                if (usetype > -1)
                {
                    int country = getCountryId(element.SelectSingleNode("Country").InnerText);
                    
                    if (country > -1)
                    {
                        foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                        {
                            long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                            if (substance > -1)
                            {
                                if (isInSubstanceList(pIdODSReporting, substance))
                                {
                                    ReportSubstances myElement = new ReportSubstances();
                                    myElement.idODSReporting = pIdODSReporting;
                                    myElement.idSection = getSectionId(Constants.cteScreen11);
                                    myElement.useType = (int)usetype;
                                    myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                    myElement.idSubstance = substance;
                                    myElement.country = country;
                                    myElement.customProcedure = element.SelectSingleNode("CustomsProcedure").InnerText;
                                    myElement.quantity = (quantity.SelectSingleNode("Value").InnerText=="")? (decimal?)(null):decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    db.ReportSubstances.Add(myElement);
                                }
                                else
                                {
                                    _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                                }
                            }
                            else
                            {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                            }
                        }
                    }
                    else {
                        _errors.Add("The country " + element.SelectSingleNode("Country").InnerText + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't exist");
                    }
                }
                else
                {
                    //Usetype doesn't exists, markit as error
                    _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                }
            }
        }

        /// <summary>
        /// prepares to loads quantities in the tables ProcessByQyt and ReportSubstancesProcess
        /// </summary>
        /// <param name="pNodes">List of the PauFdst nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadPauFdst(XmlNode pNode, long pIdODSReporting) {

            List<string> lst = pNode.SelectNodes("ProcessQuantity/Process//@code").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();
            foreach (string value in lst)
            {
                if (pNode.SelectNodes("ProcessQuantity/Emissions/Quantity/Subject[@usetype='" + value + "']").Count > 1 && value!= "000 FDST other")
                {
                    throw new XMLValidationException("The usetype " + value + " appears more than one time in PauFdst/ProcessQuantity.");
                }
            }
            //Store in the field the coments for this element
            db.ODSReporting.Find(pIdODSReporting).PauFdstcomments = pNode.SelectSingleNode("Comments").InnerText;
            foreach (XmlNode element in pNode.SelectNodes("ProcessQuantity"))
            {
                int process = getProccessIdByDesc(element.SelectSingleNode("Process").Attributes["code"].Value);
                if (process > -1)
                {
                    ProcessByQyt myElement = new ProcessByQyt();
                    myElement.idODSReporting = pIdODSReporting;
                    myElement.idProcessCode = process;
                    myElement.comment = element.SelectSingleNode("Process").Attributes["comment"].Value; 
                    myElement.containment = element.SelectSingleNode("Process").Attributes["containment"].Value;
                    //element.SelectSingleNode("Process").Attributes["code"].Value has the short description of the process
                    myElement.code = db.Process.Find(process).code; 
                    db.ProcessByQyt.Add(myElement);
                    storeInDB();
                    foreach (XmlNode quantity in element.SelectNodes("MakeUp/Quantity"))
                    {
                        long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                        if (substance > -1)
                        {
                            if (isInSubstanceList(pIdODSReporting, substance))
                            {
                                ReportSubstancesProcess myElementChild = new ReportSubstancesProcess();
                                myElementChild.idProcessByQty = myElement.id;
                                myElementChild.idSection = 4;
                                myElementChild.idSubstance = substance;
                                if (quantity.SelectSingleNode("Value").InnerText != "") {
                                    myElementChild.quantity = decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                }
                                if (quantity.SelectSingleNode("EstimatedValue").InnerText != "")
                                {
                                    myElementChild.estimatedQuantity =  decimal.Parse(quantity.SelectSingleNode("EstimatedValue").InnerText);
                                }
                                db.ReportSubstancesProcess.Add(myElementChild);
                            }
                            else
                            {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                            }
                        }
                        else
                        {
                            _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                        }
                    }
                    foreach (XmlNode quantity in element.SelectNodes("Emissions/Quantity"))
                    {
                        long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                        if (substance > -1)
                        {
                            if (isInSubstanceList(pIdODSReporting, substance))
                            {
                                ReportSubstancesProcess myElementChild = new ReportSubstancesProcess();
                                myElementChild.idProcessByQty = myElement.id;
                                myElementChild.idSection = 5;
                                myElementChild.idSubstance = substance;
                                if (quantity.SelectSingleNode("Value").InnerText != "")
                                {
                                    myElementChild.quantity = decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                }
                                if (quantity.SelectSingleNode("EstimatedValue").InnerText != "")
                                {
                                    myElementChild.estimatedQuantity = decimal.Parse(quantity.SelectSingleNode("EstimatedValue").InnerText);
                                }
                                db.ReportSubstancesProcess.Add(myElementChild);
                            }
                            else
                            {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                            }
                        }
                        else
                        {
                            _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                        }
                    }


                    storeInDB();
                }
                else
                {
                    //Usetype doesn't exists, mark it as error
                    _errors.Add("The process " + element.SelectSingleNode("Process").Attributes["code"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the proccess list");
                }
            }
        }

        /// <summary>
        /// prepares to load quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the Destruction nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadDestruction(XmlNode pNode, long pIdODSReporting)
        {
            List<string> lst = pNode.SelectNodes("DestructionQuantity/DestructionTechnology//@code").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();
            foreach (string value in lst)
            {
                if (pNode.SelectNodes("DestructionQuantity/DestructionTechnology[@code='" + value + "']").Count > 1 && value != "other")
                {
                    throw new XMLValidationException("The usetype " + value + " appears more than one time in Destruction/DestructionQuantity.");
                }
            }

            /*//Check if there are more than one "Other destruction" entries
            List<string> lstOtherDestruction = pNode.SelectNodes("DestructionQuantity/DestructionTechnology//@code").Cast<XmlAttribute>().Select(a => a.Value).ToList();
            foreach (string value in lst)
            {
                if (pNode.SelectNodes("DestructionQuantity/DestructionTechnology[@code='" + value + "']").Count > 1 && value == "other")
                {
                    throw new XMLValidationException("The usetype " + value + " appears more than one time in Destruction/DestructionQuantity.");
                }
            }*/

            foreach (XmlNode element in pNode.SelectNodes("DestructionQuantity"))
            {
                int destruction = getDestructionId(element.SelectSingleNode("DestructionTechnology").Attributes["code"].Value);
                if (destruction > -1)
                {
                    foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                    {
                        long substance = getSubstanceId(quantity.SelectSingleNode("SubstanceCode").InnerText, ((quantity.SelectSingleNode("SubstanceCode").Attributes["virgin"].Value == "true") ? true : false));
                        if (substance > -1)
                        {
                            if (isInSubstanceList(pIdODSReporting, substance))
                            {
                                ReportSubstances myElement = new ReportSubstances();
                                myElement.idODSReporting = pIdODSReporting;
                                myElement.idSection = getSectionId(Constants.cteScreen14);
                                myElement.useType = 3; //destruction type
                                myElement.destructionCode = destruction;
                                myElement.subject = element.SelectSingleNode("DestructionTechnology").InnerText;
                                myElement.idSubstance = substance;
                                myElement.quantity = (quantity.SelectSingleNode("Value").InnerText=="")? (decimal?)(null):decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                db.ReportSubstances.Add(myElement);
                            }
                            else
                            {
                                _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") doesn't match any substance with in the allowed substance list");
                            }
                        }
                        else
                        {
                            _errors.Add("The substance " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the substance list");
                        }
                    }
                }
                else
                {
                    //Usetype doesn't exists, markit as error
                    _errors.Add("The destruction " + element.SelectSingleNode("DestructionTechnology").Attributes["code"].Value  + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        public void ValidationCallBack(object sender, ValidationEventArgs args)
        {
            if (args.Severity == XmlSeverityType.Error || args.Severity == XmlSeverityType.Warning)
            {
                //throw new XMLValidationException(args.Message);
                _errors.Add(args.Message);
            }
        }

        /// <summary>
        /// Searchs the id of the usetype in the table based in the description
        /// </summary>
        /// <param name="pDesc">Th description of the usetype</param>
        /// <returns>The id of the usetype, and -1 if not found</returns>
        private long getUseTypeId(string pDesc ) {
            var result = db.UseTypes.Where(ci => ci.usetype == pDesc);
            if (result == null || result.ToList().Count == 0)
            {
                return -1;
            }
            else
            {
                return result.First().id;
            }
        }
        /// <summary>
        /// Searchs the id of the substance in the table based in the code and virgin attribute
        /// </summary>
        /// <param name="pCode">the code of the substance</param>
        /// <param name="pVirgin">is virgin or not</param>
        /// <returns>The id of the substance, and -1 if not found</returns>
        private long getSubstanceId(string pCode, bool pVirgin) {
            pCode = pCode.Replace("(virgin)", "").Replace("(non-virgin)", "").Trim();
            var result = db.Substances.Where(s => s.code == pCode && s.virgin == pVirgin);
            if (result == null || result.ToList().Count == 0)
            {
                return -1;
            }
            else {
                return result.First().id;
            }
        }
        /// <summary>
        /// Searchs the id of the process in the table based in the code
        /// </summary>
        /// <param name="pCode">the code of the substance</param>
        /// <returns>The id of the process, and -1 if not found</returns>
        private int getProccessId(string pCode)
        {
            var result = db.Process.Where(s => s.code == pCode);
            if (result == null || result.ToList().Count == 0)
            {
                return -1;
            }
            else
            {
                return result.First().id;
            }
        }
        /// <summary>
        /// Searchs the id of the process in the table based in the short description
        /// </summary>
        /// <param name="pDesc"></param>
        /// <returns></returns>
        private int getProccessIdByDesc(string pDesc)
        {
            var result = db.Process.Where(s => s.shortdesc == pDesc);
            if (result == null || result.ToList().Count == 0)
            {
                return -1;
            }
            else
            {
                return result.First().id;
            }
        }
        /// <summary>
        /// Searchs the id of the destruction in the table based in the description
        /// </summary>
        /// <param name="pDesc">Th description of the destruction technologie </param>
        /// <returns>The id of the destruction, and -1 if not found</returns>
        private int getDestructionId(string pCode)
        {
            var result = db.DestructionTechs.Where(ci => ci.code == pCode);
            if (result == null || result.ToList().Count == 0)
            {
                return -1;
            }
            else
            {
                return result.First().id;
            }
        }
        /// <summary>
        /// Searchs the id of the company in the table CompanyLazy
        /// </summary>
        /// <param name="pCode">the code of the substance</param>
        /// <param name="pVirgin">is virgin or not</param>
        /// <returns>The id of the substance, and -1 if not found</returns>
        private int getCompanyId(string pName, string pAddress, int pCountry)
        {
            var result = db.CompaniesLazy.Where(cl => cl.name == pName && cl.address == pAddress && cl.country == pCountry);
            if (result == null || result.ToList().Count == 0)
            {
                return -1;
            }
            else
            {
                return result.First().id;
            }
        }
        /// <summary>
        /// Searchs the id of the country in the table Countries
        /// </summary>
        /// <param name="pCode"></param>
        /// <returns></returns>
        private int getCountryId(string pCode) {

            //We replace obsolete and unused United Kingdom code 'GB' with the currently used code 'UK'
            if (pCode.Equals("GB"))
            {
                pCode = "UK";
            }

            var result = db.Countries.Where(c => c.code == pCode);
            if (result == null || result.ToList().Count == 0)
            {
                return -1;
            }
            else
            {
                return result.First().id;
            }
        }
        /// <summary>
        /// To know if the substance is one of the declared substances at the top of the report
        /// </summary>
        /// <param name="pIdReport">Id of the current report</param>
        /// <param name="pIdSubstance">Id of the substance to check</param>
        /// <returns>true if exist, false if not</returns>
        private bool isInSubstanceList(long pIdReport,long pIdSubstance) {
            return (db.SubstancesInReport.Find(pIdReport, pIdSubstance)!=null);
        }
    }

    public class XMLValidationException : Exception {

        public XMLValidationException(string message) : base(message)
        {
           
        }
    }

    public class XmlXsdResolver : XmlUrlResolver
    {
        public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
        {
            return base.GetEntity(absoluteUri, role, ofObjectToReturn);
        }
    }

}
