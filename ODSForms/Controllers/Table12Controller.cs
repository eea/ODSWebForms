using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Controllers
{
    public class Table12Controller : ControllerBase
    {
        public ActionResult Index()
        {
            if (Session["TRAVELER"] == null)
                return RedirectToAction("Index", "CompanyReports");

            long id = ((Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == 4)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = Constants.cteScreen12;
            ViewBag.RoleTitle = GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);

            var myModel = new Models.Table12Model
            {
                CompanyId = ((Traveler)Session["TRAVELER"]).CompanyId,
                CompanyCode = ((Traveler)Session["TRAVELER"]).CompanyCode,
                CompanyName = ((Traveler)Session["TRAVELER"]).CompanyName,
                ReportId = ((Traveler)Session["TRAVELER"]).ReportId,
                Year = ((Traveler)Session["TRAVELER"]).ReportYear,
                Substances = ((Traveler)Session["TRAVELER"]).Substances,
                Processes = db.Process.ToList()
            };

            //get all the processes for this report 
            var list = db.ProcessByQyt.ToList();
            myModel.ProcessByQyts = list.Where(pbq => pbq.idODSReporting == ((Traveler)Session["TRAVELER"]).ReportId).ToList();

            Dictionary<int, string> typeList = new Dictionary<int, string>
            {
                { 4, "Make-up" },
                { 5, "Emission" }
            };

            foreach (ProcessByQyt process in myModel.ProcessByQyts)
            {
                //Get the process. Each process has 2 sections, each section has 2 values per substance
                List<long> idSubstancesInReport = db.SubstancesInReport.Where(x => x.reportId == id).Select(x => x.substanceId).ToList();
                List<long> idSubstancesInProcess = db.ReportSubstancesProcess.Where(x => x.ProcessByQyt.idODSReporting == id).Select(x => x.idSubstance).Distinct().ToList();

                if (idSubstancesInReport != idSubstancesInProcess)
                {
                    List<long> SubstancesIdToAggregate = idSubstancesInReport.Except(idSubstancesInProcess).ToList();

                    foreach (long substanceID in SubstancesIdToAggregate)
                    {
                        var idSubstancesInProcessToCopyParameters = db.ProcessByQyt.First(x => x.idODSReporting == id);

                        ReportSubstancesProcess NewReportSubstancesInProcess1 = new ReportSubstancesProcess
                        {
                            estimatedQuantity = null,
                            idProcessByQty = idSubstancesInProcessToCopyParameters.id,
                            idSubstance = substanceID,
                            quantity = null,
                            idSection = 4,
                            ReportSections = db.ReportSections.FirstOrDefault(x => x.id == 4),
                            Substances = db.Substances.FirstOrDefault(x => x.id == substanceID)
                        };

                        ReportSubstancesProcess NewReportSubstancesInProcess2 = new ReportSubstancesProcess
                        {
                            estimatedQuantity = null,
                            idProcessByQty = idSubstancesInProcessToCopyParameters.id,
                            idSubstance = substanceID,
                            quantity = null,
                            idSection = 5,
                            ReportSections = db.ReportSections.FirstOrDefault(x => x.id == 5),
                            Substances = db.Substances.FirstOrDefault(x => x.id == substanceID)
                        };

                        db.ReportSubstancesProcess.Add(NewReportSubstancesInProcess1);
                        db.ReportSubstancesProcess.Add(NewReportSubstancesInProcess2);
                    }
                }

                List<ReportSubstancesProcess> recordList = db.ReportSubstancesProcess.Where(rsp => rsp.idProcessByQty.Value == process.id).OrderBy(rsp => new { rsp.idSection, rsp.idSubstance }).ToList();

                foreach (ReportSubstancesProcess record in recordList)
                {
                    Table12RowBis row = new Table12RowBis
                    {
                        //Process
                        ProcessCode = process.code,
                        ProcessComment = process.comment,
                        ProcessContaiment = process.containment,
                        RowCode = myModel.getHash(true)
                    };

                    //idSection (two possibles, Makeup and Emission)
                    //Store the values quantity and estimated
                    myModel.DataTable.Add(row.ProcessCode + process.id + "." + record.idSection.ToString() + "." + record.idSubstance + "." + row.RowCode, (int)record.quantity.GetValueOrDefault());
                    myModel.DataTableEstimated.Add(row.ProcessCode + process.id + "." + record.idSection.ToString() + "." + record.idSubstance + "." + row.RowCode, (int)record.estimatedQuantity.GetValueOrDefault());

                    if (!myModel.TotalRow.ContainsKey(record.idSection.ToString() + "." + record.idSubstance + "." + row.RowCode))
                    {
                        myModel.TotalRow.Add(record.idSection.ToString() + "." + record.idSubstance + "." + row.RowCode, 0);
                    }

                    myModel.TotalRow[record.idSection.ToString() + "." + record.idSubstance + "." + row.RowCode] += (int)record.quantity.GetValueOrDefault();
                }
            }

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
        {
            try
            {
                PageId = Constants.cteScreen12;

                //Get the previous usetype for this secction
                long reportId = ((Traveler)Session["TRAVELER"]).ReportId;
                List<ProcessByQyt> records = db.ProcessByQyt.Where(rs => rs.idODSReporting == reportId).ToList();

                foreach (ProcessByQyt process in records)
                {
                    //Why?
                    //Maybe the useType has been delete or maybe the quantity changed. In order to no search firts the deleted, then the changes
                    //we propose to delete all of then and create them from the new list
                    db.ProcessByQyt.Remove(process);
                    storeInDB();
                }

                //Get the usetypes selected
                foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
                {
                    //val_@row.idProcessCode.ToString().4.@substance.Id.ToString()
                    //valE_@row.idProcessCode.ToString().4.@substance.Id.ToString()
                    int idProcess = int.Parse(key.Replace("val_", "").Split('.')[0]);
                    int idSection = int.Parse(key.Replace("val_", "").Split('.')[1]);
                    int idSubstance = int.Parse(key.Replace("val_", "").Split('.')[2]);
                    string rowCode = key.Replace("val_", "").Split('.')[3];
                    List<ProcessByQyt> process = db.ProcessByQyt.Where(pbq => pbq.idProcessCode == idProcess && pbq.idODSReporting == reportId).ToList();
                    ProcessByQyt newProcess = new ProcessByQyt();

                    //check if process has been stored previously. If not, create & save it
                    if (process == null || process.Count == 0)
                    {
                        newProcess.idODSReporting = reportId;
                        newProcess.idProcessCode = idProcess;
                        newProcess.code = db.Process.Find(idProcess).code;
                        newProcess.comment = pForm["hdn_" + idProcess.ToString() + "." + rowCode];
                        newProcess.containment = pForm["hdnC_" + idProcess.ToString() + "." + rowCode];
                        db.ProcessByQyt.Add(newProcess);
                        storeInDB();
                    }
                    else
                    {
                        newProcess = process.First();
                    }

                    ReportSubstancesProcess newSubstance = new ReportSubstancesProcess
                    {
                        idProcessByQty = newProcess.id,
                        idSection = idSection,
                        idSubstance = idSubstance,
                        quantity = (pForm[key] == "") ? (decimal?)null : decimal.Parse(pForm[key]),
                        estimatedQuantity = (pForm[key.Replace("val_", "valE_")] == "") ? (decimal?)null : decimal.Parse(pForm[key.Replace("val_", "valE_")]) //They travel in cupple
                    };

                    db.ReportSubstancesProcess.Add(newSubstance);
                    storeInDB();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        public ActionResult Save(FormCollection pForm)
        {
            try
            {
                StoreForm(pForm);

                return new HttpStatusCodeResult((int)HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public ActionResult navigate(FormCollection pForm)
        {
            try
            {
                StoreForm(pForm);

                if (pForm["submit"].Contains("Next"))
                {
                    var tables = ((Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(12);
                    if (tables[numTable + 1] == 15)
                        return Content(Url.Action("Index", "CertifyCorrectness"));
                    else
                        return Content(Url.Action("Index", "Table" + tables[numTable + 1]));
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    var tables = ((Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(12);
                    if (numTable > 0)
                        return Content(Url.Action("Index", "Table" + tables[numTable - 1]));
                    else
                        return Content(Url.Action("Index", "SubstanceList")); //Just in case that previos page is the substances page
                }
                else if (pForm["submit"].Contains("Run QA"))
                {
                    return Content(Url.Action("Index", "RunQA"));
                }
                else
                    return Content(Url.Action("Index"));
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
