using System.Collections.Generic;
using ODSEntities;

namespace ODSForms.Models
{
    public class CompanyReports: ModelBase
    {

        private ODSEntities.Companies _company;
        private List<ODSEntities.ODSReporting> _reports = new List<ODSEntities.ODSReporting>();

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

        public List<ODSEntities.ODSReporting> Reports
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