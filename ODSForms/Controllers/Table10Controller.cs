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
            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == ODSForms.Objects.Constants.cteSubmitted)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen10).First().id;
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
            int transaction_year = int.Parse(myModel.Year);
            myModel.Countries.AddRange(db.Countries.Where(c => (c.isEUCountry_From != null && c.isEUCountry_From.Value <= transaction_year)  && (c.isEUCountry_Until == null || c.isEUCountry_Until.Value >= transaction_year)).OrderBy(c => c.name).ToList());


            myModel.UseTypes = db.UseTypes.Where(ut => ut.saleEU == true).ToList();

            //Get all the records for this table (idSection)
            List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.col).ToList();
            myModel.CompanyNames.Add(-1, "Company Names");
            var dict2 = db.CompanyNames.ToDictionary(x => x.id, x => x.Name);

            var combined =
                             myModel.CompanyNames.Union(dict2)
                                .GroupBy(kvp => kvp.Key)
                                .Select(grp => grp.First())
                                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
            myModel.CompanyNames = combined;

            Dictionary<string, string> rowsByUseType = new Dictionary<string, string>();
            //We create a key using the combination for each row (useType) and colunm (substance)
            foreach (ReportSubstances record in records) {
                Objects.Table10Row row = new Objects.Table10Row();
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
                do {
                    row.RowCode = myModel.getHash(true, myModel.DataTable.Count);
                } while (rowsByUseType.ContainsValue(row.RowCode));
                
                //Log.info("Table10 generated hascode: " + row.RowCode);

                //If doesn't exist in the relation of usetypes. In addition we will check if the combination of the UseType, Company, Country. 
                //The goal is add it, no doesn't matter if the use type is repeated
                if (!myModel.SelectedUseTypes.Any(sut=>sut.UseType == row.UseType && sut.OtherDescription == row.OtherDescription  && sut.CompanyId == row.CompanyId && sut.CompanyCountryId == row.CompanyCountryId)){
                    myModel.SelectedUseTypes.Add(row);
                    //In order to select the same row for the same  UseType, Country and Process combination, store in the dictonary
                    rowsByUseType.Add(row.UseType.ToString() + row.OtherDescription.GetHashCode() + row.CompanyId.ToString() + row.CompanyCountryId.ToString(), row.RowCode);
                }
                else
                {
                    //If the combination exists, the recover the rowcode
                    row.RowCode = rowsByUseType[row.UseType.ToString() + row.OtherDescription.GetHashCode() + row.CompanyId.ToString() + row.CompanyCountryId];

                }

                //Store the value under the proper combination (line, UseType, Substance )
                //Log.info("Table10 DataTable key: " + row.RowCode + "." + record.useType.ToString() + "." + record.idSubstance.ToString());
                if (record.useType == Constants.cteUseTypeLabUse) {
                    myModel.DataTable.Add(row.RowCode + "." + record.useType.ToString() + "." + record.idSubstance.ToString(), ((decimal)record.quantity.GetValueOrDefault()));
                }
                else {
                    myModel.DataTable.Add(row.RowCode + "." + record.useType.ToString() + "." + record.idSubstance.ToString(), ((int)record.quantity.GetValueOrDefault()));
                }

                if (!myModel.TotalRow.ContainsKey(record.idSubstance)) {
                    myModel.TotalRow.Add(record.idSubstance, 0);
                }

                //Add to the total of the susbtance
                if (record.quantity != null && record.quantity != -1)
                {
                    if (record.useType == Constants.cteUseTypeLabUse)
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
                    myModel.TotalRow[record.idSubstance] += 0;
                }
            }

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
        {
            Log.info("StoreForm start");
            try
            {
                PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen10).First().id;
                //Get the previous usetype for this secction
                long reportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
                List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == reportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();
                if (records != null && records.Count > 0) db.ReportSubstances.RemoveRange(records);

                //Get the usetypes selected
                Dictionary<string, int> order = new Dictionary<string, int>();
                int i = 0;
                Log.info("Storing the data : ");

                //Store each company in order to not travel to the db
                Dictionary<string, int> companiesUsed = new Dictionary<string, int>();
                List<ODSEntities.ReportSubstances> lstSubstances = new List<ReportSubstances>();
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
                    //Store the company if doesn't exist
                    int companyId = -1;
                    string companyName = pForm["hdnC_" + code + "." + useType].ToString().Split(';')[1];
                    string companyAddress = pForm["hdnC_" + code + "." + useType].ToString().Split(';')[2];
                    int companyCountry = int.Parse(pForm["hdnC_" + code + "." + useType].ToString().Split(';')[3]);

                    if (!companiesUsed.ContainsKey(companyName + companyAddress + companyCountry.ToString()))
                    {
                        Log.info("The company: " + companyName + " " + companyAddress + " " + companyCountry);
                        if (pForm["hdnC_" + code + "." + useType].ToString().Split(';')[0] != "")
                        {
                            companyId = int.Parse(pForm["hdnC_" + code + "." + useType].ToString().Split(';')[0]);
                            //myCompany = db.CompaniesLazy.Find(companyId);
                            //Log.info("The company was defined in the DB, option 1 " + myCompany.id.ToString() + " " + companyName);
                        }
                        else if (db.CompaniesLazy.Where(cl => cl.name == companyName && cl.address == companyAddress && cl.country == companyCountry).Count() > 0)
                        {
                            //If not, check if it has the same name in the same address in the same country
                            companyId = db.CompaniesLazy.Where(cl => cl.name == companyName && cl.address == companyAddress && cl.country == companyCountry).First().id;
                            //Log.info("The company was defined in the DB, option 2 " + myCompany.id.ToString() + " " + companyName);
                        }
                        else
                        {
                            //If not create it
                            ODSEntities.CompaniesLazy myCompany = null;
                            myCompany = new ODSEntities.CompaniesLazy();
                            //[0] is the id
                            myCompany.name = pForm["hdnC_" + code + "." + useType].ToString().Split(';')[1];
                            myCompany.address = pForm["hdnC_" + code + "." + useType].ToString().Split(';')[2];
                            myCompany.country = int.Parse(pForm["hdnC_" + code + "." + useType].ToString().Split(';')[3]);
                            db.CompaniesLazy.Add(myCompany);
                            storeInDB(); //The company must exist
                            companyId = myCompany.id;
                            Log.info("The company was inserted in the DB: " + myCompany.id.ToString() + " " + myCompany.name);
                        }
                        companiesUsed.Add(companyName + companyAddress + companyCountry.ToString(), companyId);
                    }

                    mySubstance.company = companiesUsed[companyName + companyAddress + companyCountry.ToString()];
                    lstSubstances.Add(mySubstance);
                    //db.ReportSubstances.Add(mySubstance);
                }
                Log.info(" General store command for " + lstSubstances.Count.ToString() + " elements");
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
            Log.info("Save start");
            try
            {
                this.StoreForm(pForm);

                Log.info("Save end - OK");
                return new HttpStatusCodeResult((int)HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                Log.info("Save end - ERROR");
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public ActionResult navigate(FormCollection pForm)
        {
            Log.info("navigate start");
            try
            {
                this.StoreForm(pForm);

                if (pForm["submit"].Contains("Next"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(10);
                    if (tables[numTable + 1] == 15)
                        return Content(Url.Action("Index", "CertifyCorrectness"));
                    else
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
                Log.info("navigate end - ERROR");
                return new HttpStatusCodeResult((int)HttpStatusCode.InternalServerError, ex.Message);
            }
        }
    }
}
