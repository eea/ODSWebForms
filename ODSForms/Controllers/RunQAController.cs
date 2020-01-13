using ODSEntities;
using ODSForms.Objects;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ODSForms.Controllers
{
    public class RunQAController : ControllerBase
    {
        // GET: RunQA
        public ActionResult Index()
        {
            if (Session["TRAVELER"] == null)
                return RedirectToAction("Index", "CompanyReports");

            else
            {
                ViewBag.RoleTitle = this.GetRoleNames(((Traveler)Session["TRAVELER"]).ReportId);


                var myModel = new Models.RunQAFormModel
                {
                    CompanyId = ((Objects.Traveler)Session["TRAVELER"]).CompanyId,
                    CompanyCode = ((Objects.Traveler)Session["TRAVELER"]).CompanyCode,
                    CompanyName = ((Objects.Traveler)Session["TRAVELER"]).CompanyName,
                    ReportId = ((Objects.Traveler)Session["TRAVELER"]).ReportId,
                    Year = ((Objects.Traveler)Session["TRAVELER"]).ReportYear,
                    Substances = ((Objects.Traveler)Session["TRAVELER"]).Substances
                };


                //Execute validation stored procedure wh
                SqlParameter param1 = new SqlParameter("@idODSreporting", myModel.ReportId);
                db.Database.ExecuteSqlCommand("a_validation @idODSreporting", param1);

                var validation = db.Validation.Where(v => v.idODSReporting == myModel.ReportId).ToList().Last();
                //List<ValidationMessages> records = db.Validation.Where(v => v.idODSReporting == myModel.ReportId).First().ValidationMessages.ToList();
                List<ValidationMessages> records = db.ValidationMessages.Where(vm => vm.idValidation == validation.id).ToList();
                //Get all the records for this table (idSection)


                if (records.Count > 0)
                    foreach (ValidationMessages record in records)
                    {

                        var substance = "";
                        var sectionTitle = "";
                        if (record.idSubstance == null)
                        {
                            substance = "No substance";
                        }
                        else {
                            substance = string.Format("{0} ({1})", db.Substances.Where(sb => sb.id == record.idSubstance).FirstOrDefault().code, db.Substances.Where(sb => sb.id == record.idSubstance).FirstOrDefault().virgin ? "Virgin" : "no-virgin");
                        };

                        if (record.idSection == null)
                        {
                            sectionTitle = "No section";
                        }
                        else
                        {
                            sectionTitle = db.ReportSections.Where(rs => rs.num == record.idSection).FirstOrDefault().title;
                        }



                        Objects.ValidationLazy row = new Objects.ValidationLazy
                        {
                            ErrLevel = record.errorlevel,
                            ErrCode = record.errCode,
                            Substance = substance,
                            SectionTitle = sectionTitle,
                            Message = record.message
                        };

                        myModel.Validation.Add(row);
                    }


                return View(myModel);
            }
        }

    }
 }
