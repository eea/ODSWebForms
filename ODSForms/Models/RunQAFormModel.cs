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

        List<Objects.ValidationLazy> validation = new List<Objects.ValidationLazy>();




        public List<ReportSubstances> SelectedSubstances {
            get => _selectedSubstances;
            set => _selectedSubstances = value;
        }


        public List<SubstanceLazy> Substances {
            get => substances;
            set => substances = value;
        }
        public List<ValidationMessages> ValidationMessages {
            get
            {
                return _validationMessages;
            }

            set
            {
                _validationMessages = value;
            }
        }
        public List<ValidationLazy> Validation {
            get => validation;
            set => validation = value;
        }
    }
}