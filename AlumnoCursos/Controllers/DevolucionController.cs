using System;
using System.Web.Mvc;
using BibliotecaElSaber.DAO;
using BibliotecaElSaber.Models;

namespace BibliotecaElSaber.Controllers
{
    public class DevolucionController : Controller
    {
        PrestamoDAO prestamoDAO = new PrestamoDAO();
        LibroDAO libroDAO = new LibroDAO();
        DetallePrestamoDAO detalleDAO = new DetallePrestamoDAO();
        MultaDAO multaDAO = new MultaDAO();

        public ActionResult Index()
        {
            var lista = prestamoDAO.Listar();
            return View(lista);
        }

        public ActionResult Devolver(int id)
        {
            var prestamo = prestamoDAO.ObtenerPorId(id);

            if (prestamo == null)
                return HttpNotFound();

            return View(prestamo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Devolver(int id, string estadoLibro)
        {
            var prestamo = prestamoDAO.ObtenerPorId(id);

            if (prestamo == null)
                return HttpNotFound();

            prestamo.Estado = "Devuelto";
            prestamo.FechaDevolucion = DateTime.Now;

            prestamoDAO.Editar(prestamo);

            int diasRetraso = (DateTime.Now - prestamo.FechaVencimiento).Days;

            if (diasRetraso > 0)
            {
                Multa multa = new Multa
                {
                    CodigoMulta = "M-" + DateTime.Now.Ticks,
                    IdPrestamo = prestamo.IdPrestamo,
                    DiasRetraso = diasRetraso,
                    Monto = diasRetraso * 0.50m,
                    Fecha = DateTime.Now.ToShortDateString(),
                    Estado = "Pendiente"
                };

                multaDAO.Registrar(multa);
            }

            var detalles = detalleDAO.ListarPorPrestamo(id);

            foreach (var d in detalles)
            {
                var libro = libroDAO.ObtenerPorId(d.IdLibro);

                if (libro != null)
                {
                    libro.EjemplaresDisponibles += d.Cantidad;

                    if (!string.IsNullOrEmpty(estadoLibro))
                    {
                        libro.EstadoTexto = estadoLibro;
                    }

                    libroDAO.Editar(libro);
                }
            }

            return RedirectToAction("Index", "Prestamo");
        }
    }
}