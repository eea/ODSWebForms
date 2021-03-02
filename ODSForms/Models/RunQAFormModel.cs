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
        private string _selectedRole = "";
        private string _status = "";
        private int _codStatus = "";

        private List<ODSEntities.ReportSubstances> _selectedSubstances = new List<ODSEntities.ReportSubstances>();
        private List<Objects.SubstanceLazy> substances = new List<Objects.SubstanceLazy>();
        private List<ODSEntities.ValidationMessages> _validationMessages = new List<ValidationMessages>();

        private List<Objects.ValidationLazy> validation = new List<Objects.ValidationLazy>();
        private List<ContactInfo> contanctInfo = new List<ContactInfo>();
        private string comment = "";
        private int blockerCount = 0;
        private int warningCount = 0;
        private DateTime? _dateOfSubmission;
        private string _companyAdress = "";
        private string _companyCity = "";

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

        public string SelectedRole
        {
            get { return _selectedRole; }
            set { _selectedRole = value; }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public int CodStatus
        {
            get { return _codStatus; }
            set { _codStatus = value; }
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
        public DateTime? DateOfSubmission
        {
            get { return _dateOfSubmission; }
            set { _dateOfSubmission = value; }
        }
        public string CompanyAdress
        {
            get { return _companyAdress; }
            set { _companyAdress = value; }
        }
        public string CompanyCity
        {
            get { return _companyCity; }
            set { _companyCity = value; }
        }
        public string clearDescription(string pDesc)
        {
            pDesc = pDesc.Replace(" (specify the ODS used and the chemical produced (with CAS number) in the comments field)", "");
            pDesc = pDesc.Replace(" (specify substance and use in comments field)", "");
            pDesc = pDesc.Replace(" (chemical name and CAS number specified in the comments field)", "");
            pDesc = pDesc.Replace(" (chemical name and CAS specified in the comments field)", "");
            pDesc = pDesc.Replace("(chemical name and CAS specified in the comments field)", "");
            return pDesc;
        }
    }
}