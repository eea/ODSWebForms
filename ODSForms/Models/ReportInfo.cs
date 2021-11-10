using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ODSEntities;
using ODSForms.Objects;

namespace ODSForms.Models
{
    public class ReportInfo: ModelBase
    {
        private ODSEntities.Companies _company;
        private List<ODSEntities.ContactInfo> _contacts = new List<ODSEntities.ContactInfo>();
        private List<ODSEntities.ContactInfo> _allContacts = new List<ODSEntities.ContactInfo>();
        private List<Int32> _years = new List<Int32>();
        private long _status = new long();
        private String _year = "";
        private Dictionary<int, Rol> _actions = new Dictionary<int, Rol>() { { Constants.cteProducer, Objects.Roles.getProducerRol()}, { Constants.cteImporter, Objects.Roles.getImporterRol() }, { Constants.cteExporter, Objects.Roles.getExporterRol() }, { Constants.cteDestroyer, Objects.Roles.getDestroyerRol() }, { Constants.cteFeedstocker, Objects.Roles.getFeedstockUserRol() }, { Constants.cteNILer, Objects.Roles.getNotASneakRol() }, { Constants.cteProcessUserAgent, Objects.Roles.getProcessUserAgentRol() } };
        private List<int> _roles = new List<int>();
        private string _envelope = "";

        public string EnvelopeSaveXML
        {
            get
            {
                return _envelope;
            }

            set
            {
                _envelope = value;
            }
        }

        public Companies Company
        {
            get
            {
                return _company;
            }

            set
            {
                _company = value;
            }
        }

        public long Status
        {
            get
            {
                return _status;
            }

            set
            {
                _status = value;
            }
        }

        public List<ContactInfo> Contacts
        {
            get
            {
                return _contacts;
            }

            set
            {
                _contacts = value;
            }
        }
        public List<ContactInfo> allContacts
        {
            get
            {
                return _allContacts;
            }

            set
            {
                _allContacts = value;
            }
        }
        public List<System.Web.Mvc.SelectListItem> Years
        {
            get
            {
                List<System.Web.Mvc.SelectListItem> list = new List<System.Web.Mvc.SelectListItem>();
                //foreach (Int32 year in (Enumerable.Range(2007, (DateTime.Today.Year + 1) - 2007).ToList()))
                foreach (Int32 year in (Enumerable.Range(Int32.Parse(System.Configuration.ConfigurationManager.AppSettings["FIRSTTRANSACTIONYEAR"]), (DateTime.Today.Year) - Int32.Parse(System.Configuration.ConfigurationManager.AppSettings["FIRSTTRANSACTIONYEAR"]) + 1).ToList())) /*this extra +1 will require a rollback at the beginning of 2022. See 140813#note-7*/
                {
                    list.Add(new System.Web.Mvc.SelectListItem { Text = year.ToString(), Value = year.ToString() });
                }

                return list;
                
            }
        }

        public string Year
        {
            get
            {
                return _year;
            }

            set
            {
                _year = value;
            }
        }

        public Dictionary<int, Rol> Actions {
            get {
                return _actions;
            }
        }

        public List<int> Roles
        {
            get
            {
                return _roles;
            }

            set
            {
                _roles = value;
            }
        }
    }
}