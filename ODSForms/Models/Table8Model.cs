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
        Dictionary<string, int> _dataTable = new Dictionary<string, int>();
        Dictionary<string, string> _dataTableComment = new Dictionary<string, string>();
        List<Objects.UsesLazy> _selectedUseTypes = new List<Objects.UsesLazy>();
        Dictionary<long, int> _totalJanuaryRow = new Dictionary<long, int>();
        Dictionary<long, int> _totalDecemberRow = new Dictionary<long, int>();
        Dictionary<long, int> _totalRow = new Dictionary<long, int>();
        List<StocksData> _oldStocksData = new List<StocksData>();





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

        public List<StocksData> OldStocksData
        {
            get
            {
                return _oldStocksData;
            }

            set
            {
                _oldStocksData = value;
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

        public Dictionary<string, int> DataTable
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
        public Dictionary<string, string> DataTableCommnet
        {
            get
            {
                return _dataTableComment;
            }

            set
            {
                _dataTableComment = value;
            }
        }

        public Dictionary<long, int> TotalRow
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
        public Dictionary<long, int> TotalJanuaryRow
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
        public Dictionary<long, int> TotalDecemberRow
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