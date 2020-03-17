using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Controllers
{
    public class Table5Controller : ControllerBase
    {
        public ActionResult Index()
        {
            
            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == ODSForms.Objects.Constants.cteSubmitted)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen5).First().id;
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);
            ViewBag.EmptyQty = false;

            var myModel = new Models.Table5Model();
            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode= ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName= ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
            myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            myModel.Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances;

            myModel.UseTypes = db.UseTypes.Where(ut => ut.reclaim == true).ToList();

            //Get all the records for this table (idSection)
            List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();
            //We create a key using the combination for each row (useType) and colunm (substance)
            foreach (ReportSubstances record in records) {
                Objects.UsesLazy row = new Objects.UsesLazy();
                row.Id = record.idQty;
                row.UseType = record.useType;
                row.Name = record.UseTypes.usetype;
                row.OtherDescription = record.subject;
                //If doesn't exist in the relation of usetypes add row
                if(!myModel.SelectedUseTypes.Any(sut=>sut.UseType == row.UseType)){
                    myModel.SelectedUseTypes.Add(row);
                }
                //Value
                myModel.DataTable.Add(record.useType.ToString() + "." + record.idSubstance.ToString(), (int)record.quantity.GetValueOrDefault());
                //Total
                if (!myModel.TotalRow.ContainsKey(record.idSubstance)) {
                    myModel.TotalRow.Add(record.idSubstance, 0);
                }
                //Add to the total of the susbtance
                if (record.quantity != null && record.quantity != -1)
                {
                    myModel.TotalRow[record.idSubstance] += (int)record.quantity.GetValueOrDefault();
                }
                if (myModel.TotalRow[record.idSubstance] < 0)
                {
                    myModel.TotalRow[record.idSubstance] = 0;
                }
            }
            if (myModel.SelectedUseTypes.Count == 0) {
                foreach (UseTypes record in myModel.UseTypes)
                {
                    Objects.UsesLazy row = new Objects.UsesLazy();
                    row.UseType = record.id;
                    row.Name = record.usetype;
                    myModel.SelectedUseTypes.Add(row);
                }
            }

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
        {
            try
            {

                PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen5).First().id;
                //Get the previous usetype for this secction
                long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();

                foreach (ReportSubstances substance in records)
                {
                    //Why?
                    //Maybe the useType has been delete or maybe the quantity changed. In order to no search firts the deleted, then the changes
                    //we propose to delete all of then and create them from the new list
                    db.ReportSubstances.Remove(substance);
                }

                ViewBag.EmptyQty = false;
                //Get the usetypes selected
                foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
                {
                    int useType = int.Parse(key.Replace("val_", "").Split('.')[0]);
                    int substance = int.Parse(key.Replace("val_", "").Split('.')[1]);
                    ODSEntities.ReportSubstances mySubstance = new ODSEntities.ReportSubstances();
                    mySubstance.idODSReporting = reportId;
                    mySubstance.idSection = PageId; //To know in which section we should store
                    mySubstance.idSubstance = substance;
                    mySubstance.useType = useType;
                    mySubstance.subject = ((useType == Constants.cteUseTypeOther) ? pForm["hdn_" + useType].ToString() : "");
                    if (pForm[key].ToString() == "") { 

                        ViewBag.EmptyQty = true;
                        mySubstance.quantity = -1;
                    }
                    else
                    {
                        mySubstance.quantity = decimal.Parse(pForm[key].ToString());
                        db.ReportSubstances.Add(mySubstance);
                    }
                }
                storeInDB();

                PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen5).First().id;
                ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);
                ViewBag.EmptyQty = false;

                var myModel = new Models.Table5Model();
                myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
                myModel.CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
                myModel.CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
                myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
                myModel.Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances;

                myModel.UseTypes = db.UseTypes.Where(ut => ut.reclaim == true).ToList();

                //Get all the records for this table (idSection)
                records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();
                //We create a key using the combination for each row (useType) and colunm (substance)
                foreach (ReportSubstances record in records)
                {
                    Objects.UsesLazy row = new Objects.UsesLazy();
                    row.Id = record.idQty;
                    row.UseType = record.useType;
                    row.Name = record.UseTypes.usetype;
                    row.OtherDescription = record.subject;
                    //If doesn't exist in the relation of usetypes add row
                    if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType))
                    {
                        myModel.SelectedUseTypes.Add(row);
                    }
                    //Value
                    myModel.DataTable.Add(record.useType.ToString() + "." + record.idSubstance.ToString(), record.quantity.GetValueOrDefault());
                    //Total
                    if (!myModel.TotalRow.ContainsKey(record.idSubstance))
                    {
                        myModel.TotalRow.Add(record.idSubstance, 0);
                    }
                    myModel.TotalRow[record.idSubstance] += record.quantity.GetValueOrDefault();
                }
                if (myModel.SelectedUseTypes.Count == 0)
                {
                    foreach (UseTypes record in myModel.UseTypes)
                    {
                        Objects.UsesLazy row = new Objects.UsesLazy();
                        row.UseType = record.id;
                        row.Name = record.usetype;
                        myModel.SelectedUseTypes.Add(row);
                    }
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
                this.StoreForm(pForm);

                return new HttpStatusCodeResult((int)HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        public ActionResult navigate(FormCollection pForm)
        {
            try
            {
                this.StoreForm(pForm);

                if (pForm["submit"].Contains("Next"))
                {
                    if (ViewBag.EmptyQty)
                        return Content(Url.Action("Index", "Table5"));
                    else
                        return Content(Url.Action("Index", "Table6"));
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    if (ViewBag.EmptyQty)
                        return Content(Url.Action("Index", "Table5"));
                    else
                        return Content(Url.Action("Index", "Table4"));
                }
                else
                {
                    return Content(Url.Action("Index", "RunQA"));
                }

                /*if (pForm["submit"].Contains("Next"))
                {
                    if (ViewBag.EmptyQty)
                        return View("Index", myModel);
                    else
                        return RedirectToAction("Index", "Table6");
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    if (ViewBag.EmptyQty)
                        return View("Index", myModel);
                    else
                        return RedirectToAction("Index", "Table4");
                }
                else if (pForm["submit"].Contains("Run QA"))
                {
                    return RedirectToAction("Index", "RunQA");
                }
                else
                {
                    return RedirectToAction("Index");
                }*/
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
