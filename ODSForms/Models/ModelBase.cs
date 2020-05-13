using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Models
{
    public class ModelBase
    {

        private string _envelope = "";

        public string Envelope {
            get {
                return ((Objects.Traveler)HttpContext.Current.Session["TRAVELER"]).Envelope.ToString();
            }
        }

    }
}