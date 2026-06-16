using System.Threading.Tasks;
using System.Web.Mvc;
using BibliotecaElSaber.Services;

namespace BibliotecaElSaber.Controllers
{
    public class ApiLibrosController : Controller
    {
        private GoogleBooksService api = new GoogleBooksService();

        public async Task<ActionResult> Buscar(string q)
        {
            var resultado = await api.BuscarLibros(q);

            return Json(resultado, JsonRequestBehavior.AllowGet);
        }
    }
}