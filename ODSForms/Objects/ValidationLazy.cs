using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ODSForms.Objects
{
    public class ValidationLazy : Controller
    {
        // GET: ValidationLazy
        private string substance;
        //private bool
        private string sectionTitle;
        private string errLevel;
        private string message;
        private string errCode;

        public string Message {
            get { return message; }
            set { message = value; }
        }

        public string SectionTitle
        {
            get { return sectionTitle; }
            set { sectionTitle = value; }
        }

        public string ErrLevel {
            get { return errLevel; }
            set { errLevel = value; }
        }

        public string Substance
        {
            get { return substance; }
            set { substance = value; }
        }
        public string ErrCode {
            get { return errCode; }
            set { errCode = value; }
        }
    }
}
