using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{

    //GeneralReport Data
    //---Company data
    //------CompanyId
    //------CompanyName
    //------PostalAddress
    //  Report data
    //Substances data
    //ODSQuantities
    //TotalProduction data
    //IndustrialRationalisation data
    //RecycledReclaimed data
    //TotalRecieved data
    //TotalImports data
    //TotalStocks data
    //ProducerStocks data
    //SalesEUMarket data
    //ExportFromEU data
    //PauFdst data
    //UseWithinReporting data
    //Destruction data
    //Comments data

    public class XMLReport
    {
        private XMLGeneralData _general = null;
        private List<XMLSubstance> _substances = null;
        private List<XMLTotalProduction> _totalnodes = null;
        private List<XMLODSQuantities> _nodes = null;
        private string _comment = "";

        public XMLReport() {
            _general = new XMLGeneralData();
            _substances = new List<XMLSubstance>();
            _totalnodes = new List<XMLTotalProduction>();
            _nodes = new List<XMLODSQuantities>();
        }

        public void CheckCommon()
        {
            List<string> _errors = new List<string>();

            if (_general.Company.ID.Length < 2) _errors.Add("Company id is a wrong id");
            if (_general.Company.Name.Length < 2) _errors.Add("Company name is a wrong name");
            if ( _general.Company.Country.Code.Length > 2) _errors.Add("Company country code is a wrong code");
            if ( _general.Company.Country.Desc =="") _errors.Add("Company country description is empty");
            if (_general.Company.Contacts.Count > 3) _errors.Add("Company has too many contacts");
            if (_general.Company.Contacts.Count == 0) _errors.Add("Company must have a least one contact");
            if (_general.Company.ID.Length < 2) _errors.Add("Company id is a wrong id");
            if (_general.Company.ID.Length < 2) _errors.Add("Company id is a wrong id");



        }

        public XMLGeneralData General { get { return _general;} set { _general = value; } }
        public List<XMLSubstance> Substances { get { return _substances;} set { _substances = value; } }
        public List<XMLTotalProduction> TotalNodes { get { return _totalnodes;} set { _totalnodes = value; } }
        public List<XMLODSQuantities> Nodes { get { return _nodes;} set { _nodes = value; } }
        public string Comments { get { return _comment; } set { _comment = value; } }
    }
    public class XMLGeneralData {
        private string _status = "";
        private XMLCompany _company = null;
        private string _submissiondate = "";
        private string _transactionyear = "";
        private bool _validyear = false;
        

        public XMLGeneralData() {
            _company = new XMLCompany();
        }

        public string Status { get { return _status;} set { _status = value; } }
        public XMLCompany Company { get { return _company;} set { _company = value; } }
        public string SubmissionDate { get { return _submissiondate;} set { _submissiondate = value; } }
        public string TransactionYear { get { return _transactionyear;} set { _transactionyear = value; } }
        public bool ValidYear { get { return _validyear;} set { _validyear = value; } }
    }
    public class XMLCompany {
        private string _status = "";
        private string _companyid = "";
        private string _companyname = "";
        private string _eoricode = "";
        private string _vatcode = "";
        private XMLPostalAddress _postaladdress = null;
        private XMLCountry _country = null;
        private List<XMLContactInfo> _contacts = null;
        private Dictionary<string,bool> _actor = new Dictionary<string, bool>() { { "NoReporting", false }, { "Producer", false }, { "Importer", false }, { "Exporter", false }, { "ProcessAgent", false }, { "Feedstock", false }, { "Destruction", false } };

        public XMLCompany() {
            _postaladdress = new XMLPostalAddress();
            _country = new XMLCountry();
        }

        public string Status { get { return _status;} set { _status = value; } }
        public string ID { get { return _companyid;} set { _companyid = value; } }
        public string Name { get { return _companyname;} set { _companyname = value; } }
        public string EoriCode { get { return _eoricode;} set { _eoricode = value; } }
        public string VatCode { get { return _vatcode;} set { _vatcode = value; } }
        public XMLPostalAddress PostalAddres{ get { return _postaladdress;} set { _postaladdress = value; } }
        public XMLCountry Country { get { return _country;} set { _country = value; } }
        public List<XMLContactInfo> Contacts { get { return _contacts;} set { _contacts = value; } }
        public void setActor(string pKey, bool pValue) {
            _actor[pKey] = pValue;
        }
    }
    public class XMLPostalAddress
    {
        private string _streetaddress = "";
        private string _city = "";
        private string _region = "";
        private string _postalcode = "";

        public string StreetAddress { get { return _streetaddress;} set { _streetaddress = value; } }
        public string City { get { return _city;} set { _city = value; } }
        public string Region { get { return _region;} set { _region = value; } }
        public string PostalCode { get { return _postalcode;} set { _postalcode = value; } }
    }
    public class XMLCountry
    {
        private string _code = "";
        private string _desc = "";

        public string Code { get { return _code;} set { _code = value; } }
        public string Desc { get { return _desc;} set { _desc = value; } }
    }
    public class XMLContactInfo
    {
        private string _contactperson = "";
        private string _email = "";
        private string _faxnumber = "";
        private string _telephone = "";
        public string Contactperson { get { return _contactperson;} set { _contactperson = value; } }
        public string Email { get { return _email;} set { _email = value; } }
        public string FaxNumber { get { return _faxnumber;} set { _faxnumber = value; } }
        public string Telephone { get { return _telephone;} set { _telephone = value; } }
    }
    public class XMLSubstance
    {
        private bool _virgin = false;
        private string _code = "";

        public bool Virgin { get { return _virgin;} set { _virgin = value; } }
        public string Code { get { return _code;} set { _code = value; } }
    }
    public class XMLODSQuantities {
        protected Type type = null;
    }
    public class XMLTotalProduction : XMLODSQuantities {
        private List<XMLProductionQuantity> _elements = null;

        public XMLTotalProduction() {
            _elements = new List<XMLProductionQuantity>();
            type = this.GetType();
        }

        public List<XMLProductionQuantity> Elements { get { return _elements;} set { _elements = value; } }
        public void addElement(XMLProductionQuantity pQuantity) {
            _elements.Add(pQuantity);
        }
    }
    public class XMLIndustrialRationalisation : XMLODSQuantities
    {
        private List<XMLCompanyQuantity> _elements = null;

        public XMLIndustrialRationalisation()
        {
            _elements = new List<XMLCompanyQuantity>();
            type = this.GetType();
        }

        public List<XMLCompanyQuantity> Elements { get { return _elements;} set { _elements = value; } }
        public void addElement(XMLCompanyQuantity pQuantity)
        {
            _elements.Add(pQuantity);
        }
    }
    public class XMLRecycledReclaimed : XMLODSQuantities
    {
        private List<XMLRecycledReclaimedQuantity> _elements = null;

        public XMLRecycledReclaimed()
        {
            _elements = new List<XMLRecycledReclaimedQuantity>();
            type = this.GetType();
        }

        public List<XMLRecycledReclaimedQuantity> Elements { get { return _elements;} set { _elements = value; } }
        public void addElement(XMLRecycledReclaimedQuantity pQuantity)
        {
            _elements.Add(pQuantity);
        }
    }
    public class XMLTotalRecieved : XMLODSQuantities
    {
        private List<XMLCompanyQuantity> _elements = null;

        public XMLTotalRecieved()
        {
            _elements = new List<XMLCompanyQuantity>();
            type = this.GetType();
        }

        public List<XMLCompanyQuantity> Elements { get { return _elements;} set { _elements = value; } }
        public void addElement(XMLCompanyQuantity pQuantity)
        {
            _elements.Add(pQuantity);
        }
    }
    public class XMLTotalImports : XMLODSQuantities
    {
        private List<XMLImportQuantity> _elements = null;

        public XMLTotalImports()
        {
            _elements = new List<XMLImportQuantity>();
            type = this.GetType();
        }

        public List<XMLImportQuantity> Elements { get { return _elements;} set { _elements = value; } }
        public void addElement(XMLImportQuantity pQuantity)
        {
            _elements.Add(pQuantity);
        }
    }
    public class XMLTotalStocks : XMLODSQuantities
    {
        private List<XMLStockQuantityExtended> _elements = null;

        public XMLTotalStocks()
        {
            _elements = new List<XMLStockQuantityExtended>();
            type = this.GetType();
        }

        public List<XMLStockQuantityExtended> Elements { get { return _elements;} set { _elements = value; } }
        public void addElement(XMLStockQuantityExtended pQuantity)
        {
            _elements.Add(pQuantity);
        }
    }
    public class XMLProducerStocks : XMLODSQuantities
    {
        private List<XMLStockQuantity> _elements = null;

        public XMLProducerStocks()
        {
            _elements = new List<XMLStockQuantity>();
            type = this.GetType();
        }

        public List<XMLStockQuantity> Elements { get { return _elements;} set { _elements = value; } }
        public void addElement(XMLStockQuantity pQuantity)
        {
            _elements.Add(pQuantity);
        }
    }
    public class XMLSalesEUMarket : XMLODSQuantities
    {
        private List<XMLSaleEUQuantity> _elements = null;

        public XMLSalesEUMarket()
        {
            _elements = new List<XMLSaleEUQuantity>();
            type = this.GetType();
        }

        public List<XMLSaleEUQuantity> Elements { get { return _elements;} set { _elements = value; } }
        public void addElement(XMLSaleEUQuantity pQuantity)
        {
            _elements.Add(pQuantity);
        }
    }
    public class XMLExportFromEU : XMLODSQuantities
    {
        private List<XMLExportQuantity> _elements = null;

        public XMLExportFromEU()
        {
            _elements = new List<XMLExportQuantity>();
            type = this.GetType();
        }

        public List<XMLExportQuantity> Elements { get { return _elements;} set { _elements = value; } }
        public void addElement(XMLExportQuantity pQuantity)
        {
            _elements.Add(pQuantity);
        }
    }
    public class XMLPauFdst : XMLODSQuantities
    {
        private List<XMLProcessQuantity> _elements = null;

        public XMLPauFdst()
        {
            _elements = new List<XMLProcessQuantity>();
            type = this.GetType();
        }

        public List<XMLProcessQuantity> Elements { get { return _elements;} set { _elements = value; } }
        public void addElement(XMLProcessQuantity pQuantity)
        {
            _elements.Add(pQuantity);
        }
    }
    public class XMLUseWithinReporting : XMLODSQuantities
    {
        public XMLUseWithinReporting()
        {
            type = this.GetType();
        }

    }
    public class XMLDestruction : XMLODSQuantities
    {
        private List<XMLDestructionQuantity> _elements = null;

        public XMLDestruction()
        {
            _elements = new List<XMLDestructionQuantity>();
            type = this.GetType();
        }

        public List<XMLDestructionQuantity> Elements { get { return _elements;} set { _elements = value; } }
        public void addElement(XMLDestructionQuantity pQuantity)
        {
            _elements.Add(pQuantity);
        }
    }
    public class BasicNode
    {
        private string _code = "";
        private string _other = "";
        private List<XMLQuantity> _quantities = null;

        public BasicNode(){
            _quantities = new List<XMLQuantity>();
        }

        public string Code { get { return _code;} set { _code = value; } }
        public string OtherDesc { get { return _other;} set { _other = value; } }
        public List<XMLQuantity> Quantities { get { return _quantities;} set { _quantities = value; } }
    }
    public class XMLProductionQuantity:BasicNode
    { //TotalProduction

    }
    public class XMLQuantity
    { //SubstanceValue
        private string _susbtance = "";
        private bool _virgin = false;
        private string _value ="";

        public string Susbtance { get { return _susbtance;} set { _susbtance = value; } }
        public bool Virgin { get { return _virgin;} set { _virgin = value; } }
        public string Value { get { return _value;} set { _value = value; } }
    }
    public class XMLQuantityExtended: XMLQuantity
    { //SubstanceValue
        private string _aditionalValue = "";
        public string AditionalValue { get { return _aditionalValue;} set { _aditionalValue = value; } }
    }
    public class XMLQuantityStockQuantity : XMLQuantity
    { //SubstanceValue
        private int _stocksprevyear = 0;

        public int Stocksprevyear { get { return _stocksprevyear;} set { _stocksprevyear = value; } }
    }
    public class XMLQuantityPauFdst : XMLQuantity
    { //SubstanceValue
        private int _estimatedValue = 0;

        public int EstimatedValue { get { return _estimatedValue; } set { _estimatedValue = value; } }
    }
    public class XMLCompanyLazy
    {
        private string _name = "";
        private string _address = "";
        private XMLCountry _country = null;
        public XMLCompanyLazy() {
             _country = new XMLCountry();
        }

        public string Name { get { return _name;} set { _name = value; } }
        public string Address { get { return _address;} set { _address = value; } }
        public XMLCountry Country { get { return _country;} set { _country = value; } }
    }
    public class XMLCompanyQuantity : BasicNode //IndustrialRationalisation
    {
        private XMLCompanyLazy _company = null;

        public XMLCompanyQuantity()
        {
            _company = new XMLCompanyLazy();
        }

        public XMLCompanyLazy Company { get { return _company;} set { _company = value; } }
    }
    public class XMLCompanyQuantity_IR : BasicNode //IndustrialRationalisation
    {
        private XMLCompanyLazy _company = null;

        public XMLCompanyQuantity_IR() {
             _company = new XMLCompanyLazy();
        }

        public XMLCompanyLazy Company { get { return _company;} set { _company = value; } }
    }
    public class XMLRecycledReclaimedQuantity : BasicNode
    {

    }
    public class XMLCompanyQuantity_TR : BasicNode //TotalRecieved
    {

    }
    public class XMLImportQuantity : BasicNode //TotalImports
    {
        private XMLCountry _country = null;
        private string _customsprocedure = "";

        public XMLImportQuantity() {
            _country = new XMLCountry(); 
        }

        public XMLCountry Country { get { return _country;} set { _country = value; } }
        public string Customsprocedure { get { return _customsprocedure;} set { _customsprocedure = value; } }
    }
    public class XMLStockQuantityExtended : BasicNode  //TotalStocks
    {
        private string _date = "";
        private List<XMLQuantityExtended> _quantities = null;

        public XMLStockQuantityExtended() {
            _quantities = new List<XMLQuantityExtended>();
        }
        public string Date { get { return _date;} set { _date = value; } }
        public new List<XMLQuantityExtended> Quantities { get { return _quantities;} set { _quantities = value; } }
    }
    public class XMLStockQuantity : BasicNode //ProducerStocks
    {
        private string _date = "";

        public string Date { get { return _date;} set { _date = value; } }
    }
    public class XMLSaleEUQuantity : BasicNode //SalesEUMarket
    {
        private XMLCompanyLazy _company = null;

        public XMLSaleEUQuantity() {
            _company = new XMLCompanyLazy();
        }

        public XMLCompanyLazy Company { get { return _company;} set { _company = value; } }
    }
    public class XMLExportQuantity : BasicNode //ExportFromEU
    {
        private XMLCountry _country = null;

        public XMLExportQuantity() {
            _country = new XMLCountry();
        }

        public XMLCountry Country { get { return _country;} set { _country = value; } }
    }
    public class XMLProcessQuantity : XMLODSQuantities //PauFdst
    {
        private string _code = "";
        private string _comment = "";
        private string _containment = "";
        private string _substance = "";
        private string _comments = "";
        private List<XMLQuantityPauFdst> _emissions = null;
        private List<XMLQuantityPauFdst> _makeup = null;

        public XMLProcessQuantity() {
            _emissions = new List<XMLQuantityPauFdst>();
            _makeup = new List<XMLQuantityPauFdst>();
        }

        public string Code { get { return _code;} set { _code = value; } }
        public string Comment { get { return _comment;} set { _comment = value; } }
        public string Containment { get { return _containment;} set { _containment = value; } }
        public string Substance { get { return _substance;} set { _substance = value; } }
        public string Comments { get { return _comments;} set { _comments = value; } }
        public List<XMLQuantityPauFdst> Emissions { get { return _emissions;} set { _emissions = value; } }
        public List<XMLQuantityPauFdst> Makeup { get { return _makeup;} set { _makeup = value; } }
    }
    public class UseWithinReporting 
    {

    }
    public class XMLDestructionQuantity : BasicNode //Destruction
    {
      
    }

}