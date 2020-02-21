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
            if (Session["TRAVELER"] == null)
                return RedirectToAction("Index", "CompanyReports");

            long id = ((Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == 4)
            {
                return RedirectToAction("Index", "LockedScreen");
            }
            else
            {
                ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);
                PageId = Constants.cteScreen3;

                var myModel = new Models.Table3Model();
                myModel.CompanyId = ((Traveler)Session["TRAVELER"]).CompanyId;
                myModel.CompanyCode = ((Traveler)Session["TRAVELER"]).CompanyCode;
                myModel.CompanyName = ((Traveler)Session["TRAVELER"]).CompanyName;
                myModel.ReportId = ((Traveler)Session["TRAVELER"]).ReportId;
                myModel.Year = ((Traveler)Session["TRAVELER"]).ReportYear;
                myModel.Substances = ((Traveler)Session["TRAVELER"]).Substances;
                // Tab list to Producer profile actor_type = actor_Producer
                // Eventually in TAB3 but must be done in List_Substances before entering here
                // List whose 2nd value is 1: indicates the visible tabs
                myModel.UseTypes = db.UseTypes.Where(ut => ut.production == true).ToList();

                //Get all the records for this table (idSection)
                List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();

                //We create a key using the combination for each row (useType) and colunm (substance)
                ViewBag.EmptyQty = false;

                var recordNumber = 0;

                foreach (ReportSubstances record in records)
                {
                    UsesLazy row = new UsesLazy
                    {
                        Id = record.idQty,
                        UseType = record.useType,
                        Name = record.UseTypes.usetype,
                        OtherDescription = record.subject
                    };

                    //If doesn't exist in the relation of usetypes and is not "Other"
                    if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType))
                    {
                        myModel.SelectedUseTypes.Add(row);
                    }
                    else if (myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType) && row.UseType == 15 && !string.IsNullOrEmpty(row.OtherDescription))
                    {
                        myModel.SelectedUseTypes.Add(row);
                    }

                    myModel.DataTable.Add(record.useType.ToString() + "." + record.idSubstance.ToString() + "." + recordNumber, (int)record.quantity.GetValueOrDefault());

                    if (!myModel.TotalRow.ContainsKey(record.idSubstance.ToString()))
                    {
                        myModel.TotalRow.Add(record.idSubstance.ToString() + "." + recordNumber, 0);
                    }

                    myModel.TotalRow[record.idSubstance.ToString() + "." + recordNumber] += (int)record.quantity.GetValueOrDefault();
                    recordNumber++;
                }

                return View(myModel);
            } 
        }

        public void StoreForm(FormCollection pForm)
        {
            try
            {
                PageId = Constants.cteScreen3;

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
                PageId = Constants.cteScreen3;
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

                //We determine how many other (id 15) registries there are on the table, so we can store every one of them
                var hdnNumbers = new List<int>();
                var hdnNumber = 0;

                foreach (string hdnKey in pForm.AllKeys.Where(ak => ak.Contains("hdn_15")))
                {
                    hdnNumbers.Add(int.Parse(hdnKey.Split('.')[1]));
                }

                var otherSubstances = new List<string>();

                foreach (string hdnKey in pForm.AllKeys.Where(ak => ak.Contains("val_15")))
                {
                    otherSubstances.Add(hdnKey);
                }

                //We store the first substance Id of the sequence, that way we know when we have stored a whole line of the table.
                int firstOtherSubstance = otherSubstances.Count > 0 ? int.Parse(otherSubstances.FirstOrDefault().Split('.')[1]) : 0;

                //Get the usetypes selected
                foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
                {
                    int useType = int.Parse(key.Replace("val_", "").Split('.')[0]);
                    int substance = int.Parse(key.Replace("val_", "").Split('.')[1]);
                    var virgin = myModel.Substances.Select(x => x).Where(x => x.Id == substance).Select(x => x.Virgin).FirstOrDefault();

                    ReportSubstances mySubstance = new ReportSubstances
                    {
                        idODSReporting = reportId,
                        idSection = PageId, //To know in which section we should store
                        idSubstance = substance,
                        useType = useType,
                        subject = (useType == Constants.cteUseTypeOther && !virgin && substance == firstOtherSubstance) ? pForm["hdn_" + useType + "." + hdnNumbers[hdnNumber]].ToString() : ""
                    };

                    //We only add the hdnNumber when we are sure that we have reached the end of the substances we have to store
                    hdnNumber = (useType == Constants.cteUseTypeOther && !virgin && substance == firstOtherSubstance) ? hdnNumber+1 : hdnNumber;

                    if (string.IsNullOrEmpty(pForm[key].ToString()))
                        mySubstance.quantity = null;
                    //error = "Campo/s de la tabla vacíos. Deben contener sus valores correspondientes.";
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

                var recordNumber = 0;

                //We create a key using the combination for each row (useType) and column (substance)
                foreach (ReportSubstances record in records)
                {
                    UsesLazy row = new UsesLazy
                    {
                        Id = record.idQty,
                        UseType = record.useType,
                        Name = record.UseTypes.usetype,
                        OtherDescription = record.subject
                    };

                    //If doesn't exist in the relation of usetypes and is not "Other"
                    if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType))
                    {
                        myModel.SelectedUseTypes.Add(row);
                    }
                    else if (myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType) && row.UseType == 15 && !string.IsNullOrEmpty(row.OtherDescription))
                    {
                        myModel.SelectedUseTypes.Add(row);
                    }

                    myModel.DataTable.Add(record.useType.ToString() + "." + record.idSubstance.ToString() + "." + recordNumber, record.quantity.GetValueOrDefault());

                    if (!myModel.TotalRow.ContainsKey(record.idSubstance.ToString()))
                    {
                        myModel.TotalRow.Add(record.idSubstance.ToString() + "." + recordNumber.ToString(), 0);
                    }

                    myModel.TotalRow[record.idSubstance.ToString() + "." + recordNumber.ToString()] += record.quantity.GetValueOrDefault();
                    recordNumber++;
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
