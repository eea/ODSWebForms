using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Models
{
    public class JSONResponseModel
    {

        public JSONResponseModel() {
            data = new List<string>();
        }

        public string response { get; set; }
        public string message { get; set; }
        public List<string> data { get; set; }
    }

    

}