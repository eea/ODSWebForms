using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class TableRow
    {
        //Just in case, to know which is the row
        private long _id = -1;
        private int _useType = -1;
        private string _otherDescription = "";
        private long _susbtance = -1;
        private int _value = -1;

        public long Id
        {
            get
            {
                return _id;
            }

            set
            {
                _id = value;
            }
        }

        public int UseType
        {
            get
            {
                return _useType;
            }

            set
            {
                _useType = value;
            }
        }

        public string OtherDescription
        {
            get
            {
                return _otherDescription;
            }

            set
            {
                _otherDescription = value;
            }
        }

        public long Susbtance
        {
            get
            {
                return _susbtance;
            }

            set
            {
                _susbtance = value;
            }
        }

        public int Value
        {
            get
            {
                return _value;
            }

            set
            {
                _value = value;
            }
        }

        public string getCode() {
            return UseType.ToString() + "." + Susbtance.ToString();
        }

        public string getUseType()
        {
            return UseType.ToString() + ":" + OtherDescription;
        }
    }
}