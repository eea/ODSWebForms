using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class UsesLazy
    {
        private long _id = -1;
        private int _useType = -1;
        private string _name = "";
        private string _otherDescription = "";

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

        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                _name = value;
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

        public string getUseType()
        {
            return Name + ((OtherDescription != "") ? ":" + OtherDescription : ""); 
        }

    }
}