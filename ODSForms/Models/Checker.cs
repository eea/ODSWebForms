using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Models
{
    public class Checker : ModelBase
    {
        private string _doomRequest = "";

        public string DoomRequest {
            get { return _doomRequest; }
            set { _doomRequest = value; }
        }

        private List<string> _properties = new List<string>();
        
        public List<string> Properties {
            get { return _properties; }
            set { _properties = value; }
        }

        private List<string> _parameters = new List<string>();

        public List<string> Parameters
        {
            get { return _parameters; }
            set { _parameters = value; }
        }

        private List<string> _headers = new List<string>();

        public List<string> Headers
        {
            get { return _headers; }
            set { _headers = value; }
        }
        private List<string> _cookies = new List<string>();

        public List<string> Cookies
        {
            get { return _cookies; }
            set { _cookies = value; }
        }


        private List<string> _form = new List<string>();

        public List<string> Form
        {
            get { return _form; }
            set { _form = value; }
        }

        private List<string> _servervariables = new List<string>();

        public List<string> ServerVariables
        {
            get { return _servervariables; }
            set { _servervariables = value; }
        }
    }
}