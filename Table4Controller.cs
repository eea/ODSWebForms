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
    public class Table4Controller : ControllerBase
    {

        public ActionResult Index()
        {
         

            if (Session["TRAVELER"] == null)
                return RedirectToAction("Index", "CompanyReports");

            else
            {
                ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);
                PageId = Constants.cteScreen4;
                
                var myModel = new Models.Table4Model();
                myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
                myModel.CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
                myModel.CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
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
                myModel.UseTypes = db.UseTypes.Where(ut=> ut.production==true).ToList();

                //Get all the records for this table (idSection)
                List<ReportSubstances> records = db.ReportSubstances.Where(rs => rs.idODSReporting == myModel.ReportId && rs.idSection == PageId).OrderBy(rs => rs.useType).ToList();
                //We create a key using the combination for each row (useType) and colunm (substance)
                ViewBag.EmptyQty = false;
                foreach (ReportSubstances record in records)
                {
                    Objects.UsesCompanyLazy row = new Objects.UsesCompanyLazy();
                    Objects.UsesLazy rowOT = new Objects.UsesLazy();
                    row.Id = record.idQty;
                    row.UseType = record.useType;
                    row.Name = record.UseTypes.usetype;
                    row.OtherDescription = record.subject;
                    //If doesn't exist in the relation of usetypes
                    if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType))
                    {
                        myModel.SelectedUseTypes.Add(row);
                    }
                    //Specific info in this screen
                    row.CompanyId = (int)record.company;
                    row.CompanyName = record.CompaniesLazy1.name;
                    row.CompanyAddress = record.CompaniesLazy1.address;
                    row.CompanyCountryId = (int)record.CompaniesLazy1.country;
                    row.CompanyCountryCode = record.CompaniesLazy1.Countries.code;
                    row.CompanyCountry = record.CompaniesLazy1.Countries.name;

                //If doesn't exist in the relation of usetypes
                if (!myModel.SelectedUseTypes.Any(sut => sut.UseType == row.UseType))
                {
                    myModel.SelectedUseTypes.Add(row);
                }

                //TODO erase
                myModel.DataTable.Add(record.useType.ToString() + "." + record.idSubstance.ToString(), record.quantity.GetValueOrDefault());
                if (!myModel.TotalRow.ContainsKey(record.idSubstance))
                {
                    myModel.TotalRow.Add(record.idSubstance, 0);
                }
                myModel.TotalRow[record.idSubstance] += record.quantity.GetValueOrDefault();
            }

            return View(myModel);
            }
        }

        public ActionResult navigate(FormCollection pForm)
        {
            PageId = Constants.cteScreen4;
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
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);
            PageId = Constants.cteScreen3;
            ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);

            var myModel = new Models.Table3Model();
            myModel.CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId;
            myModel.CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode;
            myModel.CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName;
            myModel.ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId;
            myModel.Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear;
            myModel.Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances;
            // Tab list to Producer profile actor_type = actor_Producer
            // Eventually in TAB3 but must be done in List_Substances before entering here
            // List whose 2nd value is 1: indicates the visible tabs

            //Get the usetypes selected
            ViewBag.EmptyQty = false;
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
                if (string.IsNullOrEmpty(pForm[key].ToString())) {
                    ViewBag.EmptyQty = true;
                }
                else { 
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
                else if (db.CompaniesLazy.Where(cl => cl.name == companyName && cl.address == companyAddress  && cl.country == companyCountry).Count()>0)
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


            //Goto...
            if (pForm["submit"].Contains("Next"))
            {
                return RedirectToAction("Index", "Table5");
            }
            else if (pForm["submit"].Contains("Previous"))
            {
                return RedirectToAction("Index", "SubstanceList");
            }
            else
            {
                return RedirectToAction("Index", myModel);
            }
        }



    }
}
