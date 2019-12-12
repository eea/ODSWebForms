using ODSEntities;
using ODSForms.Objects;
using System;
using System.Collections.Generic;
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


                //lanzar el procedimiento almacenado

                var SQLString = "EXEC [dbo].[a_Validation] @idODSreporting";
               // var procedure = myModel. (SQLString, myModel.ReportId);

             //  ODSEntities.

                List<ValidationMessages> records = db.Validation.Where(v => v.idODSReporting == myModel.ReportId).First().ValidationMessages.ToList();
                //Get all the records for this table (idSection)
                     
             

                foreach(ValidationMessages record in records)
                {
                    Objects.ValidationLazy row = new Objects.ValidationLazy
                    {
                        ErrLevel = record.errorlevel,
                        ErrCode = record.errCode,
                        Substance = string.Format("{0} ({1})", db.Substances.Where(sb => sb.id == record.idSubstance).FirstOrDefault().code, db.Substances.Where(sb => sb.id == record.idSubstance).FirstOrDefault().virgin ? "Virgin" : "no-virgin"),
                        SectionTitle = db.ReportSections.Where(rs => rs.id == record.idValidation).FirstOrDefault().title,
                        Message = record.message
                    };

                    myModel.Validation.Add(row);
                }

            
                return View(myModel);
            }
        }
    }
}