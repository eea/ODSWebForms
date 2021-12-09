using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Models
{
    public class Table10Model: TablesModelBase
    {

        private List<ODSEntities.ReportSubstances> _selectedSubstances = new List<ODSEntities.ReportSubstances>();
        private List<ODSEntities.UseTypes> _useTypes = new List<ODSEntities.UseTypes>();
        private List<ODSEntities.Countries> _countries = new List<ODSEntities.Countries>();
        private List<Objects.SubstanceLazy> substances = new List<Objects.SubstanceLazy>();
        private Dictionary<int, string> companyNames = new Dictionary<int, string>();

        //data table
        Dictionary<string, decimal> _dataTable = new Dictionary<string, decimal>();
        List<Objects.UsesCompanyLazy> _selectedUseTypes = new List<Objects.UsesCompanyLazy>();
        Dictionary<long, decimal> _totalRow = new Dictionary<long, decimal>();
        



        public List<ReportSubstances> SelectedSubstances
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

        public List<UseTypes> UseTypes
        {
            get
            {
                return _useTypes;
            }

            set
            {
                _useTypes = value;
            }
        }

        public List<Objects.SubstanceLazy> Substances
        {
            get
            {
                return substances;
            }

            set
            {
                substances = value;
            }
        }

        public Dictionary<string, decimal> DataTable
        {
            get
            {
                return _dataTable;
            }

            set
            {
                _dataTable = value;
            }
        }

        public Dictionary<long, decimal> TotalRow
        {
            get
            {
                return _totalRow;
            }

            set
            {
                _totalRow = value;
            }
        }

        public List<UsesCompanyLazy> SelectedUseTypes
        {
            get
            {
                return _selectedUseTypes;
            }

            set
            {
                _selectedUseTypes = value;
            }
        }
        public List<Countries> Countries
        {
            get
            {
                return _countries;
            }

            set
            {
                _countries = value;
            }
        }

        public Dictionary<int, string> CompanyNames
        {
            get
            {
                return companyNames;
            }

            set
            {
                companyNames = value;
            }
        }
    }
}