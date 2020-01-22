using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class UsesCompanyLazy: UsesLazy
    {
        private int _companyId = -1;
        private string _companyName = "";
        private string _companyAddress = "";
        private int _companyCountryId = -1;
        private string _companyCountryCode ="";
        private string _companyCountry = "";

        public int CompanyId
        {
            get
            {
                return _companyId;
            }

            set
            {
                _companyId = value;
            }
        }

        public string CompanyName
        {
            get
            {
                return _companyName;
            }

            set
            {
                _companyName = value;
            }
        }

        public string CompanyAddress
        {
            get
            {
                return _companyAddress;
            }

            set
            {
                _companyAddress = value;
            }
        }

        public string CompanyCountryCode
        {
            get
            {
                return _companyCountryCode;
            }

            set
            {
                _companyCountryCode = value;
            }
        }

        public string CompanyCountry
        {
            get
            {
                return _companyCountry;
            }

            set
            {
                _companyCountry = value;
            }
        }

        public int CompanyCountryId
        {
            get
            {
                return _companyCountryId;
            }

            set
            {
                _companyCountryId = value;
            }
        }

        public string getCompany() {

            return _companyName + ";" + _companyAddress + ";" + _companyCountry;
        }
        public string getMediumCompany()
        {

            return _companyId.ToString() + ";" + _companyName + ";" + _companyAddress + ";" + _companyCountryId + ";;" + _companyCountry;
        }

        public string getFullCompany()
        {

            return _companyId.ToString() + ";" + _companyName + ";" + _companyAddress + ";" + _companyCountryId + ";" + _companyCountryCode + ";" + _companyCountry;
        }
    }
}