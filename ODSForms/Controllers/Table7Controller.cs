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
    public class Table7Controller : ControllerBase
    {
        public ActionResult Index()
        {

            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == ODSForms.Objects.Constants.cteSubmitted)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen7).First().id;
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);

            var myModel = new Models.Table7Model();
            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode= ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName= ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
            myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            myModel.Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances;

            // Countries are in the model 
            myModel.Countries = new List<Countries>();
            myModel.Countries.Add(new Countries()
            {
                code = "",
                CompaniesLazy = null,
                id = 0,
                isEUCountry = false,
                name = "",
                ReportSubstances = null
            });
            int year = Convert.ToInt32(myModel.Year);
            myModel.Countries.AddRange(db.Countries.Where(c => !c.isEUCountry && year >= c.isCountryFrom).ToList());

            myModel.UseTypes = db.UseTypes.Where(ut => ut.import==true).ToList();

            //Get all the records for this table (idSection)
            List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.col).ToList();
            var comments = db.ODSReporting.Where(rs => rs.idODSReporting == myModel.ReportId).FirstOrDefault().table7Comments;
            myModel.Comments = comments == null ? string.Empty : comments.ToString();
            List<string> combinations = new List<string>();
            Dictionary<string, string> rowsByUseType = new Dictionary<string, string>();
            //We create a key using the combination for each row (useType) and colunm (substance)
            //In this case, the screen allows to select the same usetype. It dependes on the country and custom procedure
            foreach (ReportSubstances record in records) {
                Objects.Table7Row row = new Objects.Table7Row();
                row.Id = record.idQty;
                row.UseType = record.useType; //the common identify
                row.Name = record.UseTypes.usetype;
                row.OtherDescription = record.subject;
                //Generate a new row code for each line in order to identify the each line
                //Notice thata in each iteration a new code will generate. It doesn't be real, beacuse this code identificates the row. See some lines bellow
                do
                {
                    row.RowCode = myModel.getHash(true, myModel.DataTable.Count);
                } while (rowsByUseType.ContainsValue(row.RowCode));
                
                //specific info of this table
                row.CustomProcess = record.customProcedure;
                if (year < 2025)
                {
                    row.CustomProcessCode = (Constants.cteCustomProcedures.FirstOrDefault(x => x.Value == row.CustomProcess)).Key;
                }
                else {
                    row.CustomProcessCode = (Constants.cteCustomProcedures2025onwards.FirstOrDefault(x => x.Value == row.CustomProcess)).Key;
                }
                row.CPCountryId = (int)record.country;
                row.CPCountryCode = record.Countries.code;
                row.CPCountry = record.Countries.name;

                //If doesn't exist in the relation of usetypes. In addition we will check if the combination of the UseType, Country and Process exists in the SelectedUseTypes. 
                //The goal is add it, no doesn't matter if the use type is repeated
                if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType && sut.OtherDescription == row.OtherDescription && sut.CPCountryId == row.CPCountryId && sut.CustomProcess == row.CustomProcess))
                {
                    myModel.SelectedUseTypes.Add(row);
                    //In order to select the same row for the same  UseType, Country and Process combination, store in the dictonary
                    rowsByUseType.Add(row.UseType.ToString() + row.OtherDescription.GetHashCode() + row.CPCountryId.ToString() + row.CustomProcess, row.RowCode);
                }
                else {
                    //If the combination exists, the recover the rowcode
                    row.RowCode = rowsByUseType[row.UseType.ToString() + row.OtherDescription.GetHashCode() + row.CPCountryId.ToString() + row.CustomProcess];

                }
                
                //Store the value under the proper combination (line, UseType, Country and Process )
                if (record.useType == Constants.cteUseTypeLaboratoryUses)
                {
                    myModel.DataTable.Add(row.RowCode + "." + record.useType.ToString() + "." + record.idSubstance.ToString(), ((decimal)record.quantity.GetValueOrDefault()));
                }
                else
                {
                    myModel.DataTable.Add(row.RowCode + "." + record.useType.ToString() + "." + record.idSubstance.ToString(), ((int)record.quantity.GetValueOrDefault()));
                }

                if (!myModel.TotalRow.ContainsKey(record.idSubstance)) {
                    myModel.TotalRow.Add(record.idSubstance, 0);
                }
                //Add to the total of the susbtance
                /*List<string> customProceduresExcluded = new List<string> { "warehousing", "free zones", "temporary admission" };
                var customProcedureExcludedFound = customProceduresExcluded.FirstOrDefault(x => x == record.customProcedure);
                if (record.quantity != null && record.quantity != -1 && record.customProcedure != customProcedureExcludedFound)
                { */
                if (record.quantity != null && record.quantity != -1){
                    if (record.useType == Constants.cteUseTypeLaboratoryUses)
                    {
                        myModel.TotalRow[record.idSubstance] += ((decimal)record.quantity.GetValueOrDefault());
                    }
                    else
                    {
                        myModel.TotalRow[record.idSubstance] += ((int)record.quantity.GetValueOrDefault());
                    }
                }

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
                PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen7).First().id;
                //Get the previous usetype for this secction
                long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();
                db.ODSReporting.Find(reportId).table7Comments = pForm["txtComments7"];
                foreach (ReportSubstances substance in records)
                {
                    //Why?
                    //Maybe the useType has been delete or maybe the quantity changed. In order to no search firts the deleted, then the changes
                    //we propose to delete all of then and create them from the new list
                    db.ReportSubstances.Remove(substance);
                }

                //Get the usetypes selected
                Dictionary<string, int> order = new Dictionary<string, int>();
                int i = 0;
                foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
                {
                    string sKey = key.Substring(key.IndexOf(".") + 1);
                    string code = key.Replace("val_", "").Replace("."+sKey, "");
                    int useType = int.Parse(sKey.Split('.')[0]);
                    int substance = int.Parse(sKey.Split('.')[1]);
                    if (!order.ContainsKey(code))
                    {
                        order.Add(code, i);
                        i++;
                    }

                    ODSEntities.ReportSubstances mySubstance = new ODSEntities.ReportSubstances();
                    mySubstance.idODSReporting = reportId;
                    mySubstance.idSection = PageId; //To know in which section we should store
                    mySubstance.idSubstance = substance;
                    mySubstance.useType = useType;
                    mySubstance.subject = ((useType == Constants.cteUseTypeOther) ? pForm["hdnOD_" + code + "." + useType].ToString() : "");
                    mySubstance.col = order[code];

                    if (string.IsNullOrEmpty(pForm[key].ToString()))
                    {
                        ViewBag.EmptyQty = true;
                        mySubstance.quantity = -1;
                    }
                    else
                    {
                        if (pForm[key].Contains("e-7"))
                        {
                            var num = "";
                            if (!String.IsNullOrWhiteSpace(pForm[key]))
                            {
                                int charLocation = pForm[key].IndexOf("e", StringComparison.Ordinal);

                                if (charLocation > 0)
                                {
                                    num = pForm[key].Substring(0, charLocation);
                                }
                            }
                            var q = "0.000000" + num;
                            mySubstance.quantity = decimal.Parse(q, System.Globalization.CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            mySubstance.quantity = decimal.Parse(pForm[key].ToString(System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }
                    //mySubstance.country = Countries;
                    mySubstance.customProcedure = pForm["hdnCP_" + code + "." + useType].ToString();
                    string cCode = pForm["hdnC_" + code + "." + useType];
                    List<Countries> mycountry = db.Countries.Where(c => c.code == cCode).ToList();
                    mySubstance.country = int.Parse(pForm["hdnC_" + code + "." + useType]);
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
        public ActionResult navigate(FormCollection pForm)
        {
            try
            {
                this.StoreForm(pForm);

                //Goto...
                if (pForm["submit"].Contains("Next"))
                {
                    return Content(Url.Action("Index", "Table8"));
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    return Content(Url.Action("Index", "Table6"));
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
