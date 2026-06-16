using System.Web.Mvc;
using BibliotecaElSaber.DAO;
using BibliotecaElSaber.Models;

namespace BibliotecaElSaber.Controllers
{
    public class CategoriaController : Controller
    {
        CategoriaDAO dao = new CategoriaDAO();

        // LISTAR
        public ActionResult Index()
        {
            return View(dao.Listar());
        }

        // CREAR (GET)
        public ActionResult Create()
        {
            return View();
        }

        // CREAR (POST)
        [HttpPost]
        public ActionResult Create(Categoria categoria)
        {
            dao.Registrar(categoria);

            return RedirectToAction("Index");
        }

        // EDITAR (GET)
        public ActionResult Edit(int id)
        {
            Categoria categoria = dao.ObtenerPorId(id);

            return View(categoria);
        }

        // EDITAR (POST)
        [HttpPost]
        public ActionResult Edit(Categoria categoria)
        {
            dao.Editar(categoria);

            return RedirectToAction("Index");
        }

        // ELIMINAR
        public ActionResult Delete(int id)
        {
            dao.Eliminar(id);

            return RedirectToAction("Index");
        }
    }
}