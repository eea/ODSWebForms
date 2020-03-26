using System.Collections.Generic;
using ODSEntities;

namespace ODSForms.Models
{
    public class CompanyReports: ModelBase
    {

        private ODSEntities.Companies _company;
        private List<Objects.CompanyReportRow> _reports = new List<Objects.CompanyReportRow>();

        public Companies Company
        {
            get
            {
                return _company;
            }

            set
            {
                _company = value;
            }
        }

        public List<Objects.CompanyReportRow> Reports
        {
            get
            {
                return _reports;
            }

            set
            {
                _reports = value;
            }
        }
    }
}