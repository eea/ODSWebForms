using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class Traveler
    {
        //Flow mode
        private int _flowMode = 0;

        //original querystring
        private string _originalResquest = "";

        //Data for the company
        private int _companyId = -1;
        private string _companyCode = "";
        private string _companyName = "";
        private string _oldCode = "";
        private string _companyCountryCode = "";


        //Data for the user
        private string _user = "";
        private string _pass = "";

        //Data for BDR connection
        private string _language = "";
        private string _envelope = "";
        private string _obligationUrl = "";
        private string _schemaUrl = "";
        private string _fileId = "";


        //Data for the report
        private long _reportId = -1;
        private string _reportYear = "";
        //Data for navigation
        private int previuosScreen = -1;
        private Dictionary<int, int> _screens = new Dictionary<int, int>() { {Constants.cteScreen3, 0 }, { Constants.cteScreen4, 0 } , { Constants.cteScreen5, 0 } , { Constants.cteScreen6, 0 } , { Constants.cteScreen7, 0 } , { Constants.cteScreen8, 0 } , { Constants.cteScreen9, 0 } , { Constants.cteScreen10, 0 } , { Constants.cteScreen11, 0 } , { Constants.cteScreen12, 0 } , { Constants.cteScreen13, 0 } , { Constants.cteScreenFinish, 0 }, { Constants.ctelockedScreen, 0 } };

        private List<SubstanceLazy> _substances = new List<SubstanceLazy>();

        private MemoryStream _file = new MemoryStream();

        private bool _itIsNil = false;

        public void resetReport() {
            _reportId = -1;
            _reportYear = "";
            previuosScreen = -1;
            _screens = new Dictionary<int, int>() { { Constants.cteScreen3, 0 }, { Constants.cteScreen4, 0 }, { Constants.cteScreen5, 0 }, { Constants.cteScreen6, 0 }, { Constants.cteScreen7, 0 }, { Constants.cteScreen8, 0 }, { Constants.cteScreen9, 0 }, { Constants.cteScreen10, 0 }, { Constants.cteScreen11, 0 }, { Constants.cteScreen12, 0 }, { Constants.cteScreen13, 0 }, { Constants.cteScreenFinish, 0 }, { Constants.ctelockedScreen, 0 } };
            _substances = new List<SubstanceLazy>();
        }


        public string OriginalRequest
        {
            get
            {
                return _originalResquest;
            }

            set
            {
                _originalResquest = value;
            }
        }

        #region "properties"
        public int CompanyId
        {
            get
            {
                return _companyId;
            }

            set
            {
                _companyId = value;
            }
        }

        public string CompanyCode
        {
            get
            {
                return _companyCode;
            }

            set
            {
                _companyCode = value;
            }
        }

        public string CompanyName
        {
            get
            {
                return _companyName;
            }

            set
            {
                _companyName = value;
            }
        }

        public string OldCompanyCode
        {
            get
            {
                return _oldCode;
            }

            set
            {
                _oldCode = value;
            }
        }

        public string CompanyCountryCode
        {
            get
            {
                return _companyCountryCode;
            }

            set
            {
                _companyCountryCode = value;
            }
        }

        public string Language
        {
            get
            {
                return _language;
            }

            set
            {
                _language = value;
            }
        }

        public string Envelope
        {
            get
            {
                return _envelope;
            }

            set
            {
                _envelope = value;
            }
        }

        public string FileName
        {
            get
            {
                return _fileId;
            }

            set
            {
                _fileId = value;
            }
        }

        public string ObligationUrl
        {
            get
            {
                return _obligationUrl;
            }

            set
            {
                _obligationUrl = value;
            }
        }

        public string SchemaUrl
        {
            get
            {
                return _schemaUrl;
            }

            set
            {
                _schemaUrl = value;
            }
        }

        public string User
        {
            get
            {
                return _user;
            }

            set
            {
                _user = value;
            }
        }

        public string Pass
        {
            get
            {
                return _pass;
            }

            set
            {
                _pass = value;
            }
        }

        public long ReportId
        {
            get
            {
                return _reportId;
            }

            set
            {
                _reportId = value;
            }
        }

        public string ReportYear
        {
            get
            {
                return _reportYear;
            }

            set
            {
                _reportYear = value;
            }
        }

        public int PreviuosScreen
        {
            get
            {
                return previuosScreen;
            }

            set
            {
                previuosScreen = value;
            }
        }

        public int FlowMode
        {
            get
            {
                return _flowMode;
            }

            set
            {
                _flowMode = value;
            }
        }

        public MemoryStream File
        {
            get
            {
                return _file;
            }

            set
            {
                _file = value;
            }
        }

        public Dictionary<int, int> Screens
        {
            get
            {
                return _screens;
            }

            set
            {
                _screens = value;
            }
        }

        public List<SubstanceLazy> Substances
        {
            get
            {
                return _substances;
            }

            set
            {
                _substances = value;
            }
        }

        public bool ItIsNil
        {
            get
            {
                return _itIsNil;
            }
            set
            {
                _itIsNil = value;
            }
        }
        #endregion
    }
}