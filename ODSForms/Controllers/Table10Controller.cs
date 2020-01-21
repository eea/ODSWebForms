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
    public class Table10Controller : ControllerBase
    {
        public ActionResult Index()
        {
            if (Session["TRAVELER"] == null)
                return RedirectToAction("Index", "CompanyReports");

            PageId = Constants.cteScreen10;
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);

            var myModel = new Models.Table10Model();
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
            myModel.Countries.AddRange(db.Countries.Where(c => c.isEUCountry).ToList());

            myModel.UseTypes = db.UseTypes.Where(ut => ut.saleEU == true).ToList();

            //Get all the records for this table (idSection)
            List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();
            //We create a key using the combination for each row (useType) and colunm (substance)
            foreach (ReportSubstances record in records) {
                Objects.UsesCompanyLazy row = new Objects.UsesCompanyLazy();
                row.Id = record.idQty;
                row.UseType = record.useType;
                row.Name = record.UseTypes.usetype;
                row.OtherDescription = record.subject;
                //Specific info in this screen
                row.CompanyId = (int)record.company;
                row.CompanyName = record.CompaniesLazy1.name;
                row.CompanyAddress = record.CompaniesLazy1.address;
                row.CompanyCountryId = (int)record.CompaniesLazy1.country;
                row.CompanyCountryCode = record.CompaniesLazy1.Countries.code;
                row.CompanyCountry = record.CompaniesLazy1.Countries.name;

                //If doesn't exist in the relation of usetypes
                if (!myModel.SelectedUseTypes.Any(sut=>sut.UseType == row.UseType)){
                    myModel.SelectedUseTypes.Add(row);
                }
                
                //TODO erase
                myModel.DataTable.Add(record.useType.ToString() + "." + record.idSubstance.ToString(), ((int)record.quantity.GetValueOrDefault()));
                if (!myModel.TotalRow.ContainsKey(record.idSubstance)) {
                    myModel.TotalRow.Add(record.idSubstance, 0);
                }
                myModel.TotalRow[record.idSubstance] += ((int)record.quantity.GetValueOrDefault());
            }

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
        {
            try
            {
                PageId = Constants.cteScreen10;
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
                    int substance = int.Parse(key.Replace("val_", "").Split('.')[1]);
                    ODSEntities.ReportSubstances mySubstance = new ODSEntities.ReportSubstances();
                    mySubstance.idODSReporting = reportId;
                    mySubstance.idSection = PageId; //To know in which section we should store
                    mySubstance.idSubstance = substance;
                    mySubstance.useType = useType;
                    mySubstance.subject = ((useType == Constants.cteUseTypeOther) ? pForm["hdn_" + useType].ToString() : "");
                    if (string.IsNullOrEmpty(pForm[key].ToString()))
                    {
                        ViewBag.EmptyQty = true;
                        mySubstance.quantity = null;
                    }
                    else
                    {
                        mySubstance.quantity = decimal.Parse(pForm[key].ToString());
                    }
                    //Store the company if doesn't exist
                    int companyId = -1;
                    string companyName = pForm["hdn_C_" + useType].ToString().Split(';')[1];
                    string companyAddress = pForm["hdn_C_" + useType].ToString().Split(';')[2];
                    int companyCountry = int.Parse(pForm["hdn_C_" + useType].ToString().Split(';')[3]);
                    //First check if it has an id
                    ODSEntities.CompaniesLazy myCompany = null;
                    if (pForm["hdn_C_" + useType].ToString().Split(';')[0] != "")
                    {
                        companyId = int.Parse(pForm["hdn_C_" + useType].ToString().Split(';')[0]);
                        myCompany = db.CompaniesLazy.Find(companyId);
                    }
                    else if (db.CompaniesLazy.Where(cl => cl.name == companyName && cl.address == companyAddress && cl.country == companyCountry).Count() > 0)
                    {
                        //If not, check if it has the same name in the same address in the same country
                        myCompany = db.CompaniesLazy.Where(cl => cl.name == companyName && cl.address == companyAddress && cl.country == companyCountry).First();
                    }
                    else
                    {
                        //If not create it
                        myCompany = new ODSEntities.CompaniesLazy();
                        //[0] is the id
                        myCompany.name = pForm["hdn_C_" + useType].ToString().Split(';')[1];
                        myCompany.address = pForm["hdn_C_" + useType].ToString().Split(';')[2];
                        myCompany.country = int.Parse(pForm["hdn_C_" + useType].ToString().Split(';')[3]);
                        db.CompaniesLazy.Add(myCompany);
                        storeInDB(); //The company must exist
                    }
                    mySubstance.company = myCompany.id;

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

                if (pForm["submit"].Contains("Next"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(10);
                    return Content(Url.Action("Index", "Table" + tables[numTable + 1]));
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(10);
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
