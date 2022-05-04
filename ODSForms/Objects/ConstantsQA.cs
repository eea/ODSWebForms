using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public class ConstantsQA
    {

        public const string countOk = @"<span style='background-color:green;font-size: 0.8em;color: white;padding-left: 9px;padding-right: 9px;text-align:center'>OK</span><span><b>1. Blocking errors:</b> No potential errors have been found.</span>";
        public const string blockerCount = @"<span style=""background-color:red;font-size: 0.8em;color: white;padding-left: 9px;padding-right: 9px;text-align:center'> {count} </span><span><b>1. Blocking errors:</b> The quality check found important inconsistencies and/or errors in the reported data which need to be fixed.</span>";

        public const string blockerdesc = @"<p><span style='color: red;display: block'>Your delivery did not pass some important checks.In the following sections you will find more information on these errors.</span><span style='color: red;font-weight: bold;'>It is necessary that you correct the blocking errors found by changing your questionnaire before finalizing the delivery!</span></p>";
        public const string blockerdescString = "Your delivery did not pass some important checks.In the following sections you will find more information on these errors.\nIt is necessary that you correct the blocking errors found by changing your questionnaire before finalizing the delivery!";
        public const string countOkWarning = @"<span style='background-color:green;font-size: 0.8em;color: white;padding-left: 9px;padding-right: 9px;text-align: center'>OK</span><span><b>2. Potential errors:</b> No potential errors have been found.</span>";
        public const string warningcount = @"<span style='background-color:orange;font-size: 0.8em;color: white;padding-left: 9px;padding-right: 9px;text-align: center' class='spanMessage'> {count} </span><span><b>2. Potential errors</b> The quality check found some issues that may need to be followed-up with your company at a later stage. You don't have to change your data at present.</span>";

        public const string reportID = @"{reportid}";
        public const string companyName = @"{companyname}";

        public const string contactInfo = @"<tr><td>Contact Person</td><td>{person}</td></tr><tr><td>Phone Number</td><td>{telephone}</td></tr><tr><td>Fax Number</td><td>{faxNumber}</td></tr><tr><td>Email Address</td><td>{contactEmail}</td></tr>";

        public const string submissionDate = @"{dateofsubmission}";


        //substances
        public const string substancesstart = @"<tr>";
        public const string substancescodevirgin = @"<td> {recordCode} (virgin) </td>";
        public const string substancescodenonvirgin = @"<td> {recordCode} (non - virgin) </td>";
        public const string substancesfinish = @"</tr>";

        public const string substanceLine = @"<tr><td>{recordCode}</td></tr>";

        //errorTableBody
        //errorTable11        
        public const string errorTableBody1 = @"<table id='dataTable' border='1' style=""width:100%"">
                                            <thead><tr><th style='text-align:center' colspan='5'>{groupKey}</th></thead>
                                            <tbody><tr>
                                                    <td style=""font-weight:bold;width: 13%"">Substance</td>
                                                    <td style=""font-weight:bold;width: 12%"">Use type</td>
                                                    <td style=""font-weight:bold;width: 12%"">Quantity</td>
                                                    <td style=""font-weight:bold;width: 11%"">Error code</td>
                                                    <td style=""font-weight:bold;width: 50%"">Error message</td></tr>";

        public const string errorTableBody2 = @"<tr><td>{row2Substance}</td><td>{row2UseType}</td>";
        public const string errorTableBody3If = @"<td style=""color: #FF0000""> {row2Quantity} ({row2CorrectQuantity})</td><td>{row2ErrCode} (Blocker)</td>";
        public const string errorTableBody3Else = @"<td style=""color: #FFA500""> {row2Quantity} ({row2CorrectQuantity})</td><td>{row2ErrCode} (Warning) </td>";

        public const string errorCorrectQuantity = @"<td style=""color: #{Color}"">{row2Quantity}</td>";

        public const string errorTableBody3Message = @"<td>{row2Message}</td></tr>";
        public const string errorTableBody4 = @"</tbody></table><br/>";

        //errorTable12
        public const string errorTableBody5 = @"<br/><table id=""dataTable"" border=""1"" style=""width:100%"">
                                                <thead><tr>
                                                        <th style ='text-align:center' colspan='5'>12. Feedstock and process agent use within the reporting undertaking</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <tr>
                                                        <td style=""font-weight:bold;width: 13%"">Substance</td>
                                                        <td style=""font-weight:bold;width: 28%"">Process</td>
                                                        <td style=""font-weight:bold;width: 12%"">Quantity</td>
                                                        <td style=""font-weight:bold;width: 12%"">Error code</td>
                                                        <td style=""font-weight:bold;width: 35%"">Error message</td>
                                                    </tr>";

        //errorTable15:
        public const string errorTableBody6TotalQA1 = @"<table id=""dataTable"" style='width:100%'>
                                                        <thead><tr><th style ='text-align:center' colspan='{colspanTH}'>{groupKey}</th></tr></thead><tbody>
<tr><td style=""width: 34%""></td>";
        public const string errorTableBody6TotalQA2 = @"<td>{row2Substance}</td>";
        public const string errorTableBody6TotalQA3 = @"</tr><tr><td>Total quantity available: Table3 (total) + Table6 (total) + Table7 (total) + Table8 (at 1 Jan total)</td>";
        public const string errorTableBody6TotalQA4 = @"<td>{row2Quantity}</td>";
        public const string errorTableBody6TotalQA5 = @"</tr><tr><td>Total Sales / Use / Destruction: Table10 + Table11 + Table12 + Table13 + Table14 + Table8 (at 31 Dec total)</td>";
        public const string errorTableBody6TotalQA6 = @"<td>{row2CorrectQuantity}</td>";
        public const string errorTableBody6TotalQA7 = @"</tr><tr><td>Check sum (Total Available - Total Sales/Use/Destruction)</td>";
        public const string errorTableBody6TotalQA8If = @"<td style=""color: #FF0000""> {a} </td>";
        public const string errorTableBody6TotalQA8Else = @"<td style=""color: #FFA500""> {a} </td>";

        public const string tdQuantity = @"<td style='color: #{color};'> {a} </td>";

        public const string errorTableBody6TotalQA9 = @"</tr></tbody></table>";
        public const string commentsSection = @"<table id='dataTable' border='1' style='width:100%'><thead><tr><td style='font-weight:bold'>Comments</td></tr><tr><td>{modelComment}</td></tr></tbody></table>";
        public const string errorTableBody6TotalQA10 = @"<p style=""font-size:24px"">Reporting without errors</p>";

        public const string separator = @"<hr style='border-color:transparent;'/>";
        public const string tr = @"<tr>";
        public const string trFin = @"</tr>";
        public const string blocker = @"Blocker";
        public const string blockerColor = @"FF0000";
        public const string warning = @"Warning";
        public const string warningColor = @"FFA500";
        public const string tdErrorCode = @"<td>{row2ErrCode}</td>";
        public const string tdQuantityFail = @"<td style=""color: #{Color}"">{row2Quantity} ({row2CorrectQuantity})</td>";

        //////////////new///////////////
        public const string errorTableBody2New = @"<tr><td>{row2Substance}</td><td>{row2UseType}</td>";
        public const string errorTableBody2NewBlocker = @"<td style=""color: #FF0000"">{row2Quantity} ({row2CorrectQuantity})</td>";
        public const string errorTableBody2NewWarning = @"<td style=""color: #FFA500"">{row2Quantity} ({row2CorrectQuantity})</td>";
        public const string errorTableBody3IfNew = @"<td>{row2ErrCode} (Blocker)</td>";
        public const string errorTableBody3ElseNew = @"<td>{row2ErrCode} (Warning)</td>";

        /// <summary>
        /// New pattern
        /// </summary>

        public const string cteErrorsPart1="<span class='red block'>Your delivery did not pass some important checks. In the following sections you will find more information on these errors.</span>";
        public const string cteErrorsPart2="<span class='red-bold block'>It is necessary that you correct the blocking errors found by changing your questionnaire before finalizing the delivery!</span>";
        public const string cteOK = "OK";
        public const string cteNoBlocks = "<span style='font-weight:bold;'>Blocking errors:</span> <span class='okCount'>OK</span>. <span>No blocking errors have been found.</span>";
        public const string cteNoBlocksString = "Blocking errors: No blocking errors have been found.";
        public const string cteNoWarnings = "<span style='font-weight:bold;'>Potential errors: </span><span class='okCount'>OK</span>. <span>No potential errors have been found.</span>";
        public const string cteNoWarningsString = "Potential errors: No potential errors have been found.";
        public const string cteBlockFounds = "<span style='font-weight:bold;'>Blocking errors (<span class='blockerCount'>{BlockerCount}</span>):</span> <span>The quality check found important inconsistencies and/or errors in the reported data which need to be fixed.</span>";
        public const string cteBlockFoundsString = "Blocking errors: The quality check found important inconsistencies and/or errors in the reported data which need to be fixed.";
        public const string cteWarningsFounds = "<span style='font-weight:bold;'>Potential errors (<span class='warningCount'>{WarningCount}</span>):</span> <span>The quality check found some issues that may need to be followed-up with your company at a later stage. You don't have to change your data at present.</span>";
        public const string cteWarningsFoundsString = "Potential errors: The quality check found some issues that may need to be followed-up with your company at a later stage. You don't have to change your data at present.";
        public const string cteSeparator = "<hr style='border-color:transparent;'/>";
        public const string cteTable = "<table id='dataTable' border='1' style='width:100%;margin-top:10px;'>";
        public const string cteHeadGroupKey = "<thead><tr><th style='text-align:center;font-weight:bold;' colspan='{Cols}'>{groupKey}</th></tr></thead>";
        public const string cteHeadSubstances = "<thead class='thead-light'><tr><th style='text-align:center;font-weight:bold;'>2. Definition of substances</th></tr></thead>";
        public const string cteHeadReport = "<thead class='thead-light'><tr><th colspan='2' style='text-align:center;font-weight:bold;'>1. Reporting undertaking</th></tr></thead>";
        public const string cteHeadComments = "<thead class='thead-light'><tr><th style='text-align:center;font-weight:bold;'>Comments of the Finish table</th></tr></thead>";
        public const string cteTBody = "<tbody>";
        public const string cteColsT7 = "<tr style='font-weight:bold;'><td>Substance</td><td>Use type</td><td>Quantity</td><td>Source country</td><td>Customs procedure</td><td>Error code</td><td class='messageQA'>Error message</td></tr>";
        public const string cteColsT8 = "<tr style='font-weight:bold;'><td>Substance</td><td>Use type</td><td>Quantity</td><td>Error code</td><td class='messageQA'>Error message</td><td>Comments</td></tr>";
        public const string cteColsT9 = "<tr style='font-weight:bold;'><td>Substance</td><td>Use type</td><td>Quantity</td><td>Error code</td><td class='messageQA'>Error message</td></tr>";
        public const string cteColsT11 = "<tr style='font-weight:bold;'><td>Substance</td><td>Use type</td><td>Quantity</td><td>Destination Country</td><td>Customs procedure</td><td>Error code</td><td class='messageQA'>Error message</td></tr>";
        public const string cteColsT12 = "<tr style='font-weight:bold;'><td>Substance</td><td>Process</td><td>Quantity</td><td>Error code</td><td class='messageQA'>Error message</td></tr>";
        public const string cteColsCommon = "<tr style='font-weight:bold;'><td>Substance</td><td>Use type</td><td>Quantity</td><td>Error code</td><td class='messageQA'>Error message</td></tr>";
        public const string cteColsT15 = "";

        public const string cteNewlabelT12 = "12. Feedstock and process agent use within the reporting undertaking";
        public const string cteTR = "<tr>";
        public const string cteTDClassed = "<td class='{Class}'>";
        public const string cteTDSpan = "<td colspan='{Span}'>";
        public const string cteTD = "<td>";
        public const string cteTDNumeric = "<td style='padding-right:5px;text-align: right;'>";
        public const string cteTDFin = "</td>";
        public const string cteTRFin = "</tr>";
        public const string cteTBodyFin = "</tbody>";
        public const string cteTableFin = "</table>";

        public const string cteTRComments = "<tr><td colspan='{Cols}'><b>Comments: </b>{Comment}</td></tr>";
        public const string cteCabCommentsDestructionTD = "<td>Comments</td>";
        public const string cteCommentsDestructionTD = "<td colspan='{Cols}'>{Comment}</td>";


        public const string cte15CabTD = "<td class='totalQA'></td>";
        public const string cte15CabATD = "<td>Total quantities available for destruction: Table3 (unintentional by-production (to be destroyed)) + Table6 (destruction) + Table7 (destruction) + Table8 (at 01 Jan destruction)</td>";
        public const string cte15CabBTD = "<td>Total Sales (destruction) / Destruction: Table10 (destruction) + Table11 (destruction) + Table14 + Table8 (at 31 Dec destruction)</td>";
        public const string cte15CabTotalTD = "<td>Check destruction sum (Total Available for destruction – Total Sales (destruction)/Destruction)</td>";
        public const string cte15CabErrorTD = "<td>Error</td>";
        public const string cte15CabErrorMTD = "<td>Error message</td>";
        public const string cte15TRCommnets = "<td>Error message</td>";

        public const string cteT15ErrorMessage = "Is your accounting framework balanced for destruction? Quantities received, imported, produced and stocked on 1 January of the reporting year for destruction should be equal to quantities for destruction that were placed on the market, exported, destroyed and in stock at the end of the year. The accounting framework for destruction should usually be zero. However, sometimes it is not zero and certain mismatch can be accepted. ";
        public const string cteT15ErrorMessageExtend = "Please revise your destruction data or provide an explanation in the comments section in the Table 3 or Table 14 of the webform.";


        public const string cte16CabTD = "<td class='totalQA'></td>";
        public const string cte16CabATD = "<td>Total quantity available: Table3 (total) + Table6 (total) + Table7 (total) + Table8 (at 1 Jan total)</td>";
        public const string cte16CabBTD = "<td>Total Sales / Use / Destruction: Table10 + Table11 + Table12 + Table14 + Table8 (at 31 Dec total)</td>";
        public const string cte16CabTotalTD = "<td>Check sum (Total Available - Total Sales/Use/Destruction)</td>";
        public const string cte16CabErrorTD = "<td>Error</td>";
        public const string cte16CabErrorMTD = "<td>Error message</td>";
        public const string cte16TRCommnets = "<td>Error message</td>";
        public const string cteColsT16 = "";
        public const string cteT16ErrorMessage = "Is your accounting framework balanced? Quantities received, imported, produced and stocked on 1 January of the reporting year should be equal to quantities placed on the market, exported, used, destroyed and in stock at the end of the year. The accounting framework should usually be zero. However, sometimes it is not zero and such mismatch can be accepted e.g. the case of process agent users or if ODS are converted from virgin to non-virgin.";
        public const string cteT16ErrorMessageExtend = " Please provide an explanation in the comment box (on table 'finish').";


    }
}