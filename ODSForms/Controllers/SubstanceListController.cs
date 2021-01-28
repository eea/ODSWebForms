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
    public class SubstanceListController : ControllerBase
    {
        public ActionResult Index()
        {
            if (Session["TRAVELER"] == null)
            {
                Log.error("SubstanceListController, No session");
                return RedirectToAction("Index", "CompanyReports");

            }
                

            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == 4)
            {
                Log.info("SubstanceListController, To LockedScreen");
                return RedirectToAction("Index", "LockedScreen");
            }

            var myModel = new Models.SubstanceList();
            //Load the basic data
            myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            //Get substances list
            Log.info("SubstanceListController, getting substances list");
            myModel.Substances = db.Substances.OrderBy(rs => rs.tabOrder).ThenBy(rs => rs.id).ToList();
            //If the selected substances are in the Session

            if (((Objects.Traveler)Session["TRAVELER"]).Substances.Count() <1) {
                Log.info("SubstanceListController, no substances in session, check the table");
                //If not in the session we should load on it
                List<long> selectedSubstances= db.SubstancesInReport.Where(rs => rs.reportId == myModel.ReportId).OrderBy(rs=>rs.col).Select(rs=> rs.substanceId).ToList<long>();

                if (selectedSubstances.Count == 0) {
                    Log.info("SubstanceListController, no substances in table");
                    List<int> process = db.ProcessByQyt.Where(pbq => pbq.idODSReporting == myModel.ReportId).Select(pbq => pbq.id).ToList();
                    selectedSubstances = db.ReportSubstancesProcess.Where(rs => process.Contains((int)rs.idProcessByQty)).Select(rs => rs.idSubstance).Distinct().ToList<long>();
                }
                Log.info("SubstanceListController, create the selected substances list");
                foreach (long substance in selectedSubstances)
                {
                    Objects.SubstanceLazy mySubstance = new Objects.SubstanceLazy();
                    mySubstance.Id = substance;
                    mySubstance.Code = myModel.Substances.Find(o => o.id == substance).code;
                    mySubstance.Virgin = myModel.Substances.Find(o => o.id == substance).virgin;

                    ((Objects.Traveler)Session["TRAVELER"]).Substances.Add(mySubstance);
                }
            }
            Log.info("SubstanceListController, attach list to the model");
            myModel.SelectedSubstances = ((Objects.Traveler)Session["TRAVELER"]).Substances;
            Log.info("SubstanceListController, out");
            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
        {
            try
            {
                //Get the previous substances
                long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                List<long> previousSubstances = db.SubstancesInReport.Where(rs => rs.reportId == reportId).OrderBy(rs => rs.col).Select(rs => rs.substanceId).ToList<long>();
                //previousSubstances.Sort();
                //Get the new list of substances
                List<long> actualSubstances = new List<long>();

                if (pForm.AllKeys.Where(ak => ak.Contains("hdn_")).Count() == 0)
                {
                    ((Objects.Traveler)Session["TRAVELER"]).Substances.Clear();
                }

                if (pForm.AllKeys.Where(ak => ak.Contains("hdn_")).Count() > 0)
                {
                    ((Objects.Traveler)Session["TRAVELER"]).Substances.Clear();
                    foreach (var checkbox in pForm.AllKeys.Where(ak => ak.Contains("hdn_")))
                    {
                        //Store the substances in the Traveler (Sesion)
                        Substances substance = db.Substances.Find(long.Parse(pForm[checkbox]));
                        Objects.SubstanceLazy substanceLazy = new Objects.SubstanceLazy();
                        substanceLazy.Id = substance.id;
                        substanceLazy.Code = substance.code;
                        substanceLazy.Virgin = substance.virgin;
                        ((Objects.Traveler)Session["TRAVELER"]).Substances.Add(substanceLazy);
                        actualSubstances.Add(substanceLazy.Id);
                    }
                }
                //actualSubstances.Sort();

                //Remove previous substances that are no longer selected
                List<SubstancesInReport> ListOfSubatancesInReport = db.SubstancesInReport.Where(rs => rs.reportId == reportId && (previousSubstances.Contains(rs.substanceId) && !actualSubstances.Contains(rs.substanceId))).ToList();
                List<ReportSubstances> SubstancesToDelete = new List<ReportSubstances>();
                List<ReportSubstancesProcess> ProcessByQtyToDelete = new List<ReportSubstancesProcess>();
                foreach (SubstancesInReport SubstanceAndReport in ListOfSubatancesInReport) {
                    if (db.ReportSubstances.Any(x => x.idSubstance == SubstanceAndReport.substanceId && x.idODSReporting == SubstanceAndReport.reportId))
                    {
                        List<ReportSubstances> agregate = db.ReportSubstances.Where(x => x.idSubstance == SubstanceAndReport.substanceId && x.idODSReporting == SubstanceAndReport.reportId).ToList();
                        SubstancesToDelete.AddRange(agregate);
                    }
                    if (db.ReportSubstancesProcess.Any(x => x.idSubstance == SubstanceAndReport.substanceId && x.ProcessByQyt.idODSReporting == SubstanceAndReport.reportId)) { 
                        List<ReportSubstancesProcess> agregatePBQ = db.ReportSubstancesProcess.Where(x=> x.idSubstance == SubstanceAndReport.substanceId && x.ProcessByQyt.idODSReporting == SubstanceAndReport.reportId).ToList();
                        ProcessByQtyToDelete.AddRange(agregatePBQ);
                    }
                }
                if (SubstancesToDelete != null)
                {
                    db.ReportSubstances.RemoveRange(SubstancesToDelete);
                    storeInDB();
                }
                if (ProcessByQtyToDelete != null)
                {
                    db.ReportSubstancesProcess.RemoveRange(ProcessByQtyToDelete);
                    storeInDB();
                }
                if (ListOfSubatancesInReport != null)
                {
                    db.SubstancesInReport.RemoveRange(ListOfSubatancesInReport);
                    storeInDB();
                }
                
                //Add new substances to the reportsubstances collection
                foreach (int substanceId in actualSubstances)
                {
                    if (previousSubstances.Any(previousSubstanceId => previousSubstanceId == substanceId))
                    {
                        continue;
                    }
                    ReportSubstances reportSubstance = new ReportSubstances();
                    SubstancesInReport Substances = new SubstancesInReport();
                    Substances.reportId = reportId;
                    Substances.substanceId = substanceId;
                    Substances.col = actualSubstances.IndexOf(substanceId);
                    db.SubstancesInReport.Add(Substances);
                    storeInDB();
                    //db.SubstancesInReport.Add(Substances);
                    /*
                    List<myParam> parameters = new List<myParam>();
                    parameters.Add(new myParam("reportId", System.Data.SqlDbType.BigInt, reportId));
                    parameters.Add(new myParam("substanceId", System.Data.SqlDbType.Int, substanceId));
                    parameters.Add(new myParam("col", System.Data.SqlDbType.Int, actualSubstances.IndexOf(substanceId)));
                    TraditionalDB tdb = new TraditionalDB();
                    tdb.traditionalInsert("SubstancesInReport", parameters);
                    */

                }


                List<long> notInTheNew = previousSubstances.Where(p => !actualSubstances.Any(p2 => p2 == p)).ToList();
                foreach (int rolId in notInTheNew)
                {
                    //Remove all records of this rol for the tables (sections)
                    List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && rs.idSubstance == rolId).ToList();
                    if (records != null) db.ReportSubstances.RemoveRange(records);
                    storeInDB();
                }
                //storeInDB();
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
                this.StoreForm(pForm);
                return new HttpStatusCodeResult((int)HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError,ex.Message);
            }
        }

        [HttpPost]
        public ActionResult navigate(FormCollection pForm)
        {
            try
            {
                this.StoreForm(pForm);

                if (pForm["submit"].Contains("Next"))
                {
                    var numTable = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).FirstOrDefault().Key;
                    if (numTable > 0)
                    {
                        return Content(Url.Action("Index", "Table" + numTable));
                    }
                    else
                    {
                        return Content(Url.Action("Index", "CertifyCorrectness"));
                    }
                }
                else
                {
                    return Content(Url.Action("Index", "ReportInfo"));
                }
            }
            catch(Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
     }
}
