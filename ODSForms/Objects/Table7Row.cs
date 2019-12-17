using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace ODSForms.Objects
{ 
    public class Table7Row:UsesLazy
    {
        private string _customProcess = "";
        private int _cpCountryId = -1;
        private string _cpCountryCode = "";
        private string _cpCountry = "";
       
        

        public string CustomProcess
        {
            get
            {
                return _customProcess;
            }

            set
            {
                _customProcess = value;
            }
        }


        public string CPCountryCode
        {
            get
            {
                return _cpCountryCode;
            }

            set
            {
                _cpCountryCode = value;
            }
        }

        public string CPCountry
        {
            get
            {
                return _cpCountry;
            }

            set
            {
                _cpCountry = value;
            }
        }

        public int CPCountryId
        {
            get
            {
                return _cpCountryId;
            }

            set
            {
                _cpCountryId = value;
            }
        }



        public string getCustomProcess()
        {

            return _customProcess + ";" + _cpCountry;
        }
        public string getCustomProcessFull()
        {

            return _customProcess + ";" + _cpCountryId + ";" + _cpCountry;
        }
    }
}