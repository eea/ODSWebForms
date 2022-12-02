using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class Table15Row : UsesLazy
    {
        private string _code = "";
        private string _sumA = "";
        private string _sumB = "";
        private string _total = "";
        private string _errorCode = "";
        private string _errorMessage = "";
        private string _comments = "";
        private string _sectionTitle = "";

        public string Code
        {
            get
            {
                return _code;
            }

            set
            {
                _code = value;
            }
        }

        public string SumA
        {
            get
            {
                return _sumA;
            }

            set
            {
                _sumA = value;
            }
        }

        public string SumB
        {
            get
            {
                return _sumB;
            }

            set
            {
                _sumB = value;
            }
        }

        public string Total
        {
            get
            {
                return _total;
            }

            set
            {
                _total = value;
            }
        }

        public string ErrorCode
        {
            get
            {
                return _errorCode;
            }

            set
            {
                _errorCode = value;
            }
        }

        public string ErrorMessage
        {
            get
            {
                return _errorMessage;
            }

            set
            {
                _errorMessage = value;
            }
        }

        public string Comments
        {
            get
            {
                return _comments;
            }

            set
            {
                _comments = value;
            }
        }

        public string SectionTitle
        {
            get
            {
                return _sectionTitle;
            }

            set
            {
                _sectionTitle = value;
            }
        }


    }
}