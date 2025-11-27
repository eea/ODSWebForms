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
            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;
            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == ODSForms.Objects.Constants.cteSubmitted)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen14).First().id; //PageId = Constants.cteScreen14;
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);

            var myModel = new Models.Table14Model();
            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode= ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName= ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
            myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            myModel.Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances;
            var comments = db.ODSReporting.Where(rs => rs.idODSReporting == myModel.ReportId).FirstOrDefault().Table14Comments;
            myModel.Comments = comments == null ? string.Empty : comments.ToString();           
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
            List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.col).ToList();

            Dictionary<string, string> rowsByDestructionTech = new Dictionary<string, string>();
            //We create a key using the combination for each row (useType) and colunm (substance)
            foreach (ReportSubstances record in records) {
                Objects.Table14Row row = new Objects.Table14Row();
                row.Id = record.idQty;
                row.Code = record.destructionCode.Value;
                row.Desc = record.DestructionTechs.desc;
                row.Comment = record.comment;
                row.OtherDescription = record.subject;
                row.RowCode = myModel.getHash(true);       
                //If doesn't exist in the relation of usetypes
                if (!myModel.SelectedDestruction.Any(sut => sut.Code == row.Code && sut.OtherDescription == row.OtherDescription))
                {
                    myModel.SelectedDestruction.Add(row);
                    do
                    {
                        row.RowCode = myModel.getHash(true, myModel.DataTable.Count);
                    } while (rowsByDestructionTech.ContainsValue(row.RowCode));
                    rowsByDestructionTech.Add(row.Code.ToString() + row.OtherDescription, row.RowCode);
                }
                else {
                    row.RowCode = rowsByDestructionTech[row.Code.ToString() + row.OtherDescription];
                }

                string keyBase = row.RowCode + "." + record.destructionCode + "." + record.idSubstance;

                // ByP
                string keyByP = keyBase + "_ByP";
                if (!myModel.DataTableByP.ContainsKey(keyByP))
                    myModel.DataTableByP.Add(keyByP, 0);
                myModel.DataTableByP[keyByP] = (int)record.DestructionByq.GetValueOrDefault();

                // Eq
                string keyEq = keyBase + "_Eq";
                if (!myModel.DataTableEq.ContainsKey(keyEq))
                    myModel.DataTableEq.Add(keyEq, 0);
                myModel.DataTableEq[keyEq] = (int)record.DestructionEq.GetValueOrDefault();

                // Emissions
                string keyEm = keyBase + "_emissions";
                if (!myModel.EmissionsLinkedDestruction.ContainsKey(keyEm))
                    myModel.EmissionsLinkedDestruction.Add(keyEm, 0);
                myModel.EmissionsLinkedDestruction[keyEm] = (decimal)record.Table14Emissions.GetValueOrDefault();

                // Total
                string keyTotal = keyBase + "_total";
                if (!myModel.DataTable.ContainsKey(keyTotal))
                    myModel.DataTable.Add(keyTotal, 0);

                int qty = (int)record.quantity.GetValueOrDefault();
                int byP = (int)record.DestructionByq.GetValueOrDefault();
                int eq = (int)record.DestructionEq.GetValueOrDefault();
                int emis = (int)Math.Ceiling(record.Table14Emissions.GetValueOrDefault());

                bool qtyInvalid = qty == -1;
                bool byOrEqValid = (byP != -1 || eq != -1);

                myModel.DataTable[keyTotal] = (qtyInvalid && byOrEqValid) ? byP + eq + emis : qty;

                if (!myModel.TotalRow.ContainsKey(record.idSubstance))
                {
                    myModel.TotalRow.Add(record.idSubstance, 0);
                }
                //Add to the total of the susbtance
                myModel.TotalRow[record.idSubstance] += (int)record.quantity.GetValueOrDefault() != -1 ? (int)record.quantity.GetValueOrDefault() : 0;
                /*if((int)record.DestructionEq.GetValueOrDefault() == -1 && (int)record.DestructionByq.GetValueOrDefault() == -1 && (int)record.quantity.GetValueOrDefault() != -1)*/
                //myModel.TotalRow[record.idSubstance] += (int)record.Table14Emissions.GetValueOrDefault() != -1 ? (int)record.Table14Emissions.GetValueOrDefault() : 0;
                if (myModel.TotalRow[record.idSubstance] < 0)
                {
                    myModel.TotalRow[record.idSubstance] = 0;
                }

            }

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
            {
            try
            {
                PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen14).First().id;
                //Get the previous usetype for this secction
                long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && rs.idSection == PageId).OrderBy(rs => rs.destructionCode).ToList();
                db.ReportSubstances.RemoveRange(records);
                //Get the usetypes selected
                List<ReportSubstances> newSubstances = new List<ReportSubstances>();
                Dictionary<string, int> order = new Dictionary<string, int>();
                int i = 0;
              
                db.ODSReporting.Find(reportId).Table14Comments = pForm["txtDestructionComments14"];
                foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
                {
                    string sKey = key.Substring(key.IndexOf(".") + 1).Contains("_") ? key.Substring(key.IndexOf(".") + 1).Split('_')[0] : key.Substring(key.IndexOf(".") + 1);
                    string code = key.Replace("val_", "").Replace("." + sKey, "");
                    int destructionCode = int.Parse(sKey.Replace("val_", "").Split('.')[0]);
                    int substance = int.Parse(sKey.Replace("val_", "").Split('.')[1]);

                    if (!order.ContainsKey(code))
                    {
                        order.Add(code, i);
                        i++;
                    }

                    ODSEntities.ReportSubstances mySubstance = new ODSEntities.ReportSubstances();
                    mySubstance.idODSReporting = reportId;
                    mySubstance.idSection = PageId; //To know in which section we should store
                    mySubstance.useType = 3;
                    mySubstance.idSubstance = substance;
                    mySubstance.destructionCode = destructionCode;
                    mySubstance.subject = (destructionCode == Constants.cteDestructionOther) ? pForm["hdnOD_" + code.Replace("_total", "") + "." + destructionCode].ToString() : "";
                    mySubstance.col = order[code];                   

                    if (string.IsNullOrEmpty(pForm[key.Replace("val_", "").Replace("_total", "_ByP")]))
                    {
                        ViewBag.EmptyQty = true;
                        mySubstance.DestructionByq = -1;
                    }
                    else
                    {
                        mySubstance.DestructionByq = Convert.ToDecimal(pForm[key.Replace("val_", "").Replace("_total", "_ByP")].ToString(System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture);
                    }

                    if (string.IsNullOrEmpty(pForm[key.Replace("val_", "").Replace("_total", "_Eq")]))
                    {
                        ViewBag.EmptyQty = true;
                        mySubstance.DestructionEq = -1;
                    }
                    else
                    {
                        mySubstance.DestructionEq = Convert.ToDecimal(pForm[key.Replace("val_", "").Replace("_total", "_Eq")].ToString(System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture);
                    }

                    if (string.IsNullOrEmpty(pForm[key.Replace("val_", "").Replace("_total", "_emissions")]))
                    {
                        ViewBag.EmptyQty = true;
                        mySubstance.Table14Emissions = -1;
                    }
                    else
                    {
                        mySubstance.Table14Emissions = Convert.ToDecimal(pForm[key.Replace("val_", "").Replace("_total", "_emissions")].ToString(System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture);
                    }

                    if (string.IsNullOrEmpty(pForm[key]))
                    {
                        if (mySubstance.DestructionByq != -1 || mySubstance.DestructionEq != -1) {
                            int aux_ByP = mySubstance.DestructionByq != -1 ? (int)mySubstance.DestructionByq : 0;
                            int aux_Eq = mySubstance.DestructionEq != -1 ? (int)mySubstance.DestructionEq : 0;
                            int aux_emissions = mySubstance.Table14Emissions != -1 ? (int)mySubstance.Table14Emissions : 0;
                            mySubstance.quantity = 0;
                        }
                        else {
                            ViewBag.EmptyQty = true;
                            mySubstance.quantity = -1;
                        }
                    }
                    else
                    {
                        mySubstance.quantity = Convert.ToDecimal(pForm[key].ToString(System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture);
                    }
                    newSubstances.Add(mySubstance);
                }
                db.ReportSubstances.AddRange(newSubstances);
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
                PageId = Constants.cteScreen14;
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
                    int page = PageId - 2;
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
