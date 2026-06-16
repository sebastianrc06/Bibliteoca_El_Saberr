using System.Web;
using System.Web.Mvc;

namespace Practica4_RomeroJesus
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
