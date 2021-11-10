using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ODSEntities;
using System.Configuration;
using ODSForms.Objects;
using System.Collections.Generic;

namespace ODSForms.Controllers
{
    public class CompanyReportsController : ControllerBase
    {
        public ActionResult Index() 
        {
            Log.info("Companyreports:Index Starting");
            PageId = db.ReportSections.Where(rs => rs.num == Constants.cteReportList).First().id;//PageId = Objects.Constants.cteReportList;
           
            //Check for parameters language, envelope, obligation, schema, companyId
            //For the screen
            Models.CompanyReports myModel = new Models.CompanyReports();
            
            // if (Session["TRAVELER"] != null) Session.Remove("TRAVELER");
            int companyid = ((Traveler)Session["TRAVELER"]).CompanyId;

            //((Traveler)Session["TRAVELER"]).resetReport();
            //TODO remove this
            //myModel.Company = db.Companies.Find(Int32.Parse(ConfigurationManager.AppSettings["COMPANY"]));
            try
            {
                myModel.Company = db.Companies.Find(companyid);
            }
            catch (Exception ex) {
                //ERROR!
            }
            List<ODSReporting> reports = db.ODSReporting.Where(r => r.company == myModel.Company.id).ToList();
            myModel.Reports = new List<CompanyReportRow>();
            CompanyReportRow reportRow = null;
            foreach (ODSReporting report in reports)
            {
                reportRow = new CompanyReportRow();
                reportRow.Report = report;
                if (db.Validation.Where(v => v.idODSReporting == report.idODSReporting).Count() != 0) {
                    var validation = db.Validation.Where(v => v.idODSReporting == report.idODSReporting).ToList().Last();
                    reportRow.BlockerCount = db.ValidationMessages.Where(vm => vm.idValidation == validation.id && vm.errorlevel == "BLOCKER").Count();
                    reportRow.WarningCount = db.ValidationMessages.Where(vm => vm.idValidation == validation.id && vm.errorlevel == "WARNING").Count();
                }
                myModel.Reports.Add(reportRow);
            }
            Log.info("Companyreports:Index Returning the html");
            return View(myModel);
        }
    }
}
