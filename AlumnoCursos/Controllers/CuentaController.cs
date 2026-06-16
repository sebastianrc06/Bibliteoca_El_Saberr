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
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public ActionResult Login(string correo, string password)
        {
            Usuario usuario = dao.Login(correo, password);

            if (usuario != null)
            {
                Session["Usuario"] = usuario;

                Session["UsuarioNombre"] = usuario.NombreCompleto;

                Session["IdUsuario"] = usuario.IdUsuario;

                return RedirectToAction("Index", "Dashboard");
            }

            TempData["ErrorLogin"] = "Usuario o contraseña incorrectos";
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }
    }
}