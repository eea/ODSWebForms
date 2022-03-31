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
    public class Table4Controller : ControllerBase
    {

        public ActionResult Index()
        {
            long id = ((Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == ODSForms.Objects.Constants.cteSubmitted)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen4).First().id;
            ViewBag.RoleTitle = GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);
            ViewBag.EmptyQty = false;
            var myModel = new Models.Table4Model
            {
                CompanyId = ((Traveler)Session["TRAVELER"]).CompanyId,
                CompanyCode = ((Traveler)Session["TRAVELER"]).CompanyCode,
                CompanyName = ((Traveler)Session["TRAVELER"]).CompanyName,
                ReportId = ((Traveler)Session["TRAVELER"]).ReportId,
                Year = ((Traveler)Session["TRAVELER"]).ReportYear,
                Substances = ((Traveler)Session["TRAVELER"]).Substances,
                Countries = new List<Countries>
            {
                new Countries()
                {
                    code = "",
                    CompaniesLazy = null,
                    id = 0,
                    isEUCountry = false,
                    name = "",
                    ReportSubstances = null
                }
            }
            };

            int transaction_year = int.Parse(myModel.Year);
            myModel.Countries.AddRange(db.Countries.Where(c => (c.isEUCountry_From !=null  &&  c.isEUCountry_From.Value <= transaction_year) && (c.isEUCountry_Until == null || c.isEUCountry_Until.Value >= transaction_year)).OrderBy(c => c.name).ToList());
            myModel.UseTypes = db.UseTypes.Where(ut=> ut.production==true && ut.usetype != "emissions during production").ToList();

            //Get all the records for this table (idSection)
            List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.col).ToList();
            Dictionary<string, string> rowsByUseType = new Dictionary<string, string>();

            //We create a key using the combination for each row (useType) and colunm (substance)
            foreach (ReportSubstances record in records)
            {
                Table4Row row = new Table4Row
                {
                    Id = record.idQty,
                    UseType = record.useType,
                    Name = record.UseTypes.usetype,
                    OtherDescription = record.subject,
                    //Specific info in this screen
                    CompanyId = (int)record.company,
                    CompanyName = record.CompaniesLazy1.name,
                    CompanyAddress = record.CompaniesLazy1.address,
                    CompanyCountryId = (int)record.CompaniesLazy1.country,
                    CompanyCountryCode = record.CompaniesLazy1.Countries.code,
                    CompanyCountry = record.CompaniesLazy1.Countries.name
                };
                do
                {
                    row.RowCode = myModel.getHash(true, myModel.DataTable.Count);
                } while (rowsByUseType.ContainsValue(row.RowCode));

                //If doesn't exist in the relation of usetypes. In addition we will check if the combination of the UseType, Substance, and Other Description exists.
                //The goal is add it, it doesn't matter if the use type is repeated



                if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType && sut.OtherDescription == row.OtherDescription && sut.CompanyId == row.CompanyId && sut.CompanyCountryCode == row.CompanyCountryCode))
                {
                    myModel.SelectedUseTypes.Add(row);
                    rowsByUseType.Add(record.useType.ToString() + row.OtherDescription.GetHashCode() + row.CompanyId.ToString() + row.CompanyCountryCode, row.RowCode);
                }
                else
                {
                    row.RowCode = rowsByUseType[record.useType.ToString() + row.OtherDescription.GetHashCode() + row.CompanyId.ToString() + row.CompanyCountryCode];
                }

                if (record.useType == Constants.cteUseTypeLabUseInEU || record.useType == Constants.cteUseTypeLabUseOutsideEU)
                {
                    myModel.DataTable.Add(record.useType.ToString() + "." + record.idSubstance.ToString() + "." + row.RowCode, (decimal)record.quantity.GetValueOrDefault());
                }
                else
                {
                    myModel.DataTable.Add(record.useType.ToString() + "." + record.idSubstance.ToString() + "." + row.RowCode, (int)record.quantity.GetValueOrDefault());
                }

                if (!myModel.TotalRow.ContainsKey(record.idSubstance))
                {
                    myModel.TotalRow.Add(record.idSubstance, 0);
                }

                //Add to the total of the susbtance
                if (record.quantity != null && record.quantity != -1)
                {
                    if (record.useType == Constants.cteUseTypeLabUseInEU || record.useType == Constants.cteUseTypeLabUseOutsideEU)
                    {
                        myModel.TotalRow[record.idSubstance] += (decimal)record.quantity.GetValueOrDefault();
                    }
                    else
                    {
                        myModel.TotalRow[record.idSubstance] += (int)record.quantity.GetValueOrDefault();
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
                PageId = db.ReportSections.Where(rs => rs.num == Constants.cteScreen4).First().id;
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

                //Get the usetypes selected
                ViewBag.EmptyQty = false;
                Dictionary<string, string> rowsByUseType = new Dictionary<string, string>();

                Dictionary<string, int> order = new Dictionary<string, int>();
                int i = 0;

                foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
                {
                    int useType = int.Parse(key.Replace("val_", "").Split('.')[0]);
                    int substance = int.Parse(key.Replace("val_", "").Split('.')[1]);
                    string rowCode = key.Replace("val_", "").Split('.')[2];
                    if (!order.ContainsKey(rowCode))
                    {
                        order.Add(rowCode, i);
                        i++;
                    }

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
                    string companyName = pForm["hdn_C_" + useType + "." + rowCode].ToString().Split(';')[0];
                    string companyAddress = pForm["hdn_C_" + useType + "." + rowCode].ToString().Split(';')[1] ;
                    int companyCountry = int.Parse(pForm["hdn_C_" + useType + "." + rowCode].ToString().Split(';')[2]);

                    //First check if it has an id
                    CompaniesLazy myCompany = null;

                    if (db.CompaniesLazy.Where(cl => cl.name == companyName && cl.address == companyAddress && cl.country == companyCountry).Count() > 0)
                    {
                        //If not, check if it has the same name in the same address in the same country
                        myCompany = db.CompaniesLazy.Where(cl => cl.name == companyName && cl.address == companyAddress && cl.country == companyCountry).First();
                    }
                    else
                    {
                        //If not create it
                        myCompany = new CompaniesLazy
                        {
                            //[0] is the id
                            name = pForm["hdn_C_" + useType + "." + rowCode].ToString().Split(';')[0] ,
                            address = pForm["hdn_C_" + useType + "." + rowCode].ToString().Split(';')[1] ,
                            country = int.Parse(pForm["hdn_C_" + useType + "." + rowCode].ToString().Split(';')[2])
                        };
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
                this.StoreForm(pForm);

                if (pForm["submit"].Contains("Next"))
                {
                    return Content(Url.Action("Index", "Table5"));
                }
                else if (pForm["submit"].Contains("Previous"))
                {
                    return Content(Url.Action("Index", "Table3"));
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
