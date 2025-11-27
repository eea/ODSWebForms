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
        Dictionary<string, int> _dataTable = new Dictionary<string, int>();
        Dictionary<string, int> _dataTableByP = new Dictionary<string, int>();
        Dictionary<string, int> _dataTableEq = new Dictionary<string, int>();
        Dictionary<string, string> _dataTableComment = new Dictionary<string, string>();
        List<Objects.DestructionLazy> _selectedDestruction = new List<Objects.DestructionLazy>();
        Dictionary<long, int> _totalRow = new Dictionary<long, int>();
        Dictionary<string, decimal> _emissionsLinkedDestruction = new Dictionary<string, decimal>();
        Dictionary<string, string> _emissionsComments = new Dictionary<string, string>();

        private string _rowCode = "";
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

        public Dictionary<string,int> DataTable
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

        public Dictionary<string, int> DataTableByP
        {
            get
            {
                return _dataTableByP;
            }

            set
            {
                _dataTableByP = value;
            }
        }

        public Dictionary<string, int> DataTableEq
        {
            get
            {
                return _dataTableEq;
            }

            set
            {
                _dataTableEq = value;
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

        public string RowCode {
            get {
                return _rowCode;
            }
            set
            {
                _rowCode=value;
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

        public Dictionary<string, decimal> EmissionsLinkedDestruction
        {
            get
            {
                return _emissionsLinkedDestruction;
            }

            set
            {
                _emissionsLinkedDestruction = value;
            }
        }

        public Dictionary<string, string> EmissionsComments
        {
            get
            {
                return _emissionsComments;
            }
            set
            {
                _emissionsComments = value;
            }
        }
    }
}