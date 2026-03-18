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
    public class Table11Controller : ControllerBase
    {
        public ActionResult Index()
        {
            
            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == ODSForms.Objects.Constants.cteSubmitted)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen11).First().id;
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);

            var myModel = new Models.Table11Model();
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

            myModel.UseTypes = db.UseTypes.Where(ut => ut.export == true).ToList();

            Dictionary<string, string> rowsByUseType = new Dictionary<string, string>();

            //Get all the records for this table (idSection)
            List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.col).ToList();
            var comments = db.ODSReporting.Where(rs => rs.idODSReporting == myModel.ReportId).FirstOrDefault().table11Comments;
            myModel.Comments = comments == null ? string.Empty : comments.ToString();
            //We create a key using the combination for each row (useType) and colunm (substance)
            foreach (ReportSubstances record in records) {
                Objects.Table11Row row = new Objects.Table11Row();
                row.Id = record.idQty;
                row.UseType = record.useType;
                row.Name = record.UseTypes.usetype;
                row.OtherDescription = record.subject;
                row.Country = (int)record.country;
                row.CountryDesc = record.Countries.name;
                
                do
                {
                    row.RowCode = myModel.getHash(true, myModel.DataTable.Count);
                } while (rowsByUseType.ContainsValue(row.RowCode));

				//custom procedure
                row.CustomProcess = record.customProcedure;
                if (year < 2025)
                {
                    row.CustomProcessCode = (Constants.cteCustomProcedures.FirstOrDefault(x => x.Value == row.CustomProcess)).Key;
                }
                else
                {
                    row.CustomProcessCode = (Constants.cteCustomProcedures2025onwards.FirstOrDefault(x => x.Value == row.CustomProcess)).Key;
                }
                //If doesn't exist in the relation of usetypes. In addition we will check if the combination of the UseType and Country. 
                //The goal is add it, no doesn't matter if the use type is repeated
                if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType && sut.OtherDescription == row.OtherDescription &&  sut.Country == row.Country && sut.CustomProcess == row.CustomProcess))
                {
                    myModel.SelectedUseTypes.Add(row);
                    rowsByUseType.Add(row.UseType.ToString() + row.OtherDescription.GetHashCode() + row.Country.ToString() + row.CustomProcess, row.RowCode);

                }
                else {
                    row.RowCode = rowsByUseType[row.UseType.ToString() + row.OtherDescription.GetHashCode() + row.Country + row.CustomProcess];
                }
                

                //TODO erase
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
                if (record.quantity != null && record.quantity != -1)
                {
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
                PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen11).First().id;
                //Get the previous usetype for this secction
                long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();
                db.ODSReporting.Find(reportId).table11Comments = pForm["txtComments11"];
                if (records != null && records.Count > 0) db.ReportSubstances.RemoveRange(records);

                //Get the usetypes selected
                Dictionary<string, int> order = new Dictionary<string, int>();
                int i = 0;
                List<ReportSubstances> lstSubstances = new List<ReportSubstances>();

                foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
                {
                    string sKey = key.Substring(key.IndexOf(".") + 1);
                    string code = key.Replace("val_", "").Replace("." + sKey, "");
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
                    mySubstance.subject = ((useType == Constants.cteUseTypeOther) ? pForm["hdnOD_" + code + "." + +useType].ToString() : "");
                    mySubstance.col = order[code];
                    mySubstance.country = int.Parse(pForm["hdnC_" + code + "." + +useType]);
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
					//custom procedure
                    mySubstance.customProcedure = pForm["hdnCP_" + code + "." + useType].ToString();
                    string cCode = pForm["hdnC_" + code + "." + useType];
                    List<Countries> mycountry = db.Countries.Where(c => c.code == cCode).ToList();
                    mySubstance.country = int.Parse(pForm["hdnC_" + code + "." + +useType]);
                    lstSubstances.Add(mySubstance);
                    
                }
                db.ReportSubstances.AddRange(lstSubstances);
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

                if (pForm["submit"].Contains("Next"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(11);
                    if (tables[numTable + 1] == 15)
                        return Content(Url.Action("Index", "CertifyCorrectness"));
                    else
                        return Content(Url.Action("Index", "Table" + tables[numTable + 1]));
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(11);
                    if (numTable > 0 && numTable != 15)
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
