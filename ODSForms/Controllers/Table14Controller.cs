using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Controllers
{
    public class Table14Controller : ControllerBase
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

            PageId = Constants.cteScreen14;
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);

            var myModel = new Models.Table14Model();
            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode= ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName= ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
            myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            myModel.Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances;

            myModel.Destruction = new List<DestructionTechs>();
            myModel.Destruction.Add(new DestructionTechs()
            {
                id = 0,
                code = "",
                desc = "",
                ReportSubstances = null
            });
            myModel.Destruction.AddRange(db.DestructionTechs.ToList());

            //Get all the records for this table (idSection)
            List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.destructionCode).ToList();
            //We create a key using the combination for each row (useType) and colunm (substance)
            foreach (ReportSubstances record in records) {
                Objects.DestructionLazy row = new Objects.DestructionLazy();
                row.Id = record.idQty;
                row.Code = record.destructionCode.Value;
                row.Desc = record.DestructionTechs.desc;
                //If doesn't exist in the relation of usetypes
                if(!myModel.SelectedDestruction.Any(sut=>sut.Code == row.Code)){
                    myModel.SelectedDestruction.Add(row);
                }

                //TODO erase
                if (record.quantity != null)
                {
                    myModel.DataTable.Add(record.destructionCode.ToString() + "." + record.idSubstance.ToString(), Convert.ToInt64(record.quantity.GetValueOrDefault()));
                }
                else
                {
                    myModel.DataTable.Add(record.destructionCode.ToString() + "." + record.idSubstance.ToString(), null);
                }

                if(record.comment != null)
                {
                    myModel.DataTableComment.Add(record.destructionCode.ToString() + "." + record.idSubstance.ToString(), record.comment.ToString());
                }
                else
                {
                    myModel.DataTableComment.Add(record.destructionCode.ToString() + "." + record.idSubstance.ToString(), null);
                }

                if (!myModel.TotalRow.ContainsKey(record.idSubstance)) {
                    myModel.TotalRow.Add(record.idSubstance, 0);
                }
                if(record.quantity == null) { 
                myModel.TotalRow[record.idSubstance] += null;
                }
                else{
                    myModel.TotalRow[record.idSubstance] +=  Convert.ToInt64(record.quantity.GetValueOrDefault());

                }
            }

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
            {
            try
            {
                PageId = Constants.cteScreen14;
                //Get the previous usetype for this secction
                long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && rs.idSection == PageId).OrderBy(rs => rs.destructionCode).ToList();

                foreach (ReportSubstances substance in records)
                {
                    //Why?
                    //Maybe the useType has been delete or maybe the quantity changed. In order to no search firts the deleted, then the changes
                    //we propose to delete all of then and create them from the new list
                    db.ReportSubstances.Remove(substance);
                }

                //Get the usetypes selected
                foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
                {
                    int destructionCode = int.Parse(key.Replace("val_", "").Split('.')[0]);
                    int substance = int.Parse(key.Replace("val_", "").Split('.')[1]);
                    string comment = key.Replace("val_", "").Split('.')[2].ToString();
                    ODSEntities.ReportSubstances mySubstance = new ODSEntities.ReportSubstances();
                    mySubstance.idODSReporting = reportId;
                    mySubstance.idSection = PageId; //To know in which section we should store
                    mySubstance.useType = 3;
                    mySubstance.idSubstance = substance;
                    mySubstance.destructionCode = destructionCode;
                    mySubstance.subject = (destructionCode == Constants.cteUseTypeOther) ? pForm["hdn_" + destructionCode].ToString() : "";
                    if (string.IsNullOrEmpty(pForm[key].ToString()) || key.Contains("hdn_"))
                    {
                        ViewBag.EmptyQty = true;
                        mySubstance.quantity = null;
                    }
                    else
                    {
                        mySubstance.quantity = Convert.ToDecimal(pForm[key].ToString(), CultureInfo.InvariantCulture);
                    }
                    mySubstance.comment = comment;
                    db.ReportSubstances.Add(mySubstance);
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
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public ActionResult Navigate(FormCollection pForm)
        {
            try
            {
                this.StoreForm(pForm);

                if (pForm["submit"].Contains("Next"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(14);
                    if (tables[numTable + 1] == 15) 
                        return Content(Url.Action("Index", "CertifyCorrectness"));
                    else {
                        int page = PageId + 1;
                        while (!((Objects.Traveler)Session["TRAVELER"]).Screens.ContainsKey(page) && page < 15)
                        {
                            page++;
                        }
                        return Content(Url.Action("Index", "Table" + page.ToString()));
                    }                    
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    int page = PageId - 1;
                    while (!((Objects.Traveler)Session["TRAVELER"]).Screens.ContainsKey(page) && page > 3)
                    {
                        page--;
                    }
                    if (page == 3 && !((Objects.Traveler)Session["TRAVELER"]).Screens.ContainsKey(3))
                    {
                        return Content(Url.Action("Index", "SubstanceList")); //Just in case that previos page is the substances page
                    }
                    else
                    {
                        return Content(Url.Action("Index", "Table" + page.ToString()));
                    }
                }
                else if (pForm["submit"].Contains("Run QA"))
                {
                    return Content(Url.Action("Index", "RunQA"));
                }
                else
                {
                    return Content(Url.Action("Index"));
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
