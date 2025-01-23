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
    public class Table8Controller : ControllerBase
    {
        public ActionResult Index()
        {
             
            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == ODSForms.Objects.Constants.cteSubmitted)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen8).First().id;
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);

            var myModel = new Models.Table8Model();

            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode= ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName= ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
            myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            myModel.Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances;
            var modelYearForStocks = Int32.Parse(myModel.Year)-1;
            myModel.OldStocksData = db.StocksData.Where(x => x.code == myModel.CompanyCode && x.stockYear == modelYearForStocks.ToString()).ToList();
            
            myModel.UseTypes.AddRange(db.UseTypes.Where(ut => Constants.arrTSuseType.Contains(ut.id)).OrderByDescending(ut => ut.id.ToString().Length).ThenBy(ut => ut.id).ToList());

            //Get all the records for this table (idSection)
            List<ReportSubstances> recordsJan = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId && rs.stocksDate == "01-01").OrderBy(rs => rs.useType).ToList();
            List<ReportSubstances> recordsDec = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId && rs.stocksDate == "12-31").OrderBy(rs => rs.useType).ToList();
            var transportId = db.UseTypes.Where(e => e.usetype == "Emissions from transport").First().id;
            var storageId = db.UseTypes.Where(e => e.usetype == "Emissions from storage").First().id;
            List<ReportSubstances> recordsEmissions = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId && (rs.useType == storageId || rs.useType == transportId)).OrderBy(rs => rs.useType).ToList();

            //We create a key using the combination for each row (useType) and colunm (substance)
            foreach (ReportSubstances record in recordsJan) {
                Objects.UsesLazyTab8 row = new Objects.UsesLazyTab8();
                row.Id = record.idQty;
                row.UseType = record.useType;
                row.Name = record.UseTypes.usetype;
                row.OtherDescription = record.subject;
                
                //If doesn't exist in the relation of usetypes add row
                if(!myModel.SelectedUseTypes.Any(sut=>sut.UseType == row.UseType)){
                    myModel.SelectedUseTypes.Add(row);
                }
                //Value
                myModel.DataTable.Add(record.useType.ToString() + "." + record.stocksDate.ToString() + "." + record.idSubstance.ToString() ,((int)record.quantity.GetValueOrDefault()));
                myModel.DataTableCommnet.Add(record.useType.ToString() + "." + record.stocksDate.ToString() + "." + record.idSubstance.ToString(), ((record.comment!=null)? record.comment:""));
                //TotalJanuary
                if (!myModel.TotalJanuaryRow.ContainsKey(record.idSubstance)) {
                    myModel.TotalJanuaryRow.Add(record.idSubstance, 0);
                }
                //Add to the total of the susbtance
                if (record.quantity != null && record.quantity != -1)
                {
                    myModel.TotalJanuaryRow[record.idSubstance] += ((int)record.quantity.GetValueOrDefault());
                }

                
                if(myModel.TotalJanuaryRow[record.idSubstance] < 0)
                {
                    myModel.TotalJanuaryRow[record.idSubstance] = 0;
                }


            }
            foreach (ReportSubstances record in recordsDec)
            {
                Objects.UsesLazyTab8 row = new Objects.UsesLazyTab8();
                row.Id = record.idQty;
                row.UseType = record.useType;
                row.Name = record.UseTypes.usetype;
                row.OtherDescription = record.subject;
                row.Comment = record.comment;

                //If doesn't exist in the relation of usetypes add row
                //if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType))
                //{
                //    myModel.SelectedUseTypes.Add(row);
                //}
                //Value
                myModel.DataTable.Add(record.useType.ToString() + "." + record.stocksDate.ToString()+ "." + record.idSubstance.ToString() , (int)(record.quantity.GetValueOrDefault()));
                
                //TotalDecember
                if (!myModel.TotalDecemberRow.ContainsKey(record.idSubstance))
                {
                    myModel.TotalDecemberRow.Add(record.idSubstance, 0);
                }

                //Add to the total of the susbtance
                if (record.quantity != null && record.quantity != -1)
                {
                    myModel.TotalDecemberRow[record.idSubstance] += ((int)record.quantity.GetValueOrDefault());
                }
                
                if (myModel.TotalDecemberRow[record.idSubstance] < 0)
                {
                    myModel.TotalDecemberRow[record.idSubstance] = 0;
                }
               
            }

            foreach (ReportSubstances record in recordsEmissions)
            {

                var useType = db.UseTypes.Where(e => e.id == record.useType).First().usetype;
                myModel.DataTable.Add((useType == "Emissions from storage" ? "emissionsFromStorage" : "emissionsFromTransport") + "." + record.idSubstance.ToString() , (int)(record.quantity.GetValueOrDefault()));
                myModel.DataTableCommnet.Add("comment_" + (useType == "Emissions from storage" ? "emissionsFromStorage" : "emissionsFromTransport") + "." + record.idSubstance.ToString(), ((record.comment != null) ? record.comment : ""));
                /*if (record.quantity != null && record.quantity != -1)
                    myModel.TotalDecemberRow[record.idSubstance] -= ((int)record.quantity.GetValueOrDefault());*/
            }

                foreach (long key in myModel.TotalJanuaryRow.Keys)
            {

                myModel.TotalRow[key] = myModel.TotalJanuaryRow[key] - myModel.TotalDecemberRow[key];

            }
            //if (myModel.SelectedUseTypes.Count == 0) {
            //    foreach (UseTypes record in myModel.UseTypes)
            //    {
            //        Objects.UsesLazyTab8 row = new Objects.UsesLazyTab8();
            //        row.UseType = record.id;
            //        row.Name = record.usetype;
            //        myModel.SelectedUseTypes.Add(row);
            //    }
            //}

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
        {
            PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen8).First().id;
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

            //Get the usetypes selected
            foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
            {
                int useType = int.Parse(key.Replace("val_", "").Split('.')[0]);
                int substance = int.Parse(key.Replace("val_", "").Split('.')[2]);
                string stocksDate = key.Replace("val_", "").Split('.')[1];
                string comment = "";
                if (stocksDate == "12-31")
                {
                    
                    comment = null;
                }
                else
                {
                    comment = pForm[key.Replace("val_", "valC_")].ToString();
                }
                
                ODSEntities.ReportSubstances mySubstance = new ODSEntities.ReportSubstances();
                mySubstance.idODSReporting = reportId;
                mySubstance.idSection = PageId; //To know in which section we should store
                mySubstance.idSubstance = substance;
                mySubstance.useType = useType;
                mySubstance.subject = ((useType == Constants.cteUseTypeOther) ? pForm["hdn_" + useType].ToString() : "");
               // mySubstance.comment = comment;
                if (string.IsNullOrEmpty(pForm[key].ToString()))
                {
                    ViewBag.EmptyQty = true;
                    mySubstance.quantity = -1;
                }
                else
                {
                    mySubstance.quantity = decimal.Parse(pForm[key].ToString(System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture);
                }
                mySubstance.stocksDate = stocksDate;
                mySubstance.comment = comment;
                db.ReportSubstances.Add(mySubstance);
            }

            foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("emissions") && !ak.Contains("comment")))
            {

                int substance = int.Parse(key.Replace(" ", "").Split('.')[1]);
                string comment = pForm["comment_" + key].ToString();

                ODSEntities.ReportSubstances mySubstance = new ODSEntities.ReportSubstances();
                mySubstance.idODSReporting = reportId;
                mySubstance.idSection = PageId; //To know in which section we should store
                mySubstance.idSubstance = substance;
                mySubstance.useType = key.Contains("Storage") ? db.UseTypes.First(e => e.usetype == "Emissions from storage").id : db.UseTypes.First(e => e.usetype == "Emissions from transport").id;
                mySubstance.subject = "";
                if (string.IsNullOrEmpty(pForm[key].ToString()))
                {
                    ViewBag.EmptyQty = true;
                    mySubstance.quantity = -1;
                }
                else
                {
                    mySubstance.quantity = decimal.Parse(pForm[key].ToString(System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture);
                }
                mySubstance.comment = comment;
                db.ReportSubstances.Add(mySubstance);
            }

                storeInDB();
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
        public ActionResult navigate(FormCollection pForm)
        {
            try
            {
                this.StoreForm(pForm);

                if (pForm["submit"].Contains("Next"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(8);
                    return Content(Url.Action("Index", "Table" + tables[numTable + 1]));
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(8);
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
