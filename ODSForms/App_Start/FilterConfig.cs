using System.Web;
using System.Web.Mvc;

namespace ODSForms
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            //Remove this filter because we want to handle errors ourselves via the ErrorPage controller
            filters.Add(new HandleErrorAttribute());
        }
    }
}
