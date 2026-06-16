using System.Web.Mvc;
using System.Web.Routing;

namespace Practica4_RomeroJesus
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                // Sincronizado para que la Portada Principal (Home) sea la pantalla de inicio por defecto
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}