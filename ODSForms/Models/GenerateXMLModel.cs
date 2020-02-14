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

        private ODSReportingGeneralReportData generalReportDataField;

        private List<ODSReportingSubstance> oDSSubstancesField = new List<ODSReportingSubstance>();

        private ODSReportingODSQuantities oDSQuantitiesField;

        private object commentsField;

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
        public object Comments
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

        private System.DateTime submissionDateField;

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
        [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
        public System.DateTime SubmissionDate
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

        private object vatCodeField;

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
        public object VatCode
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

        private object cityField;

        private object regionField;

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
        public object City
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
        public object Region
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

        private object faxNumberField;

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
        public object FaxNumber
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

        private List<ODSReportingODSQuantitiesTotalProduction> totalProductionField = new List<ODSReportingODSQuantitiesTotalProduction>();

        private List<ODSReportingODSQuantitiesIndustrialRationalisation> industrialRationalisationField = new List<ODSReportingODSQuantitiesIndustrialRationalisation>();

        private ODSReportingODSQuantitiesRecycledReclaimedQuantity[] recycledReclaimedField;

        private ODSReportingODSQuantitiesTotalRecieved totalRecievedField;

        private ODSReportingODSQuantitiesTotalImports totalImportsField;

        private ODSReportingODSQuantitiesStockQuantity[] totalStocksField;

        private ODSReportingODSQuantitiesStockQuantity1[] producerStocksField;

        private ODSReportingODSQuantitiesSalesEUMarket salesEUMarketField;

        private ODSReportingODSQuantitiesExportFromEU exportFromEUField;

        private ODSReportingODSQuantitiesPauFdst pauFdstField;

        private object useWithinReportingField;

        private ODSReportingODSQuantitiesDestruction destructionField;

        /// <remarks/>
        public List<ODSReportingODSQuantitiesTotalProduction> TotalProduction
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
        public List<ODSReportingODSQuantitiesIndustrialRationalisation> IndustrialRationalisation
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
        public ODSReportingODSQuantitiesRecycledReclaimedQuantity[] RecycledReclaimed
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
        [System.Xml.Serialization.XmlArrayItemAttribute("StockQuantity", IsNullable = false)]
        public ODSReportingODSQuantitiesStockQuantity[] TotalStocks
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
        [System.Xml.Serialization.XmlArrayItemAttribute("StockQuantity", IsNullable = false)]
        public ODSReportingODSQuantitiesStockQuantity1[] ProducerStocks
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
        public object UseWithinReporting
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

        private ODSReportingODSQuantitiesTotalProductionProductionQuantity productionQuantityField;

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalProductionProductionQuantity ProductionQuantity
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

        private int valueField;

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
        public int Value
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

        private ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity companyQuantityField;

        /// <remarks/>
        public ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantity CompanyQuantity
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

        private ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity[] quantityField;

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
        public ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity[] Quantity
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

        private object companyNameField;

        private object companyAddressField;

        private ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityCompanyCountry countryField;

        /// <remarks/>
        public object CompanyName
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
        public object CompanyAddress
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
    public partial class ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantity
    {

        private ODSReportingODSQuantitiesIndustrialRationalisationCompanyQuantityQuantitySubstanceCode substanceCodeField;

        private object valueField;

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
        public object Value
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

        private ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity[] quantityField;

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
        public ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity[] Quantity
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
    public partial class ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantity
    {

        private ODSReportingODSQuantitiesRecycledReclaimedQuantityQuantitySubstanceCode substanceCodeField;

        private object valueField;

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
        public object Value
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

        private ODSReportingODSQuantitiesTotalRecievedCompanyQuantity companyQuantityField;

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalRecievedCompanyQuantity CompanyQuantity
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

        private ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity[] quantityField;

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
        public ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity[] Quantity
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
    public partial class ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantity
    {

        private ODSReportingODSQuantitiesTotalRecievedCompanyQuantityQuantitySubstanceCode substanceCodeField;

        private ushort valueField;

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
        public ushort Value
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

        private ODSReportingODSQuantitiesTotalImportsImportQuantity importQuantityField;

        /// <remarks/>
        public ODSReportingODSQuantitiesTotalImportsImportQuantity ImportQuantity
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
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalImportsImportQuantity
    {

        private ODSReportingODSQuantitiesTotalImportsImportQuantityCountry countryField;

        private object customsProcedureField;

        private ODSReportingODSQuantitiesTotalImportsImportQuantitySubject subjectField;

        private ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity[] quantityField;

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
        public object CustomsProcedure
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
        public ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity[] Quantity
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
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesTotalImportsImportQuantitySubject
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
    public partial class ODSReportingODSQuantitiesTotalImportsImportQuantityQuantity
    {

        private ODSReportingODSQuantitiesTotalImportsImportQuantityQuantitySubstanceCode substanceCodeField;

        private object valueField;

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
        public object Value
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
    public partial class ODSReportingODSQuantitiesStockQuantity
    {

        private ODSReportingODSQuantitiesStockQuantitySubject subjectField;

        private ODSReportingODSQuantitiesStockQuantityQuantity[] quantityField;

        private string dateField;

        /// <remarks/>
        public ODSReportingODSQuantitiesStockQuantitySubject Subject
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
        public ODSReportingODSQuantitiesStockQuantityQuantity[] Quantity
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
    public partial class ODSReportingODSQuantitiesStockQuantitySubject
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
    public partial class ODSReportingODSQuantitiesStockQuantityQuantity
    {

        private ODSReportingODSQuantitiesStockQuantityQuantitySubstanceCode substanceCodeField;

        private string valueField;

        private string descriptionField;

        private string stocksPrevYearField;

        /// <remarks/>
        public ODSReportingODSQuantitiesStockQuantityQuantitySubstanceCode SubstanceCode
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
    public partial class ODSReportingODSQuantitiesStockQuantityQuantitySubstanceCode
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
    public partial class ODSReportingODSQuantitiesStockQuantity1
    {

        private ODSReportingODSQuantitiesStockQuantitySubject1 subjectField;

        private ODSReportingODSQuantitiesStockQuantityQuantity1[] quantityField;

        private string dateField;

        /// <remarks/>
        public ODSReportingODSQuantitiesStockQuantitySubject1 Subject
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
        public ODSReportingODSQuantitiesStockQuantityQuantity1[] Quantity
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
    public partial class ODSReportingODSQuantitiesStockQuantitySubject1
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
    public partial class ODSReportingODSQuantitiesStockQuantityQuantity1
    {

        private ODSReportingODSQuantitiesStockQuantityQuantitySubstanceCode1 substanceCodeField;

        private object valueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesStockQuantityQuantitySubstanceCode1 SubstanceCode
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
        public object Value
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
    public partial class ODSReportingODSQuantitiesStockQuantityQuantitySubstanceCode1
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

        private ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity saleEUQuantityField;

        /// <remarks/>
        public ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantity SaleEUQuantity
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

        private ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity[] quantityField;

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
        public ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity[] Quantity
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

        private object companyNameField;

        private object companyAddressField;

        private ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityCompanyCountry countryField;

        /// <remarks/>
        public object CompanyName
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
        public object CompanyAddress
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
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantitySubject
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
    public partial class ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantity
    {

        private ODSReportingODSQuantitiesSalesEUMarketSaleEUQuantityQuantitySubstanceCode substanceCodeField;

        private object valueField;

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
        public object Value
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

        private ODSReportingODSQuantitiesExportFromEUExportQuantity exportQuantityField;

        /// <remarks/>
        public ODSReportingODSQuantitiesExportFromEUExportQuantity ExportQuantity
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
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesExportFromEUExportQuantity
    {

        private ODSReportingODSQuantitiesExportFromEUExportQuantityCountry countryField;

        private ODSReportingODSQuantitiesExportFromEUExportQuantitySubject subjectField;

        private ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity[] quantityField;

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
        public ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity[] Quantity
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
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesExportFromEUExportQuantitySubject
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
    public partial class ODSReportingODSQuantitiesExportFromEUExportQuantityQuantity
    {

        private ODSReportingODSQuantitiesExportFromEUExportQuantityQuantitySubstanceCode substanceCodeField;

        private object valueField;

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
        public object Value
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

        private ODSReportingODSQuantitiesPauFdstProcessQuantity processQuantityField;

        private object commentsField;

        /// <remarks/>
        public ODSReportingODSQuantitiesPauFdstProcessQuantity ProcessQuantity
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
        public object Comments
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

        private ODSReportingODSQuantitiesPauFdstProcessQuantityQuantity[] emissionsField;

        private ODSReportingODSQuantitiesPauFdstProcessQuantityQuantity1[] makeUpField;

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
        public ODSReportingODSQuantitiesPauFdstProcessQuantityQuantity[] Emissions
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
        public ODSReportingODSQuantitiesPauFdstProcessQuantityQuantity1[] MakeUp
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
    public partial class ODSReportingODSQuantitiesPauFdstProcessQuantityQuantity
    {

        private ODSReportingODSQuantitiesPauFdstProcessQuantityQuantitySubstanceCode substanceCodeField;

        private byte valueField;

        private byte estimatedValueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesPauFdstProcessQuantityQuantitySubstanceCode SubstanceCode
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
        public byte Value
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
        public byte EstimatedValue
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
    public partial class ODSReportingODSQuantitiesPauFdstProcessQuantityQuantitySubstanceCode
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
    public partial class ODSReportingODSQuantitiesPauFdstProcessQuantityQuantity1
    {

        private ODSReportingODSQuantitiesPauFdstProcessQuantityQuantitySubstanceCode1 substanceCodeField;

        private ushort valueField;

        private ushort estimatedValueField;

        /// <remarks/>
        public ODSReportingODSQuantitiesPauFdstProcessQuantityQuantitySubstanceCode1 SubstanceCode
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
        public ushort Value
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
        public ushort EstimatedValue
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
    public partial class ODSReportingODSQuantitiesPauFdstProcessQuantityQuantitySubstanceCode1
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

        private ODSReportingODSQuantitiesDestructionDestructionQuantity destructionQuantityField;

        /// <remarks/>
        public ODSReportingODSQuantitiesDestructionDestructionQuantity DestructionQuantity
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
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesDestructionDestructionQuantity
    {

        private ODSReportingODSQuantitiesDestructionDestructionQuantityDestructionTechnology destructionTechnologyField;

        private ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity[] quantityField;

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
        public ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity[] Quantity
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
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class ODSReportingODSQuantitiesDestructionDestructionQuantityQuantity
    {

        private ODSReportingODSQuantitiesDestructionDestructionQuantityQuantitySubstanceCode substanceCodeField;

        private object valueField;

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
        public object Value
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
