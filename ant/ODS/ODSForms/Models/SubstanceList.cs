using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ODSForms.Objects;
using ODSEntities;

namespace ODSForms.Models
{
    public class SubstanceList: ModelBase
    {
        private int _companyId = -1;
        private String _companyName = "";
        private String _companyCode = "";
        private long _reportId = -1;
        private String _year = "";
        private List<ODSEntities.Substances> _substances = new List<ODSEntities.Substances>();
        private List<ODSEntities.ReportSubstances> _selected = new List<ODSEntities.ReportSubstances>();
        private List<Objects.SubstanceLazy> _selectedSubstances = new List<Objects.SubstanceLazy>();

        public List<Substances> Substances
        {
            get
            {
                return _substances;
            }

            set
            {
                _substances = value;
            }
        }

        public List<SubstanceLazy> SelectedSubstances
        {
            get
            {
                return _selectedSubstances;
            }

            set
            {
                _selectedSubstances = value;
            }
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

        public List<ReportSubstances> Selected
        {
            get
            {
                return _selected;
            }

            set
            {
                _selected = value;
            }
        }
    }
}