using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Models
{
    public class Table3Model: TablesModelBase
    {

        private List<ODSEntities.ReportSubstances> _selectedSubstances = new List<ODSEntities.ReportSubstances>();
        private List<ODSEntities.UseTypes> _useTypes = new List<ODSEntities.UseTypes>();
        private List<Objects.SubstanceLazy> substances = new List<Objects.SubstanceLazy>();
        //data table
        Dictionary<string, decimal> _dataTable = new Dictionary<string, decimal>();
        List<Objects.UsesLazy> _selectedUseTypes = new List<Objects.UsesLazy>();
        Dictionary<string, decimal> _totalRow = new Dictionary<string, decimal>();
        private string comments = "";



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

        public Dictionary<string, decimal> TotalRow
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

        public string Comments
        {
            get
            {
                return comments;
            }
            set
            {
                comments = value;
            }
        }
    }
}