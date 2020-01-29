using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using ODSEntities;

namespace ODSForms.Controllers
{
    public class SubstanceListController : ControllerBase
    {
        public ActionResult Index()
        {
            if (Session["TRAVELER"] == null)
                return RedirectToAction("Index", "CompanyReports");

            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == 4)
            {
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
            myModel.Substances = db.Substances.ToList();
            //If the selected substances are in the Session
            if (((Objects.Traveler)Session["TRAVELER"]).Substances.Count() <1) {
                //If not in the session we should load on it
                List<long> selectedSubstances= db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId).Select(rs=> rs.idSubstance).Distinct().ToList<long>();

                if (selectedSubstances.Count == 0) {
                    List<int> process = db.ProcessByQyt.Where(pbq => pbq.idODSReporting == myModel.ReportId).Select(pbq => pbq.id).ToList();
                    selectedSubstances = db.ReportSubstancesProcess.Where(rs => process.Contains((int)rs.idProcessByQty)).Select(rs => rs.idSubstance).Distinct().ToList<long>();
                }
                
                foreach (long substance in selectedSubstances)
                {
                    Objects.SubstanceLazy mySubstance = new Objects.SubstanceLazy();
                    mySubstance.Id = substance;
                    mySubstance.Code = myModel.Substances.Find(o => o.id == substance).code;
                    mySubstance.Virgin = myModel.Substances.Find(o => o.id == substance).virgin;

                    ((Objects.Traveler)Session["TRAVELER"]).Substances.Add(mySubstance);
                }
            }
            myModel.SelectedSubstances = ((Objects.Traveler)Session["TRAVELER"]).Substances;

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
        {
            try
            {
                //Get the previous substances
                long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                List<long> previousSubstances = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId).Select(o => o.idSubstance).Distinct().ToList();
                previousSubstances.Sort();
                //Get the new list of substances
                List<long> actualSubstances = new List<long>();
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
                actualSubstances.Sort();

                //Remove previous substances that are no longer selected
                List<ReportSubstances> reportSubstancesToDelete = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && (previousSubstances.Contains(rs.idSubstance) && !actualSubstances.Contains(rs.idSubstance))).ToList();
                db.ReportSubstances.RemoveRange(reportSubstancesToDelete);

                //Add new substances to the reportsubstances collection
                foreach (int substanceId in actualSubstances)
                {
                    if (previousSubstances.Any(previousSubstanceId => previousSubstanceId == substanceId))
                        continue;

                    ReportSubstances reportSubstance = new ReportSubstances();
                    //reportSubstance.
                }


                List<long> notInTheNew = previousSubstances.Where(p => !actualSubstances.Any(p2 => p2 == p)).ToList();
                foreach (int rolId in notInTheNew)
                {
                    //Remove all records of this rol for the tables (sections)
                    List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && rs.idSubstance == rolId).ToList();
                    if (records != null) db.ReportSubstances.RemoveRange(records);
                }
                storeInDB();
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
                    return Content(Url.Action("Index", "Table" + numTable));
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
