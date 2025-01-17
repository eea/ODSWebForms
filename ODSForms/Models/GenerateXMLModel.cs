using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace ODSForms.Models
{
    // NOTA: El código generado puede requerir, como mínimo, .NET Framework 4.5 o .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class ODSReporting
    {
        private string noNamespaceSchemaLocationField = string.Empty;

        private ODSReportingGeneralReportData generalReportDataField;

        private List<ODSReportingSubstance> oDSSubstancesField = new List<ODSReportingSubstance>();

        private ODSReportingODSQuantities oDSQuantitiesField;

        private string commentsField;


        [System.Xml.Serialization.XmlAttribute(AttributeName = "noNamespaceSchemaLocation", Namespace = "http://www.w3.org/2001/XMLSchema-instance")]
        public string NoNamespaceSchemaLocation
        {
            get
            {
                return this.noNamespaceSchemaLocationField;
            }
            set
            {
                this.noNamespaceSchemaLocationField = value;
            }
        }

        /// <remarks/>
        public ODSReportingGeneralReportData GeneralReportData
        {
            get
            {
                return this.generalReportDataField;
            }
            set
            {
                this.generalReportDataField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Substance", IsNullable = false)]
        public List<ODSReportingSubstance> ODSSubstances
        {
            get
            {
                return this.oDSSubstancesField;
            }
            set
            {
                this.oDSSubstancesField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantities ODSQuantities
        {
            get
            {
                return this.oDSQuantitiesField;
            }
            set
            {
                this.oDSQuantitiesField = value;
            }
        }

        /// <remarks/>
        
        public string Comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingGeneralReportData
    {

        private ODSReportingGeneralReportDataCompany companyField;

        private string submissionDateField;

        private ODSReportingGeneralReportDataTransactionYear transactionYearField;

        private string statusField;

        private string langField;

        /// <remarks/>
        public ODSReportingGeneralReportDataCompany Company
        {
            get
            {
                return this.companyField;
            }
            set
            {
                this.companyField = value;
            }
        }

        /// <remarks/>
        
        public string SubmissionDate
        {
            get
            {
                return this.submissionDateField;
            }
            set
            {
                this.submissionDateField = value;
            }
        }

        /// <remarks/>
        public ODSReportingGeneralReportDataTransactionYear TransactionYear
        {
            get
            {
                return this.transactionYearField;
            }
            set
            {
                this.transactionYearField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string status
        {
            get
            {
                return this.statusField;
            }
            set
            {
                this.statusField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(Form = System.Xml.Schema.XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
        public string lang
        {
            get
            {
                return this.langField;
            }
            set
            {
                this.langField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingGeneralReportDataCompany
    {

        private string companyIdField;

        private string companyNameField;

        private ODSReportingGeneralReportDataCompanyPostalAddress postalAddressField;

        private ODSReportingGeneralReportDataCompanyCountry countryField;

        private List<ODSReportingGeneralReportDataCompanyContactInfo> contactInfoField = new List<ODSReportingGeneralReportDataCompanyContactInfo>();

        private string eoriCodeField;

        private string vatCodeField;

        private ODSReportingGeneralReportDataCompanyActor actorField;

        private string statusField;

        /// <remarks/>
        public string CompanyId
        {
            get
            {
                return this.companyIdField;
            }
            set
            {
                this.companyIdField = value;
            }
        }

        /// <remarks/>
        public string CompanyName
        {
            get
            {
                return this.companyNameField;
            }
            set
            {
                this.companyNameField = value;
            }
        }

        /// <remarks/>
        public ODSReportingGeneralReportDataCompanyPostalAddress PostalAddress
        {
            get
            {
                return this.postalAddressField;
            }
            set
            {
                this.postalAddressField = value;
            }
        }

        /// <remarks/>
        public ODSReportingGeneralReportDataCompanyCountry Country
        {
            get
            {
                return this.countryField;
            }
            set
            {
                this.countryField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("ContactInfo")]
        public List<ODSReportingGeneralReportDataCompanyContactInfo> ContactInfo
        {
            get
            {
                return this.contactInfoField;
            }
            set
            {
                this.contactInfoField = value;
            }
        }

        /// <remarks/>
        public string EoriCode
        {
            get
            {
                return this.eoriCodeField;
            }
            set
            {
                this.eoriCodeField = value;
            }
        }

        /// <remarks/>

        public string VatCode
        {
            get
            {
                return this.vatCodeField;
            }
            set
            {
                this.vatCodeField = value;
            }
        }

        /// <remarks/>
        public ODSReportingGeneralReportDataCompanyActor Actor
        {
            get
            {
                return this.actorField;
            }
            set
            {
                this.actorField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string status
        {
            get
            {
                return this.statusField;
            }
            set
            {
                this.statusField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingGeneralReportDataCompanyPostalAddress
    {

        private string streetAddressField;

        private string cityField;

        private string regionField;

        private string postalCodeField;

        /// <remarks/>
        public string StreetAddress
        {
            get
            {
                return this.streetAddressField;
            }
            set
            {
                this.streetAddressField = value;
            }
        }

        /// <remarks/>
        public string City
        {
            get
            {
                return this.cityField;
            }
            set
            {
                this.cityField = value;
            }
        }

        /// <remarks/>
        
        public string Region
        {
            get
            {
                return this.regionField;
            }
            set
            {
                this.regionField = value;
            }
        }

        /// <remarks/>
        public string PostalCode
        {
            get
            {
                return this.postalCodeField;
            }
            set
            {
                this.postalCodeField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingGeneralReportDataCompanyCountry
    {

        private string descField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string desc
        {
            get
            {
                return this.descField;
            }
            set
            {
                this.descField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingGeneralReportDataCompanyContactInfo
    {

        private string telephoneField;

        private string faxNumberField;

        private string emailField;

        private string contactPersonField;

        /// <remarks/>
        public string Telephone
        {
            get
            {
                return this.telephoneField;
            }
            set
            {
                this.telephoneField = value;
            }
        }

        /// <remarks/>
        
        public string FaxNumber
        {
            get
            {
                return this.faxNumberField;
            }
            set
            {
                this.faxNumberField = value;
            }
        }

        /// <remarks/>
        public string Email
        {
            get
            {
                return this.emailField;
            }
            set
            {
                this.emailField = value;
            }
        }

        /// <remarks/>
        public string ContactPerson
        {
            get
            {
                return this.contactPersonField;
            }
            set
            {
                this.contactPersonField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingGeneralReportDataCompanyActor
    {

        private bool noReportingField;

        private bool producerField;

        private bool importerField;

        private bool exporterField;

        private bool processAgentField;

        private bool feedstockField;

        private bool destructionField;

        /// <remarks/>
        public bool NoReporting
        {
            get
            {
                return this.noReportingField;
            }
            set
            {
                this.noReportingField = value;
            }
        }

        /// <remarks/>
        public bool Producer
        {
            get
            {
                return this.producerField;
            }
            set
            {
                this.producerField = value;
            }
        }

        /// <remarks/>
        public bool Importer
        {
            get
            {
                return this.importerField;
            }
            set
            {
                this.importerField = value;
            }
        }

        /// <remarks/>
        public bool Exporter
        {
            get
            {
                return this.exporterField;
            }
            set
            {
                this.exporterField = value;
            }
        }

        /// <remarks/>
        public bool ProcessAgent
        {
            get
            {
                return this.processAgentField;
            }
            set
            {
                this.processAgentField = value;
            }
        }

        /// <remarks/>
        public bool Feedstock
        {
            get
            {
                return this.feedstockField;
            }
            set
            {
                this.feedstockField = value;
            }
        }

        /// <remarks/>
        public bool Destruction
        {
            get
            {
                return this.destructionField;
            }
            set
            {
                this.destructionField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingGeneralReportDataTransactionYear
    {

        private bool validField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool valid
        {
            get
            {
                return this.validField;
            }
            set
            {
                this.validField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingSubstance
    {

        private string codeField;

        private bool virginField;

        /// <remarks/>
        public string Code
        {
            get
            {
                return this.codeField;
            }
            set
            {
                this.codeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantities
    {

        private ODSReportingODSQuantitiesTotalProduction totalProductionField = new ODSReportingODSQuantitiesTotalProduction();

        private ODSReportingODSQuantitiesIndustrialRationalisation industrialRationalisationField = new ODSReportingODSQuantitiesIndustrialRationalisation();

        private List<ODSReportingODSQuantitiesRecycledReclaimedQuantity> recycledReclaimedField = new List<ODSReportingODSQuantitiesRecycledReclaimedQuantity>();

        private ODSReportingODSQuantitiesTotalRecieved totalRecievedField = new ODSReportingODSQuantitiesTotalRecieved();

        private ODSReportingODSQuantitiesTotalImports totalImportsField = new ODSReportingODSQuantitiesTotalImports();

        private ODSReportingODSQuantitiesTotalStocks totalStocksField = new ODSReportingODSQuantitiesTotalStocks();

        private ODSReportingODSQuantitiesProducerStocks producerStocksField = new ODSReportingODSQuantitiesProducerStocks();

        private ODSReportingODSQuantitiesSalesEUMarket salesEUMarketField = new ODSReportingODSQuantitiesSalesEUMarket();

        private ODSReportingODSQuantitiesExportFromEU exportFromEUField = new ODSReportingODSQuantitiesExportFromEU();

        private ODSReportingODSQuantitiesPauFdst pauFdstField = new ODSReportingODSQuantitiesPauFdst();

        private string useWithinReportingField;

        private ODSReportingODSQuantitiesDestruction destructionField = new ODSReportingODSQuantitiesDestruction();

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("TotalProduction")]
        public ODSReportingODSQuantitiesTotalProduction TotalProduction
        {
            get
            {
                return this.totalProductionField;
            }
            set
            {
                this.totalProductionField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesIndustrialRationalisation IndustrialRationalisation
        {
            get
            {
                return this.industrialRationalisationField;
            }
            set
            {
                this.industrialRationalisationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("RecycledReclaimedQuantity", IsNullable = false)]
        public List<ODSReportingODSQuantitiesRecycledReclaimedQuantity> RecycledReclaimed
        {
            get
            {
                return this.recycledReclaimedField;
            }
            set
            {
                this.recycledReclaimedField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalRecieved TotalRecieved
        {
            get
            {
                return this.totalRecievedField;
            }
            set
            {
                this.totalRecievedField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalImports TotalImports
        {
            get
            {
                return this.totalImportsField;
            }
            set
            {
                this.totalImportsField = value;
            }
        }

        /// <remarks/>
        
        public ODSReportingODSQuantitiesTotalStocks TotalStocks
        {
            get
            {
                return this.totalStocksField;
            }
            set
            {
                this.totalStocksField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesProducerStocks ProducerStocks
        {
            get
            {
                return this.producerStocksField;
            }
            set
            {
                this.producerStocksField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesSalesEUMarket SalesEUMarket
        {
            get
            {
                return this.salesEUMarketField;
            }
            set
            {
                this.salesEUMarketField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesExportFromEU ExportFromEU
        {
            get
            {
                return this.exportFromEUField;
            }
            set
            {
                this.exportFromEUField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesPauFdst PauFdst
        {
            get
            {
                return this.pauFdstField;
            }
            set
            {
                this.pauFdstField = value;
            }
        }

        /// <remarks/>
        public string UseWithinReporting
        {
            get
            {
                return this.useWithinReportingField;
            }
            set
            {
                this.useWithinReportingField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesDestruction Destruction
        {
            get
            {
                return this.destructionField;
            }
            set
            {
                this.destructionField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalProduction
    {
        private string commentsField; //t3update?
        private List<ODSReportingODSQuantitiesTotalProductionProductionQuantity> productionQuantityField = new List<ODSReportingODSQuantitiesTotalProductionProductionQuantity>();

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("ProductionQuantity")]
        public List<ODSReportingODSQuantitiesTotalProductionProductionQuantity> ProductionQuantity
        {
            get
            {
                return this.productionQuantityField;
            }
            set
            {
                this.productionQuantityField = value;
            }
        }

        public string Comments //t3update?
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalProductionProductionQuantity
    {

        private ODSReportingODSQuantitiesTotalProductionProductionQuantitySubject subjectField;

        private List<ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity> quantityField = new List<ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity>();

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalProductionProductionQuantitySubject Subject
        {
            get
            {
                return this.subjectField;
            }
            set
            {
                this.subjectField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Quantity")]
        public List<ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity> Quantity
        {
            get
            {
                return this.quantityField;
            }
            set
            {
                this.quantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalProductionProductionQuantitySubject
    {

        private string usetypeField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string usetype
        {
            get
            {
                return this.usetypeField;
            }
            set
            {
                this.usetypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantity
    {

        private ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantitySubstanceCode substanceCodeField;

        private string valueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantitySubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalProductionProductionQuantityQuantitySubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesIndustrialRationalisation
    {

        private List<ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity> companyQuantityField = new List<ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity>();

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("CompanyQuantity")]
        public List<ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity> CompanyQuantity
        {
            get
            {
                return this.companyQuantityField;
            }
            set
            {
                this.companyQuantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity
    {

        private ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompany companyField;

        private ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantitySubject subjectField;

        private List<ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity> quantityField = new List<ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity>();

        /// <remarks/>
        public ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompany Company
        {
            get
            {
                return this.companyField;
            }
            set
            {
                this.companyField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantitySubject Subject
        {
            get
            {
                return this.subjectField;
            }
            set
            {
                this.subjectField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Quantity")]
        public List<ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity> Quantity
        {
            get
            {
                return this.quantityField;
            }
            set
            {
                this.quantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompany
    {

        private string companyNameField;

        private string companyAddressField;

        private ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompanyCountry countryField;

        /// <remarks/>

        public string CompanyName
        {
            get
            {
                return this.companyNameField;
            }
            set
            {
                this.companyNameField = value;
            }
        }

        /// <remarks/>
 
        public string CompanyAddress
        {
            get
            {
                return this.companyAddressField;
            }
            set
            {
                this.companyAddressField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompanyCountry Country
        {
            get
            {
                return this.countryField;
            }
            set
            {
                this.countryField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompanyCountry
    {

        private string descField;

        private string valuefield;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string desc
        {
            get
            {
                return this.descField;
            }
            set
            {
                this.descField = value;
            }
        }


        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valuefield;
            }
            set
            {
                this.valuefield = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantitySubject
    {

        private string usetypeField;
        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string usetype
        {
            get
            {
                return this.usetypeField;
            }
            set
            {
                this.usetypeField = value;
            }
        }
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity
    {

        private ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantitySubstanceCode substanceCodeField = new ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantitySubstanceCode();

        private string valueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantitySubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantitySubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        
        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesRecycledReclaimedQuantity
    {

        private ODSReportingODSQuantitiesRecycledReclaimedQuantitySubject subjectField;

        private List<ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity> quantityField = new List<ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity>();

        /// <remarks/>
        public ODSReportingODSQuantitiesRecycledReclaimedQuantitySubject Subject
        {
            get
            {
                return this.subjectField;
            }
            set
            {
                this.subjectField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Quantity")]
        public List<ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity> Quantity
        {
            get
            {
                return this.quantityField;
            }
            set
            {
                this.quantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesRecycledReclaimedQuantitySubject
    {

        private string usetypeField;
        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string usetype
        {
            get
            {
                return this.usetypeField;
            }
            set
            {
                this.usetypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity
    {

        private ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantitySubstanceCode substanceCodeField;

        private string valueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantitySubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantitySubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        
        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalRecieved
    {

        private List<ODSReportingODSQuantitiesTotalRecievedCompanyQuantity> companyQuantityField = new List<ODSReportingODSQuantitiesTotalRecievedCompanyQuantity>();

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("CompanyQuantity")]
        public List<ODSReportingODSQuantitiesTotalRecievedCompanyQuantity> CompanyQuantity
        {
            get
            {
                return this.companyQuantityField;
            }
            set
            {
                this.companyQuantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalRecievedCompanyQuantity
    {

        private ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompany companyField;

        private ODSReportingODSQuantitiesTotalRecievedCompanyQuantitySubject subjectField;

        private List<ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity> quantityField = new List<ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity>();

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompany Company
        {
            get
            {
                return this.companyField;
            }
            set
            {
                this.companyField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalRecievedCompanyQuantitySubject Subject
        {
            get
            {
                return this.subjectField;
            }
            set
            {
                this.subjectField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Quantity")]
        public List<ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity> Quantity
        {
            get
            {
                return this.quantityField;
            }
            set
            {
                this.quantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompany
    {

        private string companyNameField;

        private string companyAddressField;

        private ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompanyCountry countryField;

        /// <remarks/>
        public string CompanyName
        {
            get
            {
                return this.companyNameField;
            }
            set
            {
                this.companyNameField = value;
            }
        }

        /// <remarks/>
        public string CompanyAddress
        {
            get
            {
                return this.companyAddressField;
            }
            set
            {
                this.companyAddressField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompanyCountry Country
        {
            get
            {
                return this.countryField;
            }
            set
            {
                this.countryField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalRecievedCompanyQuantityCompanyCountry
    {

        private string descField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string desc
        {
            get
            {
                return this.descField;
            }
            set
            {
                this.descField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalRecievedCompanyQuantitySubject
    {

        private string usetypeField;
        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string usetype
        {
            get
            {
                return this.usetypeField;
            }
            set
            {
                this.usetypeField = value;
            }
        }
        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity
    {

        private ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantitySubstanceCode substanceCodeField;

        private string valueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantitySubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantitySubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalImports
    {

        private List<ODSReportingODSQuantitiesTotalImportsImportQuantity> importQuantityField = new List<ODSReportingODSQuantitiesTotalImportsImportQuantity>();
        private string commentsField;
        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("ImportQuantity")]
        public List<ODSReportingODSQuantitiesTotalImportsImportQuantity> ImportQuantity
        {
            get
            {
                return this.importQuantityField;
            }
            set
            {
                this.importQuantityField = value;
            }
        }
        public string Comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalImportsImportQuantity
    {

        private ODSReportingODSQuantitiesTotalImportsImportQuantityCountry countryField;

        private string customsProcedureField;

        private ODSReportingODSQuantitiesTotalImportsImportQuantitySubject subjectField;

        private List<ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity> quantityField = new List<ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity>();

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalImportsImportQuantityCountry Country
        {
            get
            {
                return this.countryField;
            }
            set
            {
                this.countryField = value;
            }
        }

        /// <remarks/>
        public string CustomsProcedure
        {
            get
            {
                return this.customsProcedureField;
            }
            set
            {
                this.customsProcedureField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalImportsImportQuantitySubject Subject
        {
            get
            {
                return this.subjectField;
            }
            set
            {
                this.subjectField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Quantity")]
        public List<ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity> Quantity
        {
            get
            {
                return this.quantityField;
            }
            set
            {
                this.quantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalImportsImportQuantityCountry
    {

        private string descField;
        private string valueField;
       
        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string desc
        {
            get
            {
                return this.descField;
            }
            set
            {
                this.descField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalImportsImportQuantitySubject
    {

        private string usetypeField;
        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string usetype
        {
            get
            {
                return this.usetypeField;
            }
            set
            {
                this.usetypeField = value;
            }
        }
        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity
    {

        private ODSReportingODSQuantitiesTotalImportsImportQuantityQuantitySubstanceCode substanceCodeField;

        private string valueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalImportsImportQuantityQuantitySubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalImportsImportQuantityQuantitySubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalStocks
    {
        private List<ODSReportingODSQuantitiesTotalStocksStockQuantity> stocksQuantityField = new List<ODSReportingODSQuantitiesTotalStocksStockQuantity>();
        private List<ODSReportingODSQuantitiesTotalStocksStockQuantity> emissionsField = new List<ODSReportingODSQuantitiesTotalStocksStockQuantity>();

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("StockQuantity")]
        public List<ODSReportingODSQuantitiesTotalStocksStockQuantity> StocksQuantity
        {
            get
            {
                return this.stocksQuantityField;
            }
            set
            {
                this.stocksQuantityField = value;
                // If stockquantity, emissions must be null
                if (value != null) this.emissionsField = null;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Emissions")]
        public List<ODSReportingODSQuantitiesTotalStocksStockQuantity> Emissions
        {
            get
            {
                return this.emissionsField;
            }
            set
            {
                this.emissionsField = value;
                // If emissions, stockquantity node must be null
                if (value != null) this.stocksQuantityField = null;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalStocksStockQuantity
    {

        private ODSReportingODSQuantitiesTotalStocksStockQuantitySubject subjectField;

        private List<ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity> quantityField;

        private string dateField;

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalStocksStockQuantitySubject Subject
        {
            get
            {
                return this.subjectField;
            }
            set
            {
                this.subjectField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Quantity")]
        public List<ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity> Quantity
        {
            get
            {
                return this.quantityField;
            }
            set
            {
                this.quantityField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string date
        {
            get
            {
                return this.dateField;
            }
            set
            {
                this.dateField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalStocksStockQuantitySubject
    {

        private string usetypeField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string usetype
        {
            get
            {
                return this.usetypeField;
            }
            set
            {
                this.usetypeField = value;
            }
        }

    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalStocksStockQuantityQuantity
    {

        private ODSReportingODSQuantitiesTotalStocksStockQuantityQuantitySubstanceCode substanceCodeField;

        private string valueField;

        private string descriptionField;

        private string stocksPrevYearField;

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalStocksStockQuantityQuantitySubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }

        /// <remarks/>
        public string Description
        {
            get
            {
                return this.descriptionField;
            }
            set
            {
                this.descriptionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string stocksPrevYear
        {
            get
            {
                return this.stocksPrevYearField;
            }
            set
            {
                this.stocksPrevYearField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalStocksStockQuantityQuantitySubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesProducerStocks
    {

        private List<ODSReportingODSQuantitiesProducerStocksStockQuantity> stocksQuantityField = new List<ODSReportingODSQuantitiesProducerStocksStockQuantity>();

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("StockQuantity")]
        public List<ODSReportingODSQuantitiesProducerStocksStockQuantity> StocksQuantity
        {
            get
            {
                return this.stocksQuantityField;
            }
            set
            {
                this.stocksQuantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesProducerStocksStockQuantity
    {

        private ODSReportingODSQuantitiesProducerStocksStockQuantitySubject subjectField;

        private List<ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity> quantityField;

        private string dateField;

        /// <remarks/>
        public ODSReportingODSQuantitiesProducerStocksStockQuantitySubject Subject
        {
            get
            {
                return this.subjectField;
            }
            set
            {
                this.subjectField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Quantity")]
        public List<ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity> Quantity
        {
            get
            {
                return this.quantityField;
            }
            set
            {
                this.quantityField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string date
        {
            get
            {
                return this.dateField;
            }
            set
            {
                this.dateField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesProducerStocksStockQuantitySubject
    {

        private string usetypeField;
        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string usetype
        {
            get
            {
                return this.usetypeField;
            }
            set
            {
                this.usetypeField = value;
            }
        }
        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesProducerStocksStockQuantityQuantity
    {

        private ODSReportingODSQuantitiesProducerStocksStockQuantityQuantitySubstanceCode substanceCodeField;

        private string valueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesProducerStocksStockQuantityQuantitySubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesProducerStocksStockQuantityQuantitySubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesSalesEUMarket
    {

        private List<ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity> saleEUQuantityField = new List<ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity>();

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("SaleEUQuantity")]
        public List<ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity> SaleEUQuantity
        {
            get
            {
                return this.saleEUQuantityField;
            }
            set
            {
                this.saleEUQuantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity
    {

        private ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompany companyField;

        private ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantitySubject subjectField;

        private List<ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity> quantityField;

        /// <remarks/>
        public ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompany Company
        {
            get
            {
                return this.companyField;
            }
            set
            {
                this.companyField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantitySubject Subject
        {
            get
            {
                return this.subjectField;
            }
            set
            {
                this.subjectField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Quantity")]
        public List<ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity> Quantity
        {
            get
            {
                return this.quantityField;
            }
            set
            {
                this.quantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompany
    {

        private string companyNameField;

        private string companyAddressField;

        private ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompanyCountry countryField;

        /// <remarks/>
        public string CompanyName
        {
            get
            {
                return this.companyNameField;
            }
            set
            {
                this.companyNameField = value;
            }
        }

        /// <remarks/>
        
        public string CompanyAddress
        {
            get
            {
                return this.companyAddressField;
            }
            set
            {
                this.companyAddressField = value;
            }
        }

        /// <remarks/>
        public ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompanyCountry Country
        {
            get
            {
                return this.countryField;
            }
            set
            {
                this.countryField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompanyCountry
    {

        private string descField;
        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string desc
        {
            get
            {
                return this.descField;
            }
            set
            {
                this.descField = value;
            }
        }
        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantitySubject
    {

        private string usetypeField;
        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string usetype
        {
            get
            {
                return this.usetypeField;
            }
            set
            {
                this.usetypeField = value;
            }
        }
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity
    {

        private ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantitySubstanceCode substanceCodeField;

        private string valueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantitySubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantitySubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesExportFromEU
    {

        private List<ODSReportingODSQuantitiesExportFromEUExportQuantity> exportQuantityField = new List<ODSReportingODSQuantitiesExportFromEUExportQuantity>();
        private string commentsField;
        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("ExportQuantity")]
        public List<ODSReportingODSQuantitiesExportFromEUExportQuantity> ExportQuantity
        {
            get
            {
                return this.exportQuantityField;
            }
            set
            {
                this.exportQuantityField = value;
            }
        }
        public string Comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesExportFromEUExportQuantity
    {

        private ODSReportingODSQuantitiesExportFromEUExportQuantityCountry countryField;

        private string customsProcedureField;

        private ODSReportingODSQuantitiesExportFromEUExportQuantitySubject subjectField;

        private List<ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity> quantityField = new List<ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity>();

        /// <remarks/>
        public ODSReportingODSQuantitiesExportFromEUExportQuantityCountry Country
        {
            get
            {
                return this.countryField;
            }
            set
            {
                this.countryField = value;
            }
        }
        public string CustomsProcedure
        {
            get
            {
                return this.customsProcedureField;
            }
            set
            {
                this.customsProcedureField = value;
            }
        }
        /// <remarks/>
        public ODSReportingODSQuantitiesExportFromEUExportQuantitySubject Subject
        {
            get
            {
                return this.subjectField;
            }
            set
            {
                this.subjectField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Quantity")]
        public List<ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity> Quantity
        {
            get
            {
                return this.quantityField;
            }
            set
            {
                this.quantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesExportFromEUExportQuantityCountry
    {

        private string descField;
        private string valuefield;

      

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string desc
        {
            get
            {
                return this.descField;
            }
            set
            {
                this.descField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valuefield;
            }
            set
            {
                this.valuefield = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesExportFromEUExportQuantitySubject
    {

        private string usetypeField;
        private string valuefield;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string usetype
        {
            get
            {
                return this.usetypeField;
            }
            set
            {
                this.usetypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valuefield;
            }
            set
            {
                this.valuefield = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity
    {

        private ODSReportingODSQuantitiesExportFromEUExportQuantityQuantitySubstanceCode substanceCodeField;

        private string valueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesExportFromEUExportQuantityQuantitySubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesExportFromEUExportQuantityQuantitySubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesPauFdst
    {

        private List<ODSReportingODSQuantitiesPauFdstProcessQuantity> processQuantityField = new List<ODSReportingODSQuantitiesPauFdstProcessQuantity>();

        private string commentsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("ProcessQuantity")]
        public List<ODSReportingODSQuantitiesPauFdstProcessQuantity> ProcessQuantity
        {
            get
            {
                return this.processQuantityField;
            }
            set
            {
                this.processQuantityField = value;
            }
        }

        /// <remarks/>
        public string Comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesPauFdstProcessQuantity
    {

        private ODSReportingODSQuantitiesPauFdstProcessQuantityProcess processField;

        private List<ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity> emissionsField = new List<ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity>();

        private List<ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity> makeUpField = new List<ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity>();

        /// <remarks/>
        public ODSReportingODSQuantitiesPauFdstProcessQuantityProcess Process
        {
            get
            {
                return this.processField;
            }
            set
            {
                this.processField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Quantity", IsNullable = false)]
        public List<ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity> Emissions
        {
            get
            {
                return this.emissionsField;
            }
            set
            {
                this.emissionsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Quantity", IsNullable = false)]
        public List<ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity> MakeUp
        {
            get
            {
                return this.makeUpField;
            }
            set
            {
                this.makeUpField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesPauFdstProcessQuantityProcess
    {

        private string codeField;

        private string commentField;

        private string containmentField;

        private string alternativesField;

        private string substanceField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string code
        {
            get
            {
                return this.codeField;
            }
            set
            {
                this.codeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string comment
        {
            get
            {
                return this.commentField;
            }
            set
            {
                this.commentField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string containment
        {
            get
            {
                return this.containmentField;
            }
            set
            {
                this.containmentField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string alternatives
        {
            get
            {
                return this.alternativesField;
            }
            set
            {
                this.alternativesField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string substance
        {
            get
            {
                return this.substanceField;
            }
            set
            {
                this.substanceField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesPauFdstProcessQuantityEmissionsQuantity
    {

        private ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityEmissionsSubstanceCode substanceCodeField;

        private string valueField;

        private string estimatedValueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityEmissionsSubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }

        /// <remarks/>
        public string EstimatedValue
        {
            get
            {
                return this.estimatedValueField;
            }
            set
            {
                this.estimatedValueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityEmissionsSubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesPauFdstProcessQuantityMakeUpQuantity
    {

        private ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityMakeUpSubstanceCode substanceCodeField;

        private string valueField;

        private string estimatedValueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityMakeUpSubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }

        /// <remarks/>
        public string EstimatedValue
        {
            get
            {
                return this.estimatedValueField;
            }
            set
            {
                this.estimatedValueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesPauFdstProcessQuantityQuantityMakeUpSubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesDestruction
    {
        private string commentsField;
        private List<ODSReportingODSQuantitiesDestructionDestructionQuantity> destructionQuantityField = new List<ODSReportingODSQuantitiesDestructionDestructionQuantity>();

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("DestructionQuantity")]
        public List<ODSReportingODSQuantitiesDestructionDestructionQuantity> DestructionQuantity
        {
            get
            {
                return this.destructionQuantityField;
            }
            set
            {
                this.destructionQuantityField = value;
            }
        }
        public string Comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesDestructionDestructionQuantity
    {

        private ODSReportingODSQuantitiesDestructionDestructionQuantityDestructionTechnology destructionTechnologyField;

        private List<ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity> quantityField = new List<ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity>();

        /// <remarks/>
        public ODSReportingODSQuantitiesDestructionDestructionQuantityDestructionTechnology DestructionTechnology
        {
            get
            {
                return this.destructionTechnologyField;
            }
            set
            {
                this.destructionTechnologyField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Quantity")]
        public List<ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity> Quantity
        {
            get
            {
                return this.quantityField;
            }
            set
            {
                this.quantityField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesDestructionDestructionQuantityDestructionTechnology
    {

        private string codeField;
        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string code
        {
            get
            {
                return this.codeField;
            }
            set
            {
                this.codeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity
    {

        private ODSReportingODSQuantitiesDestructionDestructionQuantityQuantitySubstanceCode substanceCodeField;

        private string valueField;
        private string table14Emissions;
        private string table14EmissionsComment;
        private string byP;
        private string eq;

        /// <remarks/>
        public ODSReportingODSQuantitiesDestructionDestructionQuantityQuantitySubstanceCode SubstanceCode
        {
            get
            {
                return this.substanceCodeField;
            }
            set
            {
                this.substanceCodeField = value;
            }
        }

        /// <remarks/>
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }

        /// <remarks/>
        public string Table14Emissions
        {
            get
            {
                return this.table14Emissions;
            }
            set
            {
                this.table14Emissions = value;
            }
        }

        /// <remarks/>
        /*public string Table14EmissionsComment
        {
            get
            {
                return this.table14EmissionsComment;
            }
            set
            {
                this.table14EmissionsComment = value;
            }
        }*/

        /// <remarks/>
        public string ByP
        {
            get
            {
                return this.byP;
            }
            set
            {
                this.byP = value;
            }
        }

        /// <remarks/>
        public string Eq
        {
            get
            {
                return this.eq;
            }
            set
            {
                this.eq = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesDestructionDestructionQuantityQuantitySubstanceCode
    {

        private bool virginField;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool virgin
        {
            get
            {
                return this.virginField;
            }
            set
            {
                this.virginField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlTextAttribute()]
        public string Value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }


}
