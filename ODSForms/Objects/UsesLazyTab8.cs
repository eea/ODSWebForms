using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class UsesLazyTab8 : UsesLazy
    {
       
        private string _comment = "";

     
        public string Comment
        {
            get
            {
                return _comment;
            }

            set
            {
                _comment = value;
            }
        }


    }
}