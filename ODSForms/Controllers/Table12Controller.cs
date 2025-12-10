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
  
            long reportId = ((Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == reportId).status == ODSForms.Objects.Constants.cteSubmitted)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            //PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen12).First().id;
            PageId = db.ReportSections.Where(rs => rs.num/10 == Constants.cteScreen12).First().id;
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

            myModel.Comments = db.ODSReporting.Find(myModel.ReportId).PauFdstcomments;

            Dictionary<int, string> typeList = new Dictionary<int, string>{{ 4, "Make-up" },{ 5, "Emission" }};

            List<long> idSubstancesInReport = db.SubstancesInReport.Where(x => x.reportId == reportId).OrderBy(x => x.col).Select(x => x.substanceId).ToList();

            //get all the processes for this report 
            //myModel.ProcessByQyts = db.ProcessByQyt.Where(pbq => pbq.idODSReporting == reportId).ToList();
            
            myModel.ProcessByQyts = db.ProcessByQyt.Where(pbq => pbq.idODSReporting == reportId).ToList();
            foreach (ProcessByQyt process in myModel.ProcessByQyts)
            {
                //Get the process. Each process has 2 sections, each section has 2 values per substance
                string rowCode = process.id.ToString() + "." + process.idProcessCode.ToString();

                List<ReportSubstancesProcess> records = db.ReportSubstancesProcess.Where(x => x.idProcessByQty == process.id).OrderBy(rsp => new { rsp.idSection, rsp.idSubstance }).ToList();
                foreach (ReportSubstancesProcess record in records)
                {
                    
                    myModel.DataTable.Add(rowCode + "." + record.idSection.ToString() + "." + record.idSubstance , (record.quantity!=null && record.quantity !=-1) ? ((int)record.quantity.GetValueOrDefault()).ToString():"");
                    //myModel.DataTableEstimated.Add(rowCode + "." + record.idSection.ToString() + "." + record.idSubstance, (record.estimatedQuantity != null && record.quantity != -1) ? ((int)record.estimatedQuantity.GetValueOrDefault()).ToString():"");

                    if (!myModel.TotalRow.ContainsKey(record.idSection.ToString() + "." + record.idSubstance))
                    {
                        myModel.TotalRow.Add(record.idSection.ToString() + "." + record.idSubstance, 0);
                    }

                    //Add to the total of the susbtance
                    if (record.quantity != null && record.quantity != -1)
                    {
                        myModel.TotalRow[record.idSection.ToString() + "." + record.idSubstance] += (int)record.quantity.GetValueOrDefault();
                    }

                    if (myModel.TotalRow[record.idSection.ToString() + "." + record.idSubstance] < 0)
                    {
                        myModel.TotalRow[record.idSection.ToString() + "." + record.idSubstance] = 0;
                    }
                }

                foreach (ReportSubstancesProcess record in records)
                {
                    if (!myModel.TotalRowPerProcess.ContainsKey(record.idProcessByQty.ToString() + "." + record.idSubstance.ToString()))
                    {
                        myModel.TotalRowPerProcess.Add(record.idProcessByQty.ToString() + "." + record.idSubstance.ToString(), 0);
                    }

                    //Add to the total of the process by susbtance (Make up + Emissions per substance and process)
                    if (record.quantity != null && record.quantity != -1)
                    {
                        myModel.TotalRowPerProcess[record.idProcessByQty.ToString() + "." + record.idSubstance.ToString()] += (int)record.quantity.GetValueOrDefault();
                    }

                    if (myModel.TotalRowPerProcess[record.idProcessByQty.ToString() + "." + record.idSubstance.ToString()] < 0)
                    {
                        myModel.TotalRowPerProcess[record.idProcessByQty.ToString() + "." + record.idSubstance.ToString()] = 0;
                    }
                }

            }

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
        {
            try
            {
                PageId = db.ReportSections.Where(rs => rs.num/10 == Constants.cteScreen12).First().id;

                //Get the previous usetype for this secction
                long reportId = ((Traveler)Session["TRAVELER"]).ReportId;
                db.ODSReporting.Find(reportId).PauFdstcomments = pForm["txtPauFsdtComments"];

                List<ProcessByQyt> records = db.ProcessByQyt.Where(rs => rs.idODSReporting == reportId).ToList();
                db.ProcessByQyt.RemoveRange(records); //we propose to delete all of then and create them from the new list
                storeInDB();
                //Get the usetypes selected
                foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
                {
                    //val_@row.idProcessCode.ToString().4.@substance.Id.ToString()
                    //valE_@row.idProcessCode.ToString().4.@substance.Id.ToString()
                    string rowCode = key.Replace("val_", "").Split('.')[0]; //unique id
                    int idProcess = int.Parse(key.Replace("val_", "").Split('.')[1]);
                    int idSection = int.Parse(key.Replace("val_", "").Split('.')[2]);
                    int idSubstance = int.Parse(key.Replace("val_", "").Split('.')[3]);
                    string comment = pForm["hdn_" + rowCode + "." + idProcess.ToString()];
                    List<ProcessByQyt> process = null;

                    if (idProcess == Constants.cteProcessOther)
                    {
                        process = db.ProcessByQyt.Where(pbq => pbq.idProcessCode == idProcess && pbq.idODSReporting == reportId && pbq.comment == comment).ToList();
                    }
                    else {
                        process = db.ProcessByQyt.Where(pbq => pbq.idProcessCode == idProcess && pbq.idODSReporting == reportId).ToList();
                    }
                    
                    ProcessByQyt newProcess = new ProcessByQyt();
                    //check if process has been stored previously. If not, create & save it
                    if (process == null || process.Count == 0)
                    {
                        newProcess.idODSReporting = reportId;
                        newProcess.idProcessCode = idProcess;
                        newProcess.code = db.Process.Find(idProcess).code;
                        newProcess.comment = pForm["hdn_" + rowCode+ "." + idProcess.ToString()];
                        newProcess.containment = pForm["hdnC_" + rowCode  + "." + idProcess.ToString()];
                        newProcess.alternatives = pForm["hdnA_" + rowCode + "." + idProcess.ToString()];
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
                        idSubstance = idSubstance
                    };
                    if (pForm[key] != "")
                    {
                        newSubstance.quantity = decimal.Parse(pForm[key]);
                    }
                    /*if (pForm[key.Replace("val_", "valE_")] != "")
                    {
                        newSubstance.estimatedQuantity = decimal.Parse(pForm[key.Replace("val_", "valE_")]);
                    }*/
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
