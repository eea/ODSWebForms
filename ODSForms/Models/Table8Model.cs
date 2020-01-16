using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Models
{
    public class Table8Model: TablesModelBase
    {

        private List<ODSEntities.ReportSubstances> _selectedSubstances = new List<ODSEntities.ReportSubstances>();
        private List<ODSEntities.UseTypes> _useTypes = new List<ODSEntities.UseTypes>();
        private List<Objects.SubstanceLazy> substances = new List<Objects.SubstanceLazy>();
        //data table
        Dictionary<string, decimal> _dataTable = new Dictionary<string, decimal>();
        List<Objects.UsesLazy> _selectedUseTypes = new List<Objects.UsesLazy>();
        Dictionary<long, decimal> _totalJanuaryRow = new Dictionary<long, decimal>();
        Dictionary<long, decimal> _totalDecemberRow = new Dictionary<long, decimal>();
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
        public Dictionary<long, decimal> TotalJanuaryRow
        {
            get
            {
                return _totalJanuaryRow;
            }

            set
            {
                _totalJanuaryRow = value;
            }
        }
        public Dictionary<long, decimal> TotalDecemberRow
        {
            get
            {
                return _totalDecemberRow;
            }

            set
            {
                _totalDecemberRow = value;
            }
        }
        public List<UsesLazy> SelectedUseTypes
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
    }
}