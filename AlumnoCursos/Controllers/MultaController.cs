using System.Web.Mvc;
using BibliotecaElSaber.DAO;

namespace BibliotecaElSaber.Controllers
{
    public class MultaController : Controller
    {
        MultaDAO dao = new MultaDAO();

        public ActionResult Index()
        {
            return View(dao.Listar());
        }

        [HttpPost]
        public ActionResult Pagar(int id)
        {
            dao.Pagar(id);
            return RedirectToAction("Index");
        }
    }
}