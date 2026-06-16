using System.Web.Mvc;

namespace BibliotecaElSaber.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            if (Session["Usuario"] != null)
            {
                return RedirectToAction("Dashboard");
            }

            return View();
        }

       
    }
}