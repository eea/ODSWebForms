using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ODSForms.Objects
{
    public static class Roles
    {

        public static Rol getRolById(int pRol) {
            Rol myRol = new Rol(); 
            switch (pRol) {
                case Constants.cteProducer:
                    myRol = getProducerRol();
                    break;
                case Constants.cteImporter:
                    myRol = getImporterRol();
                    break;
                case Constants.cteExporter:
                    myRol = getExporterRol();
                    break;
                case Constants.cteDestroyer:
                    myRol = getDestroyerRol();
                    break;
                case Constants.cteFeedstocker:
                    myRol = getFeedstockUserRol();
                    break;
                case Constants.cteProcessUserAgent:
                    myRol = getProcessUserAgentRol();
                    break;
                case Constants.cteNILer:
                    myRol = getNotASneakRol();
                    break;
            }
            return myRol;
        }

        public static Rol getProducerRol() {
            Rol myRol = new Rol();
            myRol.Id = Constants.cteProducer;
            myRol.Name = Resources.Resource.producion;
            myRol.Selected = false;
            myRol.Tables = new List<int>() { 3, 4, 5, 6, 8, 9, 10, 15 };
            return myRol;
        }
        public static Rol getImporterRol()
        {
            Rol myRol = new Rol();
            myRol.Id = Constants.cteImporter;
            myRol.Name = Resources.Resource.import;
            myRol.Selected = false;
            myRol.Tables = new List<int>() { 6, 7, 8, 10, 15 };
            return myRol;
        }
        public static Rol getExporterRol()
        {
            Rol myRol = new Rol();
            myRol.Id = Constants.cteExporter;
            myRol.Name = Resources.Resource.export;
            myRol.Selected = false;
            myRol.Tables = new List<int>() { 6, 8, 10, 11, 15 };
            return myRol;
        }
        public static Rol getDestroyerRol()
        {
            Rol myRol = new Rol();
            myRol.Id = Constants.cteDestroyer;
            myRol.Name = Resources.Resource.destruction;
            myRol.Selected = false;
            myRol.Tables = new List<int>() { 6, 8, 10, 14, 15 };
            return myRol;
        }
        public static Rol getProcessUserAgentRol()
        {
            Rol myRol = new Rol();
            myRol.Id = Constants.cteProcessUserAgent;
            myRol.Name = Resources.Resource.ProcessAgent;
            myRol.Selected = false;
            myRol.Tables = new List<int>() { 6, 8, 10, 12, 15 };
            return myRol;
        }
        public static Rol getFeedstockUserRol()
        {
            Rol myRol = new Rol();
            myRol.Id = Constants.cteFeedstocker;
            myRol.Name = Resources.Resource.Feedstock;
            myRol.Selected = false;
            myRol.Tables = new List<int>() { 6, 8, 10, 12, 15 };
            return myRol;
        }
        public static Rol getNotASneakRol()
        {
            Rol myRol = new Rol();
            myRol.Id = Constants.cteNILer;
            myRol.Name = Resources.Resource.noreporting;
            myRol.Selected = false;
            myRol.Tables = new List<int>();
            return myRol;
        }

        public static List<Rol> getAll() {
           return new List<Rol>() { getProducerRol(), getImporterRol(), getExporterRol(), getDestroyerRol(), getProcessUserAgentRol(), getFeedstockUserRol(), getNotASneakRol() };

        }
    }
}