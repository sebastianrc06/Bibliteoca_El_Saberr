using System.Web.Mvc;
using BibliotecaElSaber.DAO;
using BibliotecaElSaber.Models;

namespace BibliotecaElSaber.Controllers
{
    public class LibroController : Controller
    {
        LibroDAO dao = new LibroDAO();
        CategoriaDAO categoriaDAO = new CategoriaDAO();

        public ActionResult Index()
        {
            return View(dao.Listar());
        }

        public ActionResult Create()
        {
            var lista = categoriaDAO.Listar();

            ViewBag.Categorias = lista;
            ViewBag.TotalCategorias = lista.Count;

            return View();
        }

        [HttpPost]
        public ActionResult Create(Libro libro)
        {
            dao.Registrar(libro);

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Categorias = categoriaDAO.Listar();

            return View(dao.ObtenerPorId(id));
        }

        [HttpPost]
        public ActionResult Edit(Libro libro)
        {
            dao.Editar(libro);

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            dao.Eliminar(id);

            return RedirectToAction("Index");
        }
    }
}