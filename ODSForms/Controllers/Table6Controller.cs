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
    public class Table6Controller : ControllerBase
    {

        public ActionResult Index()
        {

            long id = ((Objects.Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == ODSForms.Objects.Constants.cteSubmitted)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen6).First().id;
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);
            ViewBag.EmptyQty = false;
            var myModel = new Models.Table6Model();
            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
            myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            myModel.Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances;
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
            myModel.Countries.AddRange(db.Countries.Where(c => (c.isEUCountry_From !=null && c.isEUCountry_From.Value <= transaction_year) && (c.isEUCountry_Until == null || c.isEUCountry_Until.Value >= transaction_year)).OrderBy(c => c.name).ToList());

            myModel.UseTypes = db.UseTypes.Where(ut => ut.purchase == true && ut.usetype != "emissions during production").ToList();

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
            foreach (ReportSubstances record in records)
            {
                Objects.Table6Row row = new Objects.Table6Row();
                row.Id = record.idQty;
                row.UseType = record.useType;
                row.Name = record.UseTypes.usetype;
                row.OtherDescription = record.subject;
                //Specific info in this screen

                //Generate a new row code for each line in order to identify the each line
                //Notice thata in each iteration a new code will generate. It doesn't be real, beacuse this code identificates the row. See some lines bellow
                do
                {
                    row.RowCode = myModel.getHash(true, myModel.DataTable.Count);
                } while (rowsByUseType.ContainsValue(row.RowCode));
                
                Log.info("Table6 generated hascode: " + row.RowCode);
                row.CompanyId = (int)record.company;
                row.CompanyName = record.CompaniesLazy1.name;
                row.CompanyAddress = record.CompaniesLazy1.address;
                row.CompanyCountryId = (int)record.CompaniesLazy1.country;
                row.CompanyCountryCode = record.CompaniesLazy1.Countries.code;
                row.CompanyCountry = record.CompaniesLazy1.Countries.name;

                //If doesn't exist in the relation of usetypes
                if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType && sut.OtherDescription == row.OtherDescription && sut.CompanyId == row.CompanyId && sut.CompanyCountryCode == row.CompanyCountryCode))
                {
                    myModel.SelectedUseTypes.Add(row);
                    rowsByUseType.Add(row.UseType.ToString() + row.OtherDescription.GetHashCode() + row.CompanyId.ToString() + row.CompanyCountryCode, row.RowCode);
                }
                else
                {
                    //If the combination exists, the recover the rowcode
                    row.RowCode = rowsByUseType[row.UseType.ToString() + row.OtherDescription.GetHashCode() + row.CompanyId.ToString() + row.CompanyCountryCode];

                }

                //TODO erase
                if (record.useType == Constants.cteUseTypeLabUse) {
                    myModel.DataTable.Add(row.RowCode + "." + record.useType.ToString() + "." + record.idSubstance.ToString(), ((decimal)record.quantity.GetValueOrDefault()));
                }
                else {
                    myModel.DataTable.Add(row.RowCode + "." + record.useType.ToString() + "." + record.idSubstance.ToString(), ((int)record.quantity.GetValueOrDefault()));
                }

                if (!myModel.TotalRow.ContainsKey(record.idSubstance))
                {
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
                    myModel.TotalRow[record.idSubstance] = 0;
                }
            }

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
        {
            try
            {

                PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen6).First().id;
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
                ViewBag.EmptyQty = false;

                Dictionary<string, int> order = new Dictionary<string, int>();
                int i = 0;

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
                    mySubstance.subject = ((useType == Constants.cteUseTypeOther) ? pForm["hdnOD_" + code + "." +  useType].ToString() : "");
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
                    string companyName = pForm["hdnC_" + code + "." + useType].ToString().Split(';')[0];
                    string companyAddress = pForm["hdnC_" + code + "." + useType].ToString().Split(';')[1];
                    int companyCountry = int.Parse(pForm["hdnC_" + code + "." + useType].ToString().Split(';')[2]);
                    //First check if it has an id
                    ODSEntities.CompaniesLazy myCompany = null;
                   if (db.CompaniesLazy.Where(cl => cl.name == companyName && cl.address == companyAddress && cl.country == companyCountry).Count() > 0)
                    {
                        //If not, check if it has the same name in the same address in the same country
                        myCompany = db.CompaniesLazy.Where(cl => cl.name == companyName && cl.address == companyAddress && cl.country == companyCountry).First();
                    }
                    else
                    {
                        //If not create it
                        myCompany = new ODSEntities.CompaniesLazy();
                        //[0] is the id
                        myCompany.name = pForm["hdnC_" + code + "." + useType].ToString().Split(';')[0];
                        myCompany.address = pForm["hdnC_" + code + "." + useType].ToString().Split(';')[1];
                        myCompany.country = int.Parse(pForm["hdnC_" + code + "." + useType].ToString().Split(';')[2]);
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

        public ActionResult navigate(FormCollection pForm)
        {
            try
            {
                this.StoreForm(pForm);

                if (pForm["submit"].Contains("Next"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(6);
                    if (tables[numTable + 1] == 15)
                        return Content(Url.Action("Index", "CertifyCorrectness"));
                    else
                        return Content(Url.Action("Index", "Table" + tables[numTable + 1]));
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    var tables = ((Objects.Traveler)Session["TRAVELER"]).Screens.Where(sc => sc.Value == 1).Select(k => k.Key).OrderBy(a => a).ToList();
                    var numTable = tables.IndexOf(6);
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
