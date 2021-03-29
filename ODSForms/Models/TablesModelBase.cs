using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Models
{
    public class TablesModelBase: ModelBase
    {
        private int _companyId = -1;
        private String _companyName = "";
        private String _companyCode = "";
        private long _reportId = -1;
        private String _year = "";
        private string _hash = "";

        public string getHash(bool pCreate)
        {
            /*if (pCreate) {
                Random random = new Random(DateTime.Now.Millisecond);
                
                string newHash = random.Next(111, 999).ToString() + random.Next(111, 999).ToString() + random.Next(111, 999).ToString();
                while (_hash == newHash) {
                    random = new Random(DateTime.Now.Millisecond);
                    newHash = random.Next(111, 999).ToString() + random.Next(111, 999).ToString() + random.Next(111, 999).ToString();
                }
                _hash = newHash;
            }
            return _hash;*/

            //string _hash = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fffffff").GetHashCode().ToString();
            string _hash = DateTime.Now.ToString("yyyyMMddHHmmssfffffff");

            return _hash;
        }


        public int CompanyId
        {
            get
            {
                return _companyId;
            }

            set
            {
                _companyId = value;
            }
        }

        public string CompanyName
        {
            get
            {
                return _companyName;
            }

            set
            {
                _companyName = value;
            }
        }

        public string CompanyCode
        {
            get
            {
                return _companyCode;
            }

            set
            {
                _companyCode = value;
            }
        }

        public long ReportId
        {
            get
            {
                return _reportId;
            }

            set
            {
                _reportId = value;
            }
        }

        public string Year
        {
            get
            {
                return _year;
            }

            set
            {
                _year = value;
            }
        }



    }
}