using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class ProcessLazy
    {
        private long _id = -1;
        private string _code = "";
        private string _Description = "";
        private string _needDesc = "";
        private string _substanceCode = "";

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

        public string SubstanceCode
        {
            get
            {
                return _substanceCode;
            }

            set
            {
                _substanceCode = value;
            }
        }
        public string Description
        {
            get
            {
                return _Description;
            }

            set
            {
                _Description = value;
            }
        }

        public string NeedDesc
        {
            get
            {
                return _needDesc;
            }

            set
            {
                _needDesc = value;
            }
        }


    }
  }