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

            if (Session["TRAVELER"] == null)
                return RedirectToAction("Index", "CompanyReports");

            long id = ((Traveler)Session["TRAVELER"]).ReportId; ;

            if (db.ODSReporting.FirstOrDefault(x => x.idODSReporting == id).status == 4)
            {
                return RedirectToAction("Index", "LockedScreen");
            }

            PageId = Constants.cteScreen4;
            ViewBag.RoleTitle = GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);
            ViewBag.EmptyQty = false;
            var myModel = new Models.Table4Model();
            myModel.CompanyId = ((Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode = ((Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName = ((Traveler)Session["TRAVELER"]).CompanyName;
            myModel.ReportId = ((Traveler)Session["TRAVELER"]).ReportId;
            myModel.Year = ((Traveler)Session["TRAVELER"]).ReportYear;
            myModel.Substances = ((Traveler)Session["TRAVELER"]).Substances;
            myModel.Countries = new List<Countries>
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
            };
            myModel.Countries.AddRange(db.Countries.Where(c => c.isEUCountry).ToList());
            myModel.UseTypes = db.UseTypes.Where(ut=> ut.production==true && ut.usetype != "emissions during production").ToList();

            //Get all the records for this table (idSection)
            List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();

            var recordNumber = 0;

            //We create a key using the combination for each row (useType) and colunm (substance)
            foreach (ReportSubstances record in records)
            {
                UsesCompanyLazy row = new UsesCompanyLazy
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

                if (!myModel.TotalRow.ContainsKey(record.idSubstance))
                {
                    myModel.TotalRow.Add(record.idSubstance, 0);
                }

                myModel.TotalRow[record.idSubstance] += (int)record.quantity.GetValueOrDefault();
                recordNumber++;
            }

            return View(myModel);
        }

        public void StoreForm(FormCollection pForm)
        {
            try
            {
                PageId = Constants.cteScreen4;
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

                //We determine how many other (id 15) registries there are on the table, so we can store every one of them
                var hdnNumbers = new List<int>();
                var hdnNumber = 0;

                foreach (string hdnKey in pForm.AllKeys.Where(ak => ak.Contains("hdn_15")))
                {
                    hdnNumbers.Add(int.Parse(hdnKey.Split('.')[1]));
                }

                //We get all comment numbers and we store them in a list
                var hdnCNumbers = new List<int>();
                var hdnCNumber = -1;

                foreach (string hdnCKey in pForm.AllKeys.Where(ak => ak.Contains("hdn_C_15")))
                {
                    hdnCNumbers.Add(int.Parse(hdnCKey.Split('.')[1]));
                }

                //We get all substances that fall under "Other" use type (id 15)
                var otherSubstances = new List<string>();

                foreach (string valKey in pForm.AllKeys.Where(ak => ak.Contains("val_15")))
                {
                    otherSubstances.Add(valKey);
                }

                //We store the first substance Id of the sequence, that way we know when we have stored a whole line of the table.
                int firstOtherSubstance = otherSubstances.Count > 0 ? int.Parse(otherSubstances.FirstOrDefault().Split('.')[1]) : 0;

                foreach (string key in pForm.AllKeys.Where(ak => ak.Contains("val_")))
                {
                    int useType = int.Parse(key.Replace("val_", "").Split('.')[0]);
                    int substance = int.Parse(key.Replace("val_", "").Split('.')[1]);

                    ReportSubstances mySubstance = new ReportSubstances
                    {
                        idODSReporting = reportId,
                        idSection = PageId, //To know in which section we should store
                        idSubstance = substance,
                        useType = useType,
                        subject = (useType == Constants.cteUseTypeOther && substance == firstOtherSubstance) ? pForm["hdn_" + useType + "." + hdnNumbers[hdnNumber]].ToString() : ""
                    };

                    //We only add the hdnNumber when we are sure that we have reached the end of the substances we have to store
                    hdnNumber = (useType == Constants.cteUseTypeOther && substance == firstOtherSubstance) ? hdnNumber + 1 : hdnNumber;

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
                    hdnCNumber = (useType == Constants.cteUseTypeOther && substance == firstOtherSubstance) ? hdnCNumber + 1 : hdnCNumber;
                    
                    string companyName = useType == Constants.cteUseTypeOther ? pForm["hdn_C_" + useType + "." + hdnCNumbers[hdnCNumber]].ToString().Split(';')[1] : pForm["hdn_C_" + useType].ToString().Split(';')[1];
                    string companyAddress = useType == Constants.cteUseTypeOther ? pForm["hdn_C_" + useType + "." + hdnCNumbers[hdnCNumber]].ToString().Split(';')[2] : pForm["hdn_C_" + useType].ToString().Split(';')[2];
                    int companyCountry = useType == Constants.cteUseTypeOther ? int.Parse(pForm["hdn_C_" + useType + "." + hdnCNumbers[hdnCNumber]].ToString().Split(';')[3]) : int.Parse(pForm["hdn_C_" + useType].ToString().Split(';')[3]);

                    //First check if it has an id
                    CompaniesLazy myCompany = null;

                    if (useType == Constants.cteUseTypeOther ? pForm["hdn_C_" + useType + "." + hdnCNumbers[hdnCNumber]].ToString().Split(';')[0] != "" : pForm["hdn_C_" + useType].ToString().Split(';')[0] != "")
                    {
                        companyId = useType == Constants.cteUseTypeOther ? int.Parse(pForm["hdn_C_" + useType + "." + hdnCNumbers[hdnCNumber]].ToString().Split(';')[0]) : int.Parse(pForm["hdn_C_" + useType].ToString().Split(';')[0]);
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
                        myCompany = new CompaniesLazy
                        {
                            //[0] is the id
                            name = useType == Constants.cteUseTypeOther ? pForm["hdn_C_" + useType + "." + hdnCNumbers[hdnCNumber]].ToString().Split(';')[1] : pForm["hdn_C_" + useType].ToString().Split(';')[1],
                            address = useType == Constants.cteUseTypeOther ? pForm["hdn_C_" + useType + "." + hdnCNumbers[hdnCNumber]].ToString().Split(';')[2] : pForm["hdn_C_" + useType].ToString().Split(';')[2],
                            country = useType == Constants.cteUseTypeOther ? int.Parse(pForm["hdn_C_" + useType + "." + hdnCNumbers[hdnCNumber]].ToString().Split(';')[3]) : int.Parse(pForm["hdn_C_" + useType].ToString().Split(';')[3])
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
