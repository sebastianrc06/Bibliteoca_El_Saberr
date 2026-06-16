using System.Web.Mvc;

namespace BibliotecaElSaber.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Dashboard()
        {
            if (Session["Usuario"] == null)
            {
                return RedirectToAction(
                    "Login",
                    "Cuenta");
            }

            return View();
        }
    }
}