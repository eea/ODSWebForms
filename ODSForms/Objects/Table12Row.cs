using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;



namespace ODSForms.Objects
{ 
    public class Table12Row:UsesLazy
    {
        private String processDescription = "";
        private String processComment = "";
        private String processContaiment = "";
        private List<ODSEntities.ReportSubstancesProcess> _reportSubstancesProcess = new List<ODSEntities.ReportSubstancesProcess>();

        public string ProcessDescription
        {
            get
            {
                return processDescription;
            }

            set
            {
                processDescription = value;
            }
        }

        public string ProcessComment
        {
            get
            {
                return processComment;
            }

            set
            {
                processComment = value;
            }
        }

        public string ProcessContaiment
        {
            get
            {
                return processContaiment;
            }

            set
            {
                processContaiment = value;
            }
        }

        public List<ODSEntities.ReportSubstancesProcess> ReportSubstancesProcess
        {
            get
            {
                return _reportSubstancesProcess;
            }

            set
            {
                _reportSubstancesProcess = value;
            }
        }


        public String FullName()
        {
            
                return (ProcessDescription + " " + ProcessComment + " " + ProcessContaiment);
           
        }
      }
}