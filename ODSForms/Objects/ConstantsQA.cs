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

        public const string blockerdesc = @"<p>
                                                <span style=""color: red; display: block"">Your delivery did not pass some important checks.In the following sections you will find more information on these errors.</span>
                                                <span style=""color: red; font-weight: bold; display: block"">It is necessary that you correct the blocking errors found by changing your questionnaire before finalizing the delivery!</span>
                                            </p>";

        public const string countOkWarning = @"<span style=""background-color: green;font-size: 0.8em;color: white;padding-left: 9px;padding-right: 9px;text-align: center"">OK</span><span><b>2. Potential errors:</b> No potential errors have been found.</span>";
        public const string warningcount = @"<span style=""background-color: orange;font-size: 0.8em;color: white;padding-left: 9px;padding-right: 9px;text-align: center""> {count} </span><span><b>2. Potential errors</b> The quality check found some issues that may need to be followed-up with your company at a later stage. You don't have to change your data at present.</span>";

        public const string reportID = @"{reportid}";
        public const string companyName = @"{companyname}";

        public const string contactInfo = @"<tr>
                                                <td>Contact Person</td>
                                                <td>{person}</td>
                                            </tr>
                                            <tr>
                                                <td>Phone Number</td>
                                                <td>{telephone}</td>
                                            </tr>
                                            <tr>
                                                <td>Fax Number</td>
                                                <td>{faxNumber}</td>
                                            </tr>
                                            <tr>
                                                <td>Email Address</td>
                                                <td>{contactEmail}</td>
                                            </tr>";

        public const string submissionDate = @"{dateofsubmission}";


        //substances
        public const string substancesstart = @"<tr>";
        public const string substancescodevirgin = @"<td> {recordCode} (virgin) </td>";
        public const string substancescodenonvirgin = @"<td> {recordCode} (non - virgin) </td>";
        public const string substancesfinish = @"</tr>";


        //errorTableBody
        //errorTable11        
        public const string errorTableBody1 = @"<table id=""dataTable"" border=""1"" style=""width:100%"">
                                            <thead>
                                                <tr>
                                                    <th style=""text-align:center"" colspan=""6"">{groupKey}</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <tr>
                                                    <td style=""font-weight:bold;width: 13%"">Substance</td>
                                                    <td style=""font-weight:bold;width: 12%"">Use type</td>
                                                    <td style=""font-weight:bold;width: 12%"">Quantity</td>
                                                    <td style=""font-weight:bold;width: 11%"">Error code</td>
                                                    <td style=""font-weight:bold;width: 50%"">Error message</td>
                                                </tr>";

        public const string errorTableBody2 = @"<tr>
                                                    <td>{row2Substance}</td>
                                                    <td>{row2UseType}</td>";
        public const string errorTableBody3If = @"<td style=""color: #FF0000""> {row2Quantity} ({row2CorrectQuantity})</td>
                                                <td>
                                                    {row2ErrCode} (Blocker)
                                                </td>";
        public const string errorTableBody3Else = @"<td style=""color: #FFA500""> {row2Quantity} ({row2CorrectQuantity})</td>
                                                <td>
                                                    {row2ErrCode} (Warning)
                                                </td>";
        public const string errorTableBody3Message = @"<td>{row2Message}</td>
                                                       </tr>";
        public const string errorTableBody4 = @"</tbody>
                                                </table>
                                                <br />";

        //errorTable12
        public const string errorTableBody5 = @"<br /><table id=""dataTable"" border=""1"" style=""width:100%"">
                                                <thead>
                                                    <tr>
                                                        <th style = ""text-align:center"" colspan=""6"">
                                                            12. Feedstock and process agent use within the reporting undertaking
                                                        </th>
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
        public const string errorTableBody6TotalQA1 = @"<table id=""dataTable"" border=""1"" style=""width:100%"">
                                                        <thead>
                                                            <tr>
                                                                <th style = ""text-align:center"" colspan=""6"">{groupKey}</th>
                                                            </tr>
                                                        </thead>
                                                        <tbody>
                                                            <tr>
                                                                <td style=""width: 34%""></td>";
        public const string errorTableBody6TotalQA2 = @"<td>{row2Substance}</td>";
        public const string errorTableBody6TotalQA3 = @"</tr>
                                                        <tr>
                                                            <td>Total quantity available: Table3 (total) + Table6 (total) + Table7 (total) + Table8 (at 1 Jan total)</td>";
        public const string errorTableBody6TotalQA4 = @"<td>{row2Quantity}</td>";
        public const string errorTableBody6TotalQA5 = @"</tr>
                                                        <tr>
                                                            <td>Total Sales / Use / Destruction: Table10 + Table11 + Table12 + Table13 + Table14 + Table8 (at 31 Dec total)</td>";
        public const string errorTableBody6TotalQA6 = @"<td>{row2CorrectQuantity}</td>";
        public const string errorTableBody6TotalQA7 = @"</tr>
                                                        <tr>
                                                            <td>Check sum (Total Available - Total Sales/Use/Destruction)</td>";
        public const string errorTableBody6TotalQA8If = @"<td style=""color: #FF0000""> {a} </td>";
        public const string errorTableBody6TotalQA8Else = @"<td style=""color: #FFA500""> {a} </td>";
        public const string errorTableBody6TotalQA9 = @"</tr>
                                                        <tr>
                                                            <td style=""font-weight: bold"" colspan=""100"">Comment</td>
                                                        </tr>
                                                        <tr>
                                                            <td colspan = ""100"">{modelComment}</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                                <br />";
        public const string errorTableBody6TotalQA10 = @"<p style=""font-size:24px"">Reporting without errors</p>";

        //////////////new///////////////
        public const string errorTableBody2New = @"<tr>
                                                    <td>{row2Substance}</td>
                                                    <td>{row2UseType}</td>";
        public const string errorTableBody2NewBlocker = @"<td style=""color: #FF0000"">{row2Quantity} ({row2CorrectQuantity})</td>";
        public const string errorTableBody2NewWarning = @"<td style=""color: #FFA500"">{row2Quantity} ({row2CorrectQuantity})</td>";
        public const string errorTableBody3IfNew = @"<td>{row2ErrCode} (Blocker)</td>";
        public const string errorTableBody3ElseNew = @"<td>{row2ErrCode} (Warning)</td>";

    }
}