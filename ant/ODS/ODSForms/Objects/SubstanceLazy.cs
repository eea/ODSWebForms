using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class SubstanceLazy
    {
        private long _id = -1;
        private string _code = "";
        private bool _virgin = false;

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

        public bool Virgin
        {
            get
            {
                return _virgin;
            }

            set
            {
                _virgin = value;
            }
        }
    }
}