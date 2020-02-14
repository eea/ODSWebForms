using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Models
{
    public class Table14Model: TablesModelBase
    {

        private List<ODSEntities.ReportSubstances> _selectedSubstances = new List<ODSEntities.ReportSubstances>();
        private List<ODSEntities.DestructionTechs> _destruction = new List<ODSEntities.DestructionTechs>();
        private List<Objects.SubstanceLazy> substances = new List<Objects.SubstanceLazy>();
        //data table
        Dictionary<string, decimal?> _dataTable = new Dictionary<string, decimal?>();
        Dictionary<string, string> _dataTableComment = new Dictionary<string, string>();
        List<Objects.DestructionLazy> _selectedDestruction = new List<Objects.DestructionLazy>();
        Dictionary<long, decimal?> _totalRow = new Dictionary<long, decimal?>();
        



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

        public List<DestructionTechs> Destruction
        {
            get
            {
                return _destruction;
            }

            set
            {
                _destruction = value;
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

        public Dictionary<string, decimal?> DataTable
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

        public Dictionary<string, string> DataTableComment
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

        public Dictionary<long, decimal?> TotalRow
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

        public List<DestructionLazy> SelectedDestruction
        {
            get
            {
                return _selectedDestruction;
            }

            set
            {
                _selectedDestruction = value;
            }
        }
    }
}