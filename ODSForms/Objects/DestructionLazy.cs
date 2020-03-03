using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class DestructionLazy
    {
        private long _id = -1;
        private int _code = -1;
        private string _desc = "";
        private string _otherDescription = "";
        private string _comment = "";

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

        public int Code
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

        public string Desc
        {
            get
            {
                return _desc;
            }

            set
            {
                _desc = value;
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

        public string Comment {
            get
            {
                return _comment;
            }

            set
            {
                _comment = value;
            }
        }


        public string getDesctruction()
        {
            return Desc.Replace("(specify in comments field)", ": " + _comment) + ((_otherDescription != "") ? ":" + _otherDescription : ""); 
        }

    }
}