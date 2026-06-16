using System.Web.Mvc;
using BibliotecaElSaber.DAO;
using BibliotecaElSaber.Models;

namespace BibliotecaElSaber.Controllers
{
    public class PrestamoController : Controller
    {
        PrestamoDAO dao = new PrestamoDAO();
        UsuarioDAO usuarioDAO = new UsuarioDAO();
        LibroDAO libroDAO = new LibroDAO(); 

        public ActionResult Index()
        {
            return View(dao.Listar());
        }

        public ActionResult Create()
        {
            ViewBag.Usuarios = usuarioDAO.Listar();
            ViewBag.Libros = new SelectList(libroDAO.Listar(), "IdLibro", "Titulo");

            return View();
        }

        [HttpPost]
        public ActionResult Create(Prestamo prestamo)
        {
            dao.Registrar(prestamo);

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Usuarios = usuarioDAO.Listar();
            ViewBag.Libros = new SelectList(libroDAO.Listar(), "IdLibro", "Titulo");

            return View(dao.ObtenerPorId(id));
        }

        [HttpPost]
        public ActionResult Edit(Prestamo prestamo)
        {
            dao.Editar(prestamo);

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            dao.Eliminar(id);

            return RedirectToAction("Index");
        }
    }
}