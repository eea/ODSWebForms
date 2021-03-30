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
    public class Table3Controller : ControllerBase
    {
        public ActionResult Index()
        {
            long id = ((Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == ODSForms.Objects.Constants.cteSubmitted)
            {
                return RedirectToAction("Index", "LockedScreen");
            }
            else
            {
                ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);
                PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen3).First().id; //PageId = Constants.cteScreen3;

                var myModel = new Models.Table3Model
                {
                    CompanyId = ((Traveler)Session["TRAVELER"]).CompanyId,
                    CompanyCode = ((Traveler)Session["TRAVELER"]).CompanyCode,
                    CompanyName = ((Traveler)Session["TRAVELER"]).CompanyName,
                    ReportId = ((Traveler)Session["TRAVELER"]).ReportId,
                    Year = ((Traveler)Session["TRAVELER"]).ReportYear,
                    Substances = ((Traveler)Session["TRAVELER"]).Substances,
                    // Tab list to Producer profile actor_type = actor_Producer
                    // Eventually in TAB3 but must be done in List_Substances before entering here
                    // List whose 2nd value is 1: indicates the visible tabs
                    UseTypes = db.UseTypes.Where(ut => ut.production == true).ToList()
                };

                //Get all the records for this table (idSection)
                List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.col).ToList();

                //We create a key using the combination for each row (useType) and colunm (substance)
                ViewBag.EmptyQty = false;
                Dictionary<string, string> rowsByUseType = new Dictionary<string, string>();

                foreach (ReportSubstances record in records)
                {
                    Table3Row row = new Table3Row
                    {
                        Id = record.idQty,
                        UseType = record.useType,
                        Name = record.UseTypes.usetype,
                        OtherDescription = record.subject
                    };
                    do
                    {
                        row.RowCode = myModel.getHash(true, myModel.DataTable.Count);
                    } while (rowsByUseType.ContainsValue(row.RowCode));


                    //If doesn't exist in the relation of usetypes. In addition we will check if the combination of the UseType, Substance, and Other Description exists.
                    //The goal is add it, it doesn't matter if the use type is repeated
                    if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType && sut.OtherDescription == row.OtherDescription))
                    {
                        myModel.SelectedUseTypes.Add(row);
                        rowsByUseType.Add(record.useType.ToString() + row.OtherDescription, row.RowCode);
                    }
                    else
                    {
                        row.RowCode = rowsByUseType[record.useType.ToString() + row.OtherDescription];
                    }

                    myModel.DataTable.Add(record.useType.ToString() + "." + record.idSubstance.ToString() + "." + row.RowCode, (int)record.quantity.GetValueOrDefault());

                    if (!myModel.TotalRow.ContainsKey(record.idSubstance.ToString()))
                    {
                        myModel.TotalRow.Add(record.idSubstance.ToString(), 0);
                    }

                    //Add to the total of the susbtance
                    if (record.quantity != null && record.quantity != -1 && record.useType != 4) //the usetype "emissions during production" has id=4
                    {
                        myModel.TotalRow[record.idSubstance.ToString()] += (int)record.quantity.GetValueOrDefault();
                    }

                    if (myModel.TotalRow[record.idSubstance.ToString()] < 0)
                    {
                        myModel.TotalRow[record.idSubstance.ToString()] = 0;
                    }
                }

                return View(myModel);
            } 
        }

        public void StoreForm(FormCollection pForm)
        {
            try
            {
                PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen3).First().id;

                //Get the previous usetype for this secction
                long reportId = ((Traveler)Session["TRAVELER"]).ReportId;

                List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();

                foreach (ReportSubstances substance in records)
                {
                    //Why?
                    //Maybe the useType has been delete or maybe the quantity changed. In order to no search firts the deleted, then the changes
                    //we propose to delete all of then and create them from the new list
                    db.ReportSubstances.Remove(substance);
                }

                ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);
                PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen3).First().id;
                ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);

                var myModel = new Models.Table3Model
                {
                    CompanyId = ((Traveler)Session["TRAVELER"]).CompanyId,
                    CompanyCode = ((Traveler)Session["TRAVELER"]).CompanyCode,
                    CompanyName = ((Traveler)Session["TRAVELER"]).CompanyName,
                    ReportId = ((Traveler)Session["TRAVELER"]).ReportId,
                    Year = ((Traveler)Session["TRAVELER"]).ReportYear,
                    Substances = ((Traveler)Session["TRAVELER"]).Substances
                };

                // Tab list to Producer profile actor_type = actor_Producer
                // Eventually in TAB3 but must be done in List_Substances before entering here
                // List whose 2nd value is 1: indicates the visible tabs
                ViewBag.EmptyQty = false;
                Dictionary<string, string> rowsByUseType = new Dictionary<string, string>();

                //Get the usetypes selected
                Dictionary<string, int> order = new Dictionary<string, int>();
                int i = 0;
                foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
                {
                    int useType = int.Parse(key.Replace("val_", "").Split('.')[0]);
                    int substance = int.Parse(key.Replace("val_", "").Split('.')[1]);
                    string rowCode = key.Replace("val_", "").Split('.')[2];
                    if (!order.ContainsKey(rowCode)){
                        order.Add(rowCode, i);
                        i++;
                    }
                    var virgin = myModel.Substances.Select(x => x).Where(x => x.Id == substance).Select(x => x.Virgin).FirstOrDefault();

                    ReportSubstances mySubstance = new ReportSubstances
                    {
                        idODSReporting = reportId,
                        idSection = PageId, //To know in which section we should store
                        idSubstance = substance,
                        useType = useType,
                        subject = ((useType == Constants.cteUseTypeOther) ? pForm["hdn_" + useType + "." + rowCode].ToString() : ""),
                        col = order[rowCode]
                    };

                    if (string.IsNullOrEmpty(pForm[key].ToString()))
                    {
                        mySubstance.quantity = -1;
                    }
                    else
                    { 
                        mySubstance.quantity = decimal.Parse(pForm[key].ToString());
                    }

                    db.ReportSubstances.Add(mySubstance);
                }
                storeInDB();

                myModel.UseTypes = db.UseTypes.Where(ut => ut.production == true).ToList();
                records = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();

                //Get all the records for this table (idSection)
                records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();

                //We create a key using the combination for each row (useType) and column (substance)
                foreach (ReportSubstances record in records)
                {
                    Table3Row row = new Table3Row
                    {
                        Id = record.idQty,
                        UseType = record.useType,
                        Name = record.UseTypes.usetype,
                        OtherDescription = record.subject,
                        RowCode = myModel.getHash(true)
                    };

                    //If doesn't exist in the relation of usetypes. In addition we will check if the combination of the UseType, Substance, and Other Description exists.
                    //The goal is add it, it doesn't matter if the use type is repeated
                    if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType && sut.OtherDescription == row.OtherDescription))
                    {
                        myModel.SelectedUseTypes.Add(row);
                        rowsByUseType.Add(record.useType.ToString() + row.OtherDescription, row.RowCode);
                    }
                    else
                    {
                        row.RowCode = rowsByUseType[record.useType.ToString() + row.OtherDescription];
                    }

                    myModel.DataTable.Add(record.useType.ToString() + "." + record.idSubstance.ToString() + "." + row.RowCode, (int)record.quantity.GetValueOrDefault());

                    if (!myModel.TotalRow.ContainsKey(record.idSubstance.ToString()))
                    {
                        myModel.TotalRow.Add(record.idSubstance.ToString(), 0);
                    }

                    if (record.useType != 4) //the usetype "emissions during production" has id=4
                    { 
                        myModel.TotalRow[record.idSubstance.ToString()] += (int)record.quantity.GetValueOrDefault();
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
                StoreForm(pForm);

                return new HttpStatusCodeResult((int)HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        public ActionResult Navigate(FormCollection pForm)
        {
            try
            {
                StoreForm(pForm);

                if (pForm["submit"].Contains("Next"))
                {
                    return Content(Url.Action("Index", "Table4"));
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    return Content(Url.Action("Index", "SubstanceList"));
                }
                else
                {
                    return Content(Url.Action("Index", "RunQA"));
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }


    }
}
