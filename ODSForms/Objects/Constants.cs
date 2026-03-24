using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public static class Constants
    {
        //Company
        public const int cteConfirmed = 2;
        public const int cteIncomplete = 3;
        public const int cteSubmitted = 4;

        //Roles
        public const int cteProducer = 1;
        public const int cteImporter = 2;
        public const int cteExporter = 3;
        public const int cteDestroyer = 4;
        public const int cteProcessUserAgent = 5;
        public const int cteFeedstocker = 6;
        public const int cteNILer = 7;

        //screens and webforms 
        public const int cteReportList = 0;
        public const int cteReportInfo = 1;
        public const int cteSubstances = 2;
        public const int cteScreen3 = 3;
        public const int cteScreen4 = 4;
        public const int cteScreen5 = 5;
        public const int cteScreen6 = 6;
        public const int cteScreen7 = 7;
        public const int cteScreen8 = 8;
        public const int cteScreen9 = 9;
        public const int cteScreen10 = 10;
        public const int cteScreen11 = 11;
        public const int cteScreen12 = 12;
        public const int cteScreen13 = 13;
        public const int cteScreen14 = 14;
        public const int cteScreenFinish = 15;
        public const int ctelockedScreen = 16;
        public const int cteNIL = 17;

        public const string stocksStart = "01-01";
        public const string stocksEnd = "12-31";

        public const int cteCreationMode = 0;
        public const int cteEditionMode = 1;

        public const int cteUseTypeOther = 15;
        public const int cteProcessOther = 79;
        public const int cteDestructionOther = 12;

        public static Dictionary<int, string> cteCustomProcedures = new Dictionary<int, string> { { -1, "" }, { 0, "Free circulation" }, { 1, "Re-export" }, { 2, "Re-import" }, { 3, "Transit" }, { 4, "Inward processing" } };
        public static Dictionary<int, string> cteCustomProcedures2025onwards = new Dictionary<int, string> { { -1, "" }, { 0, "Free circulation" }, { 1, "Transit" }, { 2, "Inward processing" }, { 3, "warehousing" }, { 4, "free zones" }, { 5, "temporary admission" }, { 6, "End-use" } };
        public static Dictionary<int, string> cteCustomProceduresTable11 = new Dictionary<int, string> { { -1, "" }, { 0, "Permanent export" }, { 1, "Re-export" } };
        public static Dictionary<int, string> cteCustomProceduresTable112025onwards = new Dictionary<int, string> { { -1, "" }, { 0, "Permanent Export / Temporary export / Re-export / Transit (exit)" } }; 

        public const int cteUseTypeLabUse = 11; //Table 6 and Table 10
        public const int cteUseTypeLabUseInEU = 12; //Table 3
        public const int cteUseTypeLabUseOutsideEU = 13; //Table 3
        public const int cteUseTypeLaboratoryUses = 14; //Table 7 and Table 11
        public const string cteUseTypeLabUseText = "lab use"; //Table 6 and Table 10
        public const string cteUseTypeLabUseInEUText = "lab use in EU"; //Table 3
        public const string cteUseTypeLabUseOutsideEUText = "lab use outside EU"; //Table 3
        public const string cteUseTypeEmissions = "emissions linked to production"; //Table 3 emissions
        public const string cteUseTypeLaboratoryUsesText = "laboratory uses"; //Table 7 and Table 11
        public const string cteNewCompCustomProcedure = "Permanent Export / Temporary export / Re-export / Transit (exit)";

        public const int cteNumSectionForTable8 = 8;


        //For the ProducerStocks, the codes of the for feedstock use in EU, and feedstock use outside EU
        //Those literals came from the old app
        public const int ctePSFeedstockEU = 32;
        public const int ctePSFeedstockNotEU = 33;
        public const int ctePSDestruction = 3;
        public static List<int> arrPSSuseType = ConfigurationManager.AppSettings["PSUSETYPE"].ToString().Split(',').Select(Int32.Parse).ToList(); 
        //For the TolatStocks, the codes of the for feedstock use in EU, and feedstock use outside EU
        //Those literals come from the old app
        public static List<int> arrTSuseType = ConfigurationManager.AppSettings["TSUSETYPE"].ToString().Split(',').Select(Int32.Parse).ToList();


        public const string cteMakeUp = "4";
        public const string cteEmmisions = "5";

        public const string schemaODSReporting = "http://dd.eionet.europa.eu/schemas/ods-2025/ODSReport.xsd"; 
        public const string schemaODSNIL = "http://dd.eionet.europa.eu/schemas/bdr/NILReporting.xsd"; 

    }
}