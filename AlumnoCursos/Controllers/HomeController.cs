using System.Web.Mvc;

namespace BibliotecaElSaber.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            // si ya está logueado lo mandas al dashboard
            if (Session["Usuario"] != null)
            {
                return RedirectToAction("Dashboard");
            }

            return View();
        }

        public ActionResult Dashboard()
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction("Index");
            }

            return View();
        }
    }
}