using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace ODSForms.Objects
{
    public class Table3Row : UsesLazy
    {
        private string _rowCode = "";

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

    public class Table4Row : UsesCompanyLazy
    {
        private string _rowCode = "";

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

    public class Table6Row: UsesCompanyLazy
    {
        private string _rowCode = "";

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

    public class Table10Row : UsesCompanyLazy
    {
        private string _rowCode = "";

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

    public class Table14Row : DestructionLazy {
        private string _rowCode = "";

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

    public class Table7Row:UsesLazy
    {
        private string _customProcess = "";
        private int _customProcessCod = -1;
        private int _cpCountryId = -1;
        private string _cpCountryCode = "";
        private string _cpCountry = "";
        private string _rowCode = "";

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


        public string CustomProcess
        {
            get
            {
                return _customProcess;
            }

            set
            {
                _customProcess = value;
            }
        }

        public int CustomProcessCode
        {
            get
            {
                return _customProcessCod;
            }

            set
            {
                _customProcessCod = value;
            }
        }

        public string CPCountryCode
        {
            get
            {
                return _cpCountryCode;
            }

            set
            {
                _cpCountryCode = value;
            }
        }

        public string CPCountry
        {
            get
            {
                return _cpCountry;
            }

            set
            {
                _cpCountry = value;
            }
        }

        public int CPCountryId
        {
            get
            {
                return _cpCountryId;
            }

            set
            {
                _cpCountryId = value;
            }
        }



        public string getCustomProcess()
        {

            return _customProcess + ";" + _cpCountry;
        }
        public string getCustomProcessFull()
        {

            return _customProcess + ";" + _cpCountryId + ";" + _cpCountry;
        }
    }
}