using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class CompanyReportRow 
    {
        private int _warningCount = 0;
        private int _blockerCount = 0;
        private ODSEntities.ODSReporting _report = null;

        public int WarningCount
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
        public int BlockerCount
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

        public ODSEntities.ODSReporting Report
        {
            get
            {
                return _report;
            }

            set
            {
                _report = value;
            }
        }
    }
}