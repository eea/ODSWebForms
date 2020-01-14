using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Models
{
    public class Table12Model: TablesModelBase
    {

        private List<ODSEntities.ReportSubstances> _selectedSubstances = new List<ODSEntities.ReportSubstances>();
        private List<ODSEntities.Process> _processes = new List<ODSEntities.Process>();
        private List<ODSEntities.ProcessByQyt> _processByQyts = new List<ProcessByQyt>();
        private List<Objects.SubstanceLazy> substances = new List<Objects.SubstanceLazy>();
        //data table
        Dictionary<string, decimal> _dataTable = new Dictionary<string, decimal>();
        Dictionary<string, decimal> _dataTableEstimated = new Dictionary<string, decimal>();
        List<Objects.ProcessLazy> _selectedProcess= new List<Objects.ProcessLazy>();
        Dictionary<string, decimal> _totalRow = new Dictionary<string, decimal>();
         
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

        public List<Process> Processes
        {
            get
            {
                return _processes;
            }

            set
            {
                _processes = value;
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

        public Dictionary<string, decimal> DataTableEstimated
        {
            get
            {
                return _dataTableEstimated;
            }

            set
            {
                _dataTableEstimated = value;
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

        public List<ProcessLazy> SelectedProcess
        {
            get
            {
                return _selectedProcess;
            }

            set
            {
                _selectedProcess = value;
            }
        }

        public List<ProcessByQyt> ProcessByQyts
        {
            get
            {
                return _processByQyts ;
            }

            set
            {
                _processByQyts = value;
            }
        }


    }
}
