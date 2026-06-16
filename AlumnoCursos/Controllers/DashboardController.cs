using System.Web.Mvc;
using BibliotecaElSaber.DAO;
using BibliotecaElSaber.Models;

namespace BibliotecaElSaber.Controllers
{
    public class DashboardController : Controller
    {
        DashboardDAO dao = new DashboardDAO();

        public ActionResult Index()
        {
            if (Session["Usuario"] == null)
                return RedirectToAction("Login", "Cuenta");

            var vm = dao.ObtenerDashboard();

            if (vm == null)
                vm = new DashboardVM();

            return View(vm);
        }
    }
}