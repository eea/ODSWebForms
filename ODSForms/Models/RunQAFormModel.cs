using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Models
{
    public class RunQAFormModel : TablesModelBase
    {
        private List<ODSEntities.ReportSubstances> _selectedSubstances = new List<ODSEntities.ReportSubstances>();
        private List<Objects.SubstanceLazy> substances = new List<Objects.SubstanceLazy>();
        private List<ODSEntities.ValidationMessages> _validationMessages = new List<ValidationMessages>();

        private List<Objects.ValidationLazy> validation = new List<Objects.ValidationLazy>();
        private List<ContactInfo> contanctInfo = new List<ContactInfo>();
        private string comment = "";
        private int blockerCount = 0;
        private int warningCount = 0;
        private string reportActivities = "";
        private string reportStatus = "";
        private string trasactionYear = "";
        //List<> validation = new List<Objects.ValidationLazy>();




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


        public List<SubstanceLazy> Substances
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
        public List<ValidationMessages> ValidationMessages
        {
            get
            {
                return _validationMessages;
            }

            set
            {
                _validationMessages = value;
            }
        }
        public List<ValidationLazy> Validation
        {
            get { return validation; }
            set { validation = value; }
        }

        public List<ContactInfo> ContanctInfo
        {
            get { return contanctInfo; }
            set { contanctInfo = value; }
        }
        public string Comment
        {
            get { return comment; }
            set { comment = value; }
        }
        public int BlockerCount
        {
            get { return blockerCount; }
            set { blockerCount = value; }
        }
        public int WarningCount
        {
            get { return warningCount; }
            set { warningCount = value; }
        }
    }
}