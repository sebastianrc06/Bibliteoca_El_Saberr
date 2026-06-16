using System.Web.Mvc;
using BibliotecaElSaber.DAO;
using BibliotecaElSaber.Models;

namespace BibliotecaElSaber.Controllers
{
    public class UsuarioController : Controller
    {
        UsuarioDAO dao = new UsuarioDAO();

        public ActionResult Index()
        {
            return View(dao.Listar());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Usuario usuario)
        {
            dao.Registrar(usuario);

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            return View(dao.ObtenerPorId(id));
        }

        [HttpPost]
        public ActionResult Edit(Usuario usuario)
        {
            dao.Editar(usuario);

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            dao.Eliminar(id);

            return RedirectToAction("Index");
        }
    }
}