using System.Web.Mvc;
using BibliotecaElSaber.DAO;
using BibliotecaElSaber.Models;

namespace BibliotecaElSaber.Controllers
{
	public class CuentaController : Controller
	{
		UsuarioDAO dao = new UsuarioDAO();

		public ActionResult Login()
		{
			return View();
		}

        [HttpPost]
        public ActionResult Login(string correo, string password)
        {
            Usuario usuario = dao.Login(correo, password);

            if (usuario != null)
            {
                Session["Usuario"] = usuario;
                return RedirectToAction("Dashboard", "Home");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View("Index");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Index", "Home");
        }
    }
}