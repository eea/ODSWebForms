using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class QAResultTable : UsesLazy
    {
        private string _blockerDescription = "";
        private string _blockerCount = "";
        private string _warningCount = "";
        private string _blockerMessage = "";
        private string _warningMessage = "";

        public string BlockerDescription
        {
            get
            {
                return _blockerDescription;
            }

            set
            {
                _blockerDescription = value;
            }
        }

        public string BlockerCount
        {
            get
            {
                return _blockerCount;
            }

            set
            {
                _blockerCount = value;
            }
        }

        public string WarningCount
        {
            get
            {
                return _warningCount;
            }

            set
            {
                _warningCount = value;
            }
        }

        public string BlockerMessage
        {
            get
            {
                return _blockerMessage;
            }

            set
            {
                _blockerMessage = value;
            }
        }

        public string WarningMessage
        {
            get
            {
                return _warningMessage;
            }

            set
            {
                _warningMessage = value;
            }
        }



    }
}