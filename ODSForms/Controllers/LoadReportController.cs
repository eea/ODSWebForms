using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Xml;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Controllers
{
    public class LoadReportController : ControllerBase
    {

        // GET: LoadReport
        public ActionResult Index()
        {
            if (Session["TRAVELER"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            PageId = Objects.Constants.cteReportList;
            Models.LoadReportModel myModel = new Models.LoadReportModel();
            return View(myModel);
        }


        public JsonResult Upload()
        {
            JsonResult response = new JsonResult();
            if (Request.Files.Count < 1)
            {
                //Error Json("Uploaded " + Request.Files.Count + " files");
                response = Json("No files found in the request");

            }
            else {
                HttpPostedFileBase file = Request.Files[0]; //Uploaded file
                                            
                int fileSize = file.ContentLength;
                string fileName = file.FileName;
                string mimeType = file.ContentType;
                Stream fileContent = file.InputStream;
                //To save file, use SaveAs method
                //file.SaveAs(Server.MapPath("~/") + fileName); //File will be saved in application root
                StreamReader reader = new StreamReader(fileContent);
                string text = reader.ReadToEnd();
                XmlDocument doc = new XmlDocument();
                //doc.
                try
                {
                    doc.LoadXml(text);

                    response = Json("File uploaded");


                }
                catch (System.Xml.XmlException ex)
                {
                    response = Json("Wrong xml format error: " + ex.Message);
                }
                catch (Exception ex) {

                    response = Json("Fatal error: " + ex.Message);
                }
            }

            return response;
        }

        private void loadFromXML(XmlDocument pDoc) {
  /*          XMLReport doc = new XMLReport();
            XmlElement root = pDoc.DocumentElement;
            XmlNode gralNode = root.SelectSingleNode("ODSReporting/GeneralReportData");


            //1 GeneralReport Data
            doc.General.Status = gralNode.Attributes["status"].Value;
            doc.General.SubmissionDate = gralNode.SelectSingleNode("SubmissionDate").InnerText;
            doc.General.TransactionYear = gralNode.SelectSingleNode("TransactionYear").InnerText;
            doc.General.ValidYear = ((gralNode.SelectSingleNode("TransactionYear").Attributes["valid"].Value=="true")?true:false);
            XmlNode node = gralNode.SelectSingleNode("Company");
            //1.1 Company data
            doc.General.Company.ID = node.SelectSingleNode("CompanyId").InnerText;
            doc.General.Company.Name = node.SelectSingleNode("CompanyId").InnerText;
            doc.General.Company.EoriCode = node.SelectSingleNode("EoriCode").InnerText;
            doc.General.Company.VatCode = node.SelectSingleNode("EoriCode").InnerText;
            doc.General.Company.Country.Desc = node.SelectSingleNode("Country").Attributes["desc"].Value;
            doc.General.Company.Country.Code = node.SelectSingleNode("Country").InnerText;
            //1.1.1 Company postal data
            doc.General.Company.PostalAddres.StreetAddress = node.SelectSingleNode("PostalAddress/StreetAddress").InnerText;
            doc.General.Company.PostalAddres.City = node.SelectSingleNode("PostalAddress/City").InnerText;
            doc.General.Company.PostalAddres.Region = node.SelectSingleNode("PostalAddress/Region").InnerText;
            doc.General.Company.PostalAddres.PostalCode = node.SelectSingleNode("PostalAddress/PostalCode").InnerText;
            //1.1.2 Company contact info data
            XmlNodeList nodes = node.SelectNodes("ContactInfo");
            foreach (XmlNode contact in nodes) {
                XMLContactInfo myContact = new XMLContactInfo();
                myContact.Contactperson = contact.SelectSingleNode("ContactPerson").InnerText;
                myContact.Email = contact.SelectSingleNode("Email").InnerText;
                myContact.FaxNumber = contact.SelectSingleNode("FaxNumber").InnerText;
                myContact.Telephone = contact.SelectSingleNode("Telephone").InnerText;
                doc.General.Company.Contacts.Add(myContact);
            }
            //1.1.3 Company actor data
            nodes = node.SelectSingleNode("Actor").ChildNodes;
            foreach (XmlNode actor in nodes)
            {
                doc.General.Company.setActor(actor.Name, ((actor.InnerText == "true") ? true : false));
            }
            //2 Substances data
            nodes = root.SelectNodes("ODSSubstances/Substance");
            foreach (XmlNode substance in nodes)
            {
                XMLSubstance mySubstance = new XMLSubstance();
                mySubstance.Code = substance.SelectSingleNode("code").InnerText;
                mySubstance.Virgin = ((substance.Attributes["virgin"].Value == "true") ? true : false);
                doc.Substances.Add(mySubstance);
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
                    XMLQuantity mySubstance = new XMLQuantity();
                    mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                    mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                    mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                    myQuantity.Quantities.Add(mySubstance);
                }
                totalProduction.addElement(myQuantity);
            }
            doc.Nodes.Add(totalProduction);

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
                    XMLQuantity mySubstance = new XMLQuantity();
                    mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                    mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                    mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                    myQuantity.Quantities.Add(mySubstance);
                }
                industrialRationalisation.addElement(myQuantity);
            }
            doc.Nodes.Add(industrialRationalisation);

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
                    XMLQuantity mySubstance = new XMLQuantity();
                    mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                    mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                    mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                    myQuantity.Quantities.Add(mySubstance);
                }
                recycledReclaimed.addElement(myQuantity);
            }
            doc.Nodes.Add(recycledReclaimed);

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
                    XMLQuantity mySubstance = new XMLQuantity();
                    mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                    mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                    mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                    myQuantity.Quantities.Add(mySubstance);
                }
                totalRecieved.addElement(myQuantity);
            }
            doc.Nodes.Add(totalRecieved);

            //3.5 TotalImports data
            nodes = root.SelectNodes("ODSQuantities/TotalRecieved/CompanyQuantity");
            XMLTotalImports totalImports = new XMLTotalImports();
            foreach (XmlNode element in nodes)
            {
                XMLImportQuantity myQuantity = new XMLImportQuantity();
                myQuantity.Country.Code = element.SelectSingleNode("Country").InnerText;
                myQuantity.Country.Desc = element.SelectSingleNode("Country").Attributes["desc"].Value;
                myQuantity.Code = element.SelectSingleNode("Subject").Attributes["usetype"].Value;
                myQuantity.OtherDesc = element.SelectSingleNode("Subject").InnerText;
                foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                {
                    XMLQuantity mySubstance = new XMLQuantity();
                    mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                    mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                    mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                    myQuantity.Quantities.Add(mySubstance);
                }
                totalImports.addElement(myQuantity);
            }
            doc.Nodes.Add(totalImports);
            //3.6 TotalStocks data
            nodes = root.SelectNodes("ODSQuantities/TotalRecieved/CompanyQuantity");
            XMLTotalStocks totalStocks = new XMLTotalStocks();
            foreach (XmlNode element in nodes)
            {
                XMLStockQuantityExtended myQuantity = new XMLStockQuantityExtended();
                myQuantity.Code = element.SelectSingleNode("Subject").Attributes["usetype"].Value;
                myQuantity.OtherDesc = element.SelectSingleNode("Subject").InnerText;
                foreach (XmlNode quantity in element.SelectNodes("Quantity"))
                {
                    XMLStockQuantityExtended mySubstance = new XMLStockQuantityExtended();
                    mySubstance.Susbtance = quantity.SelectSingleNode("SubstanceCode").InnerText;
                    mySubstance.Virgin = ((quantity.Attributes["virgin"].Value == "true") ? true : false);
                    mySubstance.Value = quantity.SelectSingleNode("Value").InnerText;
                    myQuantity.Quantities.Add(mySubstance);
                }
                totalStocks.addElement(myQuantity);
            }
            doc.Nodes.Add(totalStocks);
            //ProducerStocks data
            //SalesEUMarket data
            //ExportFromEU data
            //PauFdst data
            //UseWithinReporting data
            //Destruction data
            //Comments data

    */

        }




    }
}
