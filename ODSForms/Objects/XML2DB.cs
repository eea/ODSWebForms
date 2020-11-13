using ODSEntities;
using ODSForms.Controllers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Schema;

namespace ODSForms.Objects
{

    public class myParam
    {
        private String _name = "";
        private System.Data.SqlDbType _type;
        private object _value = "";

        public myParam(string name, SqlDbType type, object value)
        {
            _name = name;
            _type = type;
            _value = value;
        }

        public string Name
        {
            get { return _name; }
        }
        public SqlDbType Type
        {
            get { return _type; }
        }
        public object Value
        {
            get { return _value; }
        }
    }

    public class XML2DB
    {
        protected ODSDB db = new ODSDB();

        private List<string> _errors;

        private bool storeInDB()
        {
            try
            {
                this.db.SaveChanges();
                return true;
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {
                    Log.error(String.Format("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:", eve.Entry.Entity.GetType().Name, eve.Entry.State));
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Log.error(String.Format("- Property: \"{0}\", Error: \"{1}\"", ve.PropertyName, ve.ErrorMessage));
                    }
                }
                return false;
            }
            catch (System.Data.EntityException ex)
            {
                Log.critical(String.Format("Error in the Entity framework: \"{0}\". ", ex.Message));
                return false;
            }
            catch (Exception ex)
            {
                Log.error(String.Format("Error: \"{0}\" in \"{1}\".", ex.Message, ex.Source));
                Exception ie = ex.InnerException;
                while (ie != null)
                {
                    Log.error(String.Format("Error: \"{0}\" in \"{1}\".", ie.Message, ie.Source));
                    ie = ie.InnerException;
                }
                return false;
            }
        }

        
        private int traditionalInsert(string pTable, List<myParam> pParameters, Boolean pReturnID = false) {
            SqlConnection connection = null;
            SqlCommand command =null;
            String sqlInsert = "";
            try
            {
                connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["AUXData"].ToString());
                command = new SqlCommand();
                sqlInsert = "INSERT INTO [TABLE] ([FIELDS]) VALUES ([DATA])";
                String fields = "";
                String values = "";
                foreach (myParam param in pParameters)
                {
                    fields += ((fields != "") ? "," : "") + param.Name;
                    values += ((values != "") ? ",@" : "@") + param.Name;
                    command.Parameters.Add("@" + param.Name, param.Type).Value = ((param.Value==null)? DBNull.Value: param.Value);
                }
                sqlInsert = sqlInsert.Replace("[TABLE]", pTable).Replace("[FIELDS]", fields).Replace("[DATA]", values);
                
                connection.Open();
                command.Connection = connection;
                if (pReturnID)
                {
                    command.CommandText = sqlInsert + " SET @ID = SCOPE_IDENTITY();";
                    command.Parameters.Add("@ID", SqlDbType.Int, 4).Direction = ParameterDirection.Output;
                    command.ExecuteNonQuery();
                    return (int)command.Parameters["@ID"].Value;
                }
                else
                {
                    command.CommandText = sqlInsert + ";";
                    command.ExecuteNonQuery();
                    return -1;
                }

                
                
            }
            catch(Exception ex){
                Log.error("traditionalInsert - Error executing " + sqlInsert + " -> " + ex.Message);
                throw ex;
            }
            finally {
                if(command != null) { command = null; }
                if (connection != null && connection.State != System.Data.ConnectionState.Closed) {
                    connection.Close();
                }
                connection = null;
            }
        }


        public long loadFromXML(XmlDocument pDoc, string pCompanyCode)
        {
            XmlElement root = pDoc.DocumentElement;
            List<string> _errors = new List<string>();
            long reportId = -1;
            int nSubstances = 0;
            try
            {
                Log.info("loadFromXML Init the load on Db");
                int companyId = checkCompany(root.SelectSingleNode("GeneralReportData/Company"),pCompanyCode);
                Log.info("loadFromXML companyId: " + companyId);
                reportId = loadGralInfo(root.SelectSingleNode("GeneralReportData"), companyId);
                Log.info("loadFromXML reportId: " + reportId);
                loadContacts(root.SelectNodes("GeneralReportData/Company/ContactInfo"), companyId, reportId);
                Log.info("loadFromXML loadContacts done ");
                nSubstances = loadSubstances(root.SelectNodes("ODSSubstances/Substance"), reportId);
                Log.info("loadFromXML loadSubstances: " + nSubstances.ToString());
                loadTotalProduction(root.SelectSingleNode("ODSQuantities/TotalProduction"), reportId);
                Log.info("loadFromXML loadTotalProduction done ");
                loadIndustrialRationalisation(root.SelectSingleNode("ODSQuantities/IndustrialRationalisation"), reportId);
                Log.info("loadFromXML loadIndustrialRationalisation done ");
                loadRecycledReclaimed(root.SelectSingleNode("ODSQuantities/RecycledReclaimed"), reportId);
                Log.info("loadFromXML loadRecycledReclaimed done ");
                loadTotalRecieved(root.SelectSingleNode("ODSQuantities/TotalRecieved"), reportId);
                Log.info("loadFromXML loadTotalRecieved done ");
                loadTotalImports(root.SelectSingleNode("ODSQuantities/TotalImports"), reportId);
                Log.info("loadFromXML loadTotalImports done ");
                loadTotalStocks(root.SelectSingleNode("ODSQuantities/TotalStocks"), reportId);
                Log.info("loadFromXML loadTotalStocks done ");
                loadProducerStocks(root.SelectSingleNode("ODSQuantities/ProducerStocks"), reportId);
                Log.info("loadFromXML loadProducerStocks done ");
                loadSalesEUMarket(root.SelectSingleNode("ODSQuantities/SalesEUMarket"), reportId);
                Log.info("loadFromXML loadSalesEUMarket done ");
                loadExportFromEU(root.SelectSingleNode("ODSQuantities/ExportFromEU"), reportId);
                Log.info("loadFromXML loadExportFromEU done ");
                loadPauFdst(root.SelectSingleNode("ODSQuantities/PauFdst"), reportId);
                Log.info("loadFromXML loadPauFdst done ");
                loadDestruction(root.SelectSingleNode("ODSQuantities/Destruction"), reportId);
                Log.info("loadFromXML loadDestruction done ");

                //storeInDB();

            }
            catch (Exception ex)
            {
                Log.error("loadFromXML error on load " + ex.Message + "(" + ex.Source + ")");
                throw ex;
            }

            return reportId;

        }

        private long loadGralInfo(XmlNode pNode, int pCompanyId)
        {

            ODSEntities.ODSReporting myReport = new ODSEntities.ODSReporting();
            //1 GeneralReport Data
            string code = pNode.Attributes["status"].Value;
            var result = db.M_Status.Where(s => s.status == code);
            if (result == null || result.ToList().Count == 0)
            {
                myReport.status = 3;
                _errors.Add("The status described in the xml (" + pNode.Attributes["status"].Value + ") doesn't exists. The status in the report will be set to INCOMPLETE.");
            }
            else
            {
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
            else if (myReport.status == Constants.cteSubmitted)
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
            else
            {
                myReport.transactionYear = year;
            }
            if (pNode.Attributes["xml:lang"].Value == "")
            {
                myReport.xml_lang = "en";
                _errors.Add("Language not reported. Language will be set to english.");
            }
            else
            {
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

            //db.ODSReporting.Add(myReport);
            //storeInDB();

            List<myParam> parameters = new List<myParam>();
            parameters.Add(new myParam("status", System.Data.SqlDbType.Int, myReport.status));
            parameters.Add(new myParam("xml_lang", System.Data.SqlDbType.NVarChar, myReport.xml_lang));
            parameters.Add(new myParam("company", System.Data.SqlDbType.Int, myReport.company));
            parameters.Add(new myParam("actor_NoReporting", System.Data.SqlDbType.Bit , myReport.actor_NoReporting));
            parameters.Add(new myParam("actor_Producer", System.Data.SqlDbType.Bit, myReport.actor_Producer));
            parameters.Add(new myParam("actor_Importer", System.Data.SqlDbType.Bit, myReport.actor_Importer));
            parameters.Add(new myParam("actor_Exporter", System.Data.SqlDbType.Bit, myReport.actor_Exporter));
            parameters.Add(new myParam("actor_ProcessAgent", System.Data.SqlDbType.Bit, myReport.actor_ProcessAgent));
            parameters.Add(new myParam("actorFeedstock", System.Data.SqlDbType.Bit, myReport.actorFeedstock));
            parameters.Add(new myParam("actor_Destruction", System.Data.SqlDbType.Bit, myReport.actor_Destruction));
            parameters.Add(new myParam("submissionDate", System.Data.SqlDbType.Date, myReport.submissionDate));
            parameters.Add(new myParam("transactionYear", System.Data.SqlDbType.Int, myReport.transactionYear));
            parameters.Add(new myParam("transactionYear_valid", System.Data.SqlDbType.Bit, myReport.transactionYear_valid));
            parameters.Add(new myParam("comments", System.Data.SqlDbType.NVarChar, myReport.comments));
            parameters.Add(new myParam("useWithinReporting", System.Data.SqlDbType.NVarChar, myReport.useWithinReporting));
            parameters.Add(new myParam("PauFdstcomments", System.Data.SqlDbType.NVarChar, myReport.PauFdstcomments));
            parameters.Add(new myParam("creationDate", System.Data.SqlDbType.Date, myReport.creationDate));

            myReport.idODSReporting = traditionalInsert("ODSReporting",parameters,true);

            return myReport.idODSReporting;

        }


        /// <summary>
        /// Checks if the company exists
        /// </summary>
        /// <param name="pNode">The GeneralReportData/Company node in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private int checkCompany(XmlNode pNode, string pCompanyCode)
        {
            string companyId = pNode.SelectSingleNode("CompanyId").InnerText;
            if (companyId != pCompanyCode)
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
        private void loadContacts(XmlNodeList pNodes, int pCompanyId, long pIdODSReporting)
        {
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

                    List<myParam> parameters = new List<myParam>();
                    parameters.Add(new myParam("idCompany", System.Data.SqlDbType.Int, myContact.idCompany));
                    parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myContact.idODSReporting));
                    parameters.Add(new myParam("ContactPerson", System.Data.SqlDbType.NVarChar, myContact.ContactPerson));
                    parameters.Add(new myParam("Email", System.Data.SqlDbType.NVarChar, myContact.Email));
                    parameters.Add(new myParam("FaxNumber", System.Data.SqlDbType.NVarChar, myContact.FaxNumber));
                    parameters.Add(new myParam("Telephone", System.Data.SqlDbType.NVarChar, myContact.Telephone));

                    traditionalInsert("ContactInfo", parameters);


                }
                else
                {
                    //If the name exists do nothing
                }

            }
        }

        /// <summary>
        /// Prepares and loads the list of the substances in the table SubstancesInReport
        /// </summary>
        /// <param name="pNodes">List of the ODSSubstances/Substance nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private int loadSubstances(XmlNodeList pNodes, long pIdODSReporting)
        {
            foreach (XmlNode substance in pNodes)
            {
                long code = getSubstanceId(substance.SelectSingleNode("Code").InnerText, ((substance.Attributes["virgin"].Value == "true") ? true : false));
                if (code > -1)
                {
                    SubstancesInReport mySubstance = new SubstancesInReport();
                    mySubstance.substanceId = code;
                    mySubstance.reportId = pIdODSReporting;
                    db.SubstancesInReport.Add(mySubstance);
                    List<myParam> parameters = new List<myParam>();
                    parameters.Add(new myParam("substanceId", System.Data.SqlDbType.BigInt, mySubstance.substanceId));
                    parameters.Add(new myParam("reportId", System.Data.SqlDbType.BigInt, mySubstance.reportId));

                    traditionalInsert("SubstancesInReport", parameters);


                }
                else
                {
                    _errors.Add("The substance " + substance.SelectSingleNode("code").InnerText + " (" + ((substance.Attributes["virgin"].Value == "true") ? "virgin" : "no virgin") + ") in the substances list in the XML doesn't exist in the database");
                    throw new Exception("Error loading the substance list");
                }
                //storeInDB(); //We must store the list of the substances, because we will use to compare then following substances.
            }
            return pNodes.Count;
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the ProductionQuantity nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadTotalProduction(XmlNode pNode, long pIdODSReporting)
        {
            if (pNode.HasChildNodes == true)
            { 
                //Check if there are repeted usetypes.
                List<string> lst = pNode.SelectNodes("ProductionQuantity/Subject//@usetype").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();
                foreach (string value in lst)
                {
                    if (pNode.SelectNodes("ProductionQuantity/Subject[@usetype='" + value + "']").Count > 1 && value != "other")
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
                                if (isInSubstanceList(pIdODSReporting, substance))
                                {
                                    ReportSubstances myElement = new ReportSubstances();
                                    myElement.idODSReporting = pIdODSReporting;
                                    myElement.idSection = getSectionId(Constants.cteScreen3);
                                    myElement.useType = (int)usetype;
                                    myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                    myElement.idSubstance = substance;
                                    //myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(null) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(-1) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    db.ReportSubstances.Add(myElement);


                                    List<myParam> parameters = new List<myParam>();
                                    parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myElement.idODSReporting));
                                    parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElement.idSection));
                                    parameters.Add(new myParam("useType", System.Data.SqlDbType.Int, myElement.useType));
                                    parameters.Add(new myParam("subject", System.Data.SqlDbType.NVarChar, myElement.subject));
                                    parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElement.idSubstance));
                                    parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElement.quantity));
                                    
                                    traditionalInsert("ReportSubstances", parameters);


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
                        _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                    }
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
            if (pNode.HasChildNodes == true)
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
                        foreach (XmlNode subject in selectedSubects) {
                            XmlNode parent = subject.ParentNode;
                            string country = parent.SelectSingleNode("Company/Country").InnerText;
                            string company = parent.SelectSingleNode("Company/CompanyName").InnerText;
                            string address = parent.SelectSingleNode("Company/CompanyAddress").InnerText;
                            Log.info("loadIndustrialRationalisation Company: " + country + "/" + company + "/" + address);
                            //Should we check the subject description value when it is "other"??
                            XmlNodeList selectedCompanies = pNode.SelectNodes("CompanyQuantity[Subject/@usetype='" + value + "' and Company/Country='" + country + "' and Company/CompanyName='" + company + "' and Company/CompanyAddress='" + address + "']");
                            Log.info("loadIndustrialRationalisation selectedCompanies.Count: " + selectedCompanies.Count.ToString());
                            if (selectedCompanies.Count > 1) {
                                throw new XMLValidationException("The usetype " + value + " for " + company + "(" + address +") / " + country + " appears more than one time in IndustrialRationalisation/CompanyQuantity.");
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

                                List<myParam> parameters = new List<myParam>();
                                parameters.Add(new myParam("name", System.Data.SqlDbType.NVarChar, newCompany.name));
                                parameters.Add(new myParam("address", System.Data.SqlDbType.NVarChar, newCompany.address));
                                parameters.Add(new myParam("country", System.Data.SqlDbType.Int, newCompany.country));
                                company = traditionalInsert("CompaniesLazy", parameters, true);

                                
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
                                        myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(-1) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                        myElement.company = company;
                                        db.ReportSubstances.Add(myElement);

                                        List<myParam> parameters = new List<myParam>();
                                        parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myElement.idODSReporting));
                                        parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElement.idSection));
                                        parameters.Add(new myParam("useType", System.Data.SqlDbType.Int, myElement.useType));
                                        parameters.Add(new myParam("subject", System.Data.SqlDbType.NVarChar, myElement.subject));
                                        parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElement.idSubstance));
                                        parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElement.quantity));
                                        parameters.Add(new myParam("company", System.Data.SqlDbType.Int, myElement.company));

                                        traditionalInsert("ReportSubstances", parameters);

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
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the RecycledReclaimed nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadRecycledReclaimed(XmlNode pNode, long pIdODSReporting)
        {
            if (pNode.HasChildNodes == true)
            {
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
                                if (isInSubstanceList(pIdODSReporting, substance))
                                {
                                    ReportSubstances myElement = new ReportSubstances();
                                    myElement.idODSReporting = pIdODSReporting;
                                    myElement.idSection = getSectionId(Constants.cteScreen5);
                                    myElement.useType = (int)usetype;
                                    myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                    myElement.idSubstance = substance;
                                    myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(-1) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    db.ReportSubstances.Add(myElement);

                                    List<myParam> parameters = new List<myParam>();
                                    parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myElement.idODSReporting));
                                    parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElement.idSection));
                                    parameters.Add(new myParam("useType", System.Data.SqlDbType.Int, myElement.useType));
                                    parameters.Add(new myParam("subject", System.Data.SqlDbType.NVarChar, myElement.subject));
                                    parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElement.idSubstance));
                                    parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElement.quantity));
                                    
                                    traditionalInsert("ReportSubstances", parameters);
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
                        _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                    }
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
            if (pNode.HasChildNodes == true)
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
                            if (company < 0)
                            {
                                CompaniesLazy newCompany = new CompaniesLazy();
                                newCompany.name = companyName;
                                newCompany.address = companyAddress;
                                newCompany.country = country;
                                db.CompaniesLazy.Add(newCompany);
                                //storeInDB();
                                //company = newCompany.id;
                                List<myParam> parameters = new List<myParam>();
                                parameters.Add(new myParam("name", System.Data.SqlDbType.NVarChar, newCompany.name));
                                parameters.Add(new myParam("address", System.Data.SqlDbType.NVarChar, newCompany.address));
                                parameters.Add(new myParam("country", System.Data.SqlDbType.Int, newCompany.country));
                                company = traditionalInsert("CompaniesLazy", parameters, true);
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
                                        myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(-1) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                        myElement.company = company;
                                        db.ReportSubstances.Add(myElement);

                                        List<myParam> parameters = new List<myParam>();
                                        parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myElement.idODSReporting));
                                        parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElement.idSection));
                                        parameters.Add(new myParam("useType", System.Data.SqlDbType.Int, myElement.useType));
                                        parameters.Add(new myParam("subject", System.Data.SqlDbType.NVarChar, myElement.subject));
                                        parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElement.idSubstance));
                                        parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElement.quantity));
                                        parameters.Add(new myParam("company", System.Data.SqlDbType.Int, myElement.company));

                                        traditionalInsert("ReportSubstances", parameters);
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
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the TotalImports nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadTotalImports(XmlNode pNode, long pIdODSReporting)
        {
            if (pNode.HasChildNodes == true)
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
                                        myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(-1) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                        myElement.customProcedure = element.SelectSingleNode("CustomsProcedure").InnerText;
                                        db.ReportSubstances.Add(myElement);

                                        List<myParam> parameters = new List<myParam>();
                                        parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myElement.idODSReporting));
                                        parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElement.idSection));
                                        parameters.Add(new myParam("useType", System.Data.SqlDbType.Int, myElement.useType));
                                        parameters.Add(new myParam("subject", System.Data.SqlDbType.NVarChar, myElement.subject));
                                        parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElement.idSubstance));
                                        parameters.Add(new myParam("country", System.Data.SqlDbType.Int, myElement.country));
                                        parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElement.quantity));
                                        parameters.Add(new myParam("customProcedure", System.Data.SqlDbType.NVarChar, myElement.customProcedure));

                                        traditionalInsert("ReportSubstances", parameters);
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
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the TotalStocks nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadTotalStocks(XmlNode pNode, long pIdODSReporting)
        {
            if (pNode.HasChildNodes == true)
            {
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
                                if (isInSubstanceList(pIdODSReporting, substance))
                                {
                                    ReportSubstances myElement = new ReportSubstances();
                                    myElement.idODSReporting = pIdODSReporting;
                                    myElement.idSection = getSectionId(Constants.cteScreen8);
                                    myElement.useType = (int)usetype;
                                    myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                    myElement.idSubstance = substance;
                                    //myElement.estimatedQuantity = (quantity.Attributes["stocksPrevYear"].Value == "")? (int?)(null) : int.Parse(quantity.Attributes["stocksPrevYear"].Value);
                                    myElement.stocksDate = element.Attributes["date"].Value;
                                    myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(-1) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    if (quantity.ChildNodes.Count == 3) {
                                        myElement.comment = (quantity.SelectSingleNode("Description").InnerText != null) ? quantity.SelectSingleNode("Description").InnerText : "";
                                    }
                                    db.ReportSubstances.Add(myElement);

                                    List<myParam> parameters = new List<myParam>();
                                    parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myElement.idODSReporting));
                                    parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElement.idSection));
                                    parameters.Add(new myParam("useType", System.Data.SqlDbType.Int, myElement.useType));
                                    parameters.Add(new myParam("subject", System.Data.SqlDbType.NVarChar, myElement.subject));
                                    parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElement.idSubstance));
                                    parameters.Add(new myParam("stocksDate", System.Data.SqlDbType.NVarChar, myElement.stocksDate));
                                    parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElement.quantity));

                                    traditionalInsert("ReportSubstances", parameters);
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
                        _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                    }
                }
            }
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the ProducerStocks nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadProducerStocks(XmlNode pNode, long pIdODSReporting)
        {
            if (pNode.HasChildNodes == true)
            {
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
                                if (isInSubstanceList(pIdODSReporting, substance))
                                {
                                    ReportSubstances myElement = new ReportSubstances();
                                    myElement.idODSReporting = pIdODSReporting;
                                    myElement.idSection = getSectionId(Constants.cteScreen9);
                                    myElement.useType = (int)usetype;
                                    myElement.subject = element.SelectSingleNode("Subject").InnerText;
                                    myElement.idSubstance = substance;
                                    //myElement.estimatedQuantity = int.Parse(quantity.Attributes["stocksPrevYear"].Value);
                                    myElement.stocksDate = element.Attributes["date"].Value;
                                    myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(-1) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    db.ReportSubstances.Add(myElement);

                                    List<myParam> parameters = new List<myParam>();
                                    parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myElement.idODSReporting));
                                    parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElement.idSection));
                                    parameters.Add(new myParam("useType", System.Data.SqlDbType.Int, myElement.useType));
                                    parameters.Add(new myParam("subject", System.Data.SqlDbType.NVarChar, myElement.subject));
                                    parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElement.idSubstance));
                                    parameters.Add(new myParam("stocksDate", System.Data.SqlDbType.NVarChar, myElement.stocksDate));
                                    parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElement.quantity));

                                    traditionalInsert("ReportSubstances", parameters);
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
                        _errors.Add("The usetype " + element.SelectSingleNode("Subject").Attributes["usetype"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                    }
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
            if (pNode.HasChildNodes == true)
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
                            if (company < 0)
                            {
                                CompaniesLazy newCompany = new CompaniesLazy();
                                newCompany.name = companyName;
                                newCompany.address = companyAddress;
                                newCompany.country = country;
                                db.CompaniesLazy.Add(newCompany);
                                //storeInDB();
                                //company = newCompany.id;
                                List<myParam> parameters = new List<myParam>();
                                parameters.Add(new myParam("name", System.Data.SqlDbType.NVarChar, newCompany.name));
                                parameters.Add(new myParam("address", System.Data.SqlDbType.NVarChar, newCompany.address));
                                parameters.Add(new myParam("country", System.Data.SqlDbType.Int, newCompany.country));
                                company = traditionalInsert("CompaniesLazy", parameters,true);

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
                                        myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(-1) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                        myElement.company = company;
                                        db.ReportSubstances.Add(myElement);

                                        List<myParam> parameters = new List<myParam>();
                                        parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myElement.idODSReporting));
                                        parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElement.idSection));
                                        parameters.Add(new myParam("useType", System.Data.SqlDbType.Int, myElement.useType));
                                        parameters.Add(new myParam("subject", System.Data.SqlDbType.NVarChar, myElement.subject));
                                        parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElement.idSubstance));
                                        parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElement.quantity));
                                        parameters.Add(new myParam("company", System.Data.SqlDbType.Int, myElement.company));

                                        traditionalInsert("ReportSubstances", parameters);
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
        }

        /// <summary>
        /// prepares to loads quantities in the table ReportSubstances
        /// </summary>
        /// <param name="pNodes">List of the ExportFromEU nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadExportFromEU(XmlNode pNode, long pIdODSReporting)
        {
            if (pNode.HasChildNodes == true)
            {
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
                                        myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(-1) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                        db.ReportSubstances.Add(myElement);

                                        List<myParam> parameters = new List<myParam>();
                                        parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myElement.idODSReporting));
                                        parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElement.idSection));
                                        parameters.Add(new myParam("useType", System.Data.SqlDbType.Int, myElement.useType));
                                        parameters.Add(new myParam("subject", System.Data.SqlDbType.NVarChar, myElement.subject));
                                        parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElement.idSubstance));
                                        parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElement.quantity));

                                        traditionalInsert("ReportSubstances", parameters);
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
        }

        /// <summary>
        /// prepares to loads quantities in the tables ProcessByQyt and ReportSubstancesProcess
        /// </summary>
        /// <param name="pNodes">List of the PauFdst nodes in the XML</param>
        /// <param name="pIdODSReporting">Id of the new report</param>
        private void loadPauFdst(XmlNode pNode, long pIdODSReporting)
        {
            if (pNode.HasChildNodes == true)
            { 
                List<string> lst = pNode.SelectNodes("ProcessQuantity/Process//@code").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();
                foreach (string value in lst)
                {
                    if (pNode.SelectNodes("ProcessQuantity/Emissions/Quantity/Subject[@usetype='" + value + "']").Count > 1 && value != "000 FDST other")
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

                        List<myParam> parameters = new List<myParam>();
                        parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myElement.idODSReporting));
                        parameters.Add(new myParam("idProcessCode", System.Data.SqlDbType.Int, myElement.idProcessCode));
                        parameters.Add(new myParam("comment", System.Data.SqlDbType.NVarChar, myElement.comment));
                        parameters.Add(new myParam("containment", System.Data.SqlDbType.NVarChar, myElement.containment));
                        parameters.Add(new myParam("code", System.Data.SqlDbType.NVarChar, myElement.code));

                        myElement.id = traditionalInsert("ProcessByQyt", parameters, true);

                        //storeInDB();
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
                                    if (quantity.SelectSingleNode("Value").InnerText != "")
                                    {
                                        myElementChild.quantity = decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    }
                                    else {
                                        myElementChild.quantity = -1;
                                    }
                                    if (quantity.SelectSingleNode("EstimatedValue").InnerText != "")
                                    {
                                        myElementChild.estimatedQuantity = decimal.Parse(quantity.SelectSingleNode("EstimatedValue").InnerText);
                                    }
                                    else
                                    {
                                        myElementChild.estimatedQuantity = -1;
                                    }
                                    db.ReportSubstancesProcess.Add(myElementChild);

                                    parameters = new List<myParam>();
                                    parameters.Add(new myParam("idProcessByQty", System.Data.SqlDbType.Int, myElementChild.idProcessByQty));
                                    parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElementChild.idSection));
                                    parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElementChild.idSubstance));
                                    parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElementChild.quantity));
                                    parameters.Add(new myParam("estimatedQuantity", System.Data.SqlDbType.Decimal, myElementChild.estimatedQuantity));
 
                                    traditionalInsert("ReportSubstancesProcess", parameters);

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
                                    else
                                    {
                                        myElementChild.quantity = -1;
                                    }
                                    if (quantity.SelectSingleNode("EstimatedValue").InnerText != "")
                                    {
                                        myElementChild.estimatedQuantity = decimal.Parse(quantity.SelectSingleNode("EstimatedValue").InnerText);
                                    }
                                    else
                                    {
                                        myElementChild.estimatedQuantity = -1;
                                    }
                                    db.ReportSubstancesProcess.Add(myElementChild);

                                    parameters = new List<myParam>();
                                    parameters.Add(new myParam("idProcessByQty", System.Data.SqlDbType.Int, myElementChild.idProcessByQty));
                                    parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElementChild.idSection));
                                    parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElementChild.idSubstance));
                                    parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElementChild.quantity));
                                    parameters.Add(new myParam("estimatedQuantity", System.Data.SqlDbType.Decimal, myElementChild.estimatedQuantity));

                                    traditionalInsert("ReportSubstancesProcess", parameters);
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


                        //storeInDB();
                    }

                    else
                    {
                        //Usetype doesn't exists, mark it as error
                        _errors.Add("The process " + element.SelectSingleNode("Process").Attributes["code"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the proccess list");
                    }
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
            if (pNode.HasChildNodes == true)
            {
                List<string> lst = pNode.SelectNodes("DestructionQuantity/DestructionTechnology//@code").Cast<XmlAttribute>().Select(a => a.Value).Distinct().ToList();
                foreach (string value in lst)
                {
                    if (pNode.SelectNodes("DestructionQuantity/DestructionTechnology[@code='" + value + "']").Count > 1 && value != "other")
                    {
                        throw new XMLValidationException("The usetype " + value + " appears more than one time in Destruction/DestructionQuantity.");
                    }
                }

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
                                    //myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(null) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    //In order to store a logical "no value" in the database
                                    myElement.quantity = (quantity.SelectSingleNode("Value").InnerText == "") ? (decimal?)(-1) : decimal.Parse(quantity.SelectSingleNode("Value").InnerText);
                                    db.ReportSubstances.Add(myElement);

                                    List<myParam> parameters = new List<myParam>();
                                    parameters.Add(new myParam("idODSReporting", System.Data.SqlDbType.BigInt, myElement.idODSReporting));
                                    parameters.Add(new myParam("idSection", System.Data.SqlDbType.Int, myElement.idSection));
                                    parameters.Add(new myParam("useType", System.Data.SqlDbType.Int, myElement.useType));
                                    parameters.Add(new myParam("destructionCode", System.Data.SqlDbType.Int, myElement.destructionCode));
                                    parameters.Add(new myParam("subject", System.Data.SqlDbType.NVarChar, myElement.subject));
                                    parameters.Add(new myParam("idSubstance", System.Data.SqlDbType.BigInt, myElement.idSubstance));
                                    parameters.Add(new myParam("quantity", System.Data.SqlDbType.Decimal, myElement.quantity));

                                    traditionalInsert("ReportSubstances", parameters);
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
                        _errors.Add("The destruction " + element.SelectSingleNode("DestructionTechnology").Attributes["code"].Value + " in the " + element.ParentNode.Name + " (" + element.ParentNode.ParentNode.Name + ") is not present in the usetype list");
                    }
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
        private long getUseTypeId(string pDesc)
        {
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
        private long getSubstanceId(string pCode, bool pVirgin)
        {
            pCode = pCode.Replace("(virgin)", "").Replace("(non-virgin)", "").Trim();
            var result = db.Substances.Where(s => s.code == pCode && s.virgin == pVirgin);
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
        private int getCountryId(string pCode)
        {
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
        private bool isInSubstanceList(long pIdReport, long pIdSubstance)
        {
            return (db.SubstancesInReport.Find(pIdReport, pIdSubstance) != null);
        }

        private int getSectionId(int pNum)
        {
            return db.ReportSections.Where(rs => rs.num == pNum).First().id;
        }
    }

    public class XMLValidationException : Exception
    {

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