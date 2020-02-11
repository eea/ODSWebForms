using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class Table11Row:UsesLazy
    {
        private int _country = -1;
        private string _countryDesc = "";
        private string _rowCode = "";

        public int Country
        {
            get
            {
                return _country;
            }
            set
            {
                _country = value;
            }
        }
        public string CountryDesc {
            get
            {
                return _countryDesc;
            }
            set
            {
                _countryDesc = value;
            }
        }

        public string RowCode
        {
            get
            {
                return _rowCode;
            }

            set
            {
                _rowCode = value;
            }
        }
    }
}