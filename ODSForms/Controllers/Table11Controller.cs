using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Controllers
{
    public class Table11Controller : ControllerBase
    {
        public ActionResult Index()
        {
            if (Session["TRAVELER"] == null)
                return RedirectToAction("Index", "CompanyReports");

            PageId = Constants.cteScreen11;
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
            myModel.Countries.AddRange(db.Countries.ToList());

            myModel.UseTypes = db.UseTypes.Where(ut => ut.production == true).ToList();

            //Get all the records for this table (idSection)
            List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();
            //We create a key using the combination for each row (useType) and colunm (substance)
            foreach (ReportSubstances record in records) {
                Objects.Table11Row row = new Objects.Table11Row();
                row.Id = record.idQty;
                row.UseType = record.useType;
                row.Name = record.UseTypes.usetype;
                row.OtherDescription = record.subject;
                row.Country = (int)record.country;
                row.CountryDesc = record.Countries.name;

                //If doesn't exist in the relation of usetypes
                if (!myModel.SelectedUseTypes.Any(sut=>sut.UseType == row.UseType)){
                    myModel.SelectedUseTypes.Add(row);
                }
                
                //TODO erase
                myModel.DataTable.Add(record.useType.ToString() + "." + record.idSubstance.ToString(),record.quantity.GetValueOrDefault());
                if (!myModel.TotalRow.ContainsKey(record.idSubstance)) {
                    myModel.TotalRow.Add(record.idSubstance, 0);
                }
                myModel.TotalRow[record.idSubstance] += record.quantity.GetValueOrDefault();
            }

            return View(myModel);
        }

        public ActionResult navigate(FormCollection pForm)
        {
            PageId = Constants.cteScreen11;
            //Get the previous usetype for this secction
            long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();

            foreach (ReportSubstances substance in records) {
                //Why?
                //Maybe the useType has been delete or maybe the quantity changed. In order to no search firts the deleted, then the changes
                //we propose to delete all of then and create them from the new list
                db.ReportSubstances.Remove(substance);
            }

            //Get the usetypes selected
            foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_"))) {
                int useType = int.Parse(key.Replace("val_", "").Split('.')[0]);
                int substance = int.Parse(key.Replace("val_", "").Split('.')[1]);
                ODSEntities.ReportSubstances mySubstance =  new ODSEntities.ReportSubstances();
                mySubstance.idODSReporting = reportId;
                mySubstance.idSection = PageId; //To know in which section we should store
                mySubstance.idSubstance = substance;
                mySubstance.useType = useType;
                mySubstance.subject = ((useType==Constants.cteUseTypeOther)? pForm["hdn_"+ useType].ToString():"");
                mySubstance.country = int.Parse(pForm["hdnCountry_" + useType]);
                if (string.IsNullOrEmpty(pForm[key].ToString()))
                {
                    ViewBag.EmptyQty = true;
                    mySubstance.quantity = null;
                }
                else
                {
                    mySubstance.quantity = decimal.Parse(pForm[key].ToString());
                }
                db.ReportSubstances.Add(mySubstance);
            }
            storeInDB();

            //Goto...
            try
            {
                if (pForm["submit"].Contains("Next"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(11);
                    return RedirectToAction("Index", "Table" + tables[numTable + 1]);
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(11);
                    if (numTable > 0)
                        return RedirectToAction("Index", "Table" + tables[numTable - 1]);
                    else
                        return RedirectToAction("Index", "SubstanceList"); //Just in case that previos page is the substances page
                }
                else if (pForm["submit"].Contains("Run QA"))
                {
                    return RedirectToAction("Index", "RunQA");
                }
                else
                    return RedirectToAction("Index");
            }
            catch
            {
                return RedirectToAction("Index");
            }


        }


    }
}
