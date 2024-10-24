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
        private String processAlternatives = "";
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

        public string ProcessAlternatives
        {
            get
            {
                return processAlternatives;
            }

            set
            {
                processAlternatives = value;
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

    public class Table12RowBis
    {
        private string _processId = "";
        private string _rowCode = "";
        private string processCode = "";
        private string processComment = "";
        private string processContaiment = "";
        private string processAlternatives = "";

        private int _usetype = 0;
        private string _usetypeName = "";

        private long _substanceId = 0;
        private string _substanceCode = "";

        public string RowCode
        {
            get
            {
                return _rowCode;
            }

            set
            {
                _rowCode = value;
            }
        }
        public string ProcessId
        {
            get
            {
                return _processId;
            }

            set
            {
                _processId = value;
            }
        }
       
        public string ProcessCode
        {
            get
            {
                return processCode;
            }

            set
            {
                processCode = value;
            }
        }
        public string ProcessComment
        {
            get { return processComment; }

            set
            { processComment = value; }
        }
        public string ProcessContaiment
        {
            get { return processContaiment; }
            set { processContaiment = value; }
        }
        public string ProcessAlternatives
        {
            get { return processAlternatives; }
            set { processAlternatives = value; }
        }
        public int UseType
        {
            get { return _usetype; }

            set
            { _usetype = value; }
        }
        public string UseTypeName
        {
            get { return _usetypeName; }

            set
            { _usetypeName = value; }
        }
        public long SubstanceId
        {
            get { return _substanceId; }

            set
            { _substanceId = value; }
        }
        public string SubstanceCode
        {
            get { return _substanceCode; }

            set
            { _substanceCode = value; }
        }
    }


}