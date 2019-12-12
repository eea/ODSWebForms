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
            get => message;
            set => message = value;
        }

        public string SectionTitle
        {
            get => sectionTitle;
            set => sectionTitle = value;
        }

        public string ErrLevel {
            get => errLevel;
            set => errLevel = value;
        }

        public string Substance
        {
            get => substance;
            set => substance = value;
        }
        public string ErrCode {
            get => errCode;
            set => errCode = value;
        }
    }
}
