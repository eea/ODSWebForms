using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class ConstantsQA
    {

        public const string countOk = @"<span style=""background-color: green;font-size: 0.8em;color: white;padding-left: 9px;padding-right: 9px;text-align: center"">OK</span><span><b>1. Blocking errors:</b> No potential errors have been found.</span>";
        public const string blockerCount = @"<span style=""background-color: red;font-size: 0.8em;color: white;padding-left: 9px;padding-right: 9px;text-align: center""> {count} </span><span><b>1. Blocking errors:</b> The quality check found important inconsistencies and/or errors in the reported data which need to be fixed.</ span >";

    }
}