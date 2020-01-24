using System;
using System.Collections.Generic;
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

        //paginas 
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
        public const int cteScreenFinish = 16;
        public const int ctelockedScreen = 17;
        public const int cteNIL = 18;



        public const int cteCreationMode = 0;
        public const int cteEditionMode = 1;

        public const int cteUseTypeOther = 15;
        public const int cteProcessOther = 79;
        public const int cteDestructionOther = 12;

        public static Dictionary<int,string> cteCustomProcedures = new Dictionary<int,string>{ { -1, "" }, { 0, "Free circulation" }, { 1, "Re-export" }, { 2, "Re-import" }, { 3, "Transit" } };
    }
}