using System.Web.Mvc;
using BibliotecaElSaber.DAO;
using BibliotecaElSaber.Models;
using BibliotecaElSaber.Services;
using System.Threading.Tasks;

namespace BibliotecaElSaber.Controllers
{
    public class LibroController : Controller
    {
        LibroDAO dao = new LibroDAO();
        CategoriaDAO categoriaDAO = new CategoriaDAO();
        GoogleBooksService api = new GoogleBooksService();

        public ActionResult Index()
        {
            return View(dao.Listar());
        }

        public ActionResult Create()
        {
            ViewBag.Categorias = categoriaDAO.Listar();
            return View();
        }

        [HttpPost]
        public ActionResult Create(Libro libro)
        {
            dao.Registrar(libro);
            return RedirectToAction("Index");
        }

        public ActionResult BuscarApi()
        {
            return View();
        }

        // 🔥 ESTA ES TU API JSON
        public async Task<ActionResult> Buscar(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return Json(new { error = "consulta vacía" }, JsonRequestBehavior.AllowGet);

            var resultado = await api.BuscarLibros(q);

            return Json(resultado, JsonRequestBehavior.AllowGet);
        }

        // 🔥 IMPORTAR DESDE GOOGLE BOOKS
        [HttpPost]
        public ActionResult ImportarDesdeApi(Libro libro)
        {
            if (libro == null) return RedirectToAction("Index");

            dao.Registrar(libro);
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            var libro = dao.ObtenerPorId(id);

            if (libro == null)
                return RedirectToAction("Index");

            ViewBag.Categorias = categoriaDAO.Listar();

            return View(libro);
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