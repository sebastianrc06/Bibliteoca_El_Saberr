using System.Web.Mvc;
using BibliotecaElSaber.DAO;
using BibliotecaElSaber.Models;

namespace BibliotecaElSaber.Controllers
{
    public class CategoriaController : Controller
    {
        CategoriaDAO dao = new CategoriaDAO();

        public ActionResult Index()
        {
            return View(dao.Listar());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Categoria categoria)
        {
            dao.Registrar(categoria);

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            Categoria categoria = dao.ObtenerPorId(id);

            return View(categoria);
        }

        [HttpPost]
        public ActionResult Edit(Categoria categoria)
        {
            dao.Editar(categoria);

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            dao.Eliminar(id);

            return RedirectToAction("Index");
        }
    }
}