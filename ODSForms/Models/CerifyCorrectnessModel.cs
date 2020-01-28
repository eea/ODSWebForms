using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Models
{
    public class CerifyCorrectnessModel : TablesModelBase
    {

        private List<ODSEntities.ReportSubstances> _selectedSubstances = new List<ODSEntities.ReportSubstances>();
        private List<ODSEntities.UseTypes> _useTypes = new List<ODSEntities.UseTypes>();
        private long _status = new long();
        private string _comment = "";
        private List<Objects.SubstanceLazy> substances = new List<Objects.SubstanceLazy>();
        private List<ODSEntities.Countries> _countries = new List<ODSEntities.Countries>();
        //data table
        Dictionary<string, decimal> _dataTable = new Dictionary<string, decimal>();
        List<Objects.Table11Row> _selectedUseTypes = new List<Objects.Table11Row>();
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

        public long Status
        { 
            get
            {
            return _status;
            }
            
            set
            {
                _status = value;
            }
        }

        public string Comment
        {
            get
            {
                return _comment;
            }

            set
            {
                _comment = value;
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

        public List<Table11Row> SelectedUseTypes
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
    }
}