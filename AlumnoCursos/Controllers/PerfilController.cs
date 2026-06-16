using System;
using System.Collections.Generic;
using System.Web.Mvc;
using BibliotecaElSaber.DAO;
using BibliotecaElSaber.Models;

namespace BibliotecaElSaber.Controllers
{
    public class PerfilController : Controller
    {
        private PrestamoDAO prestamoDao = new PrestamoDAO();

        public ActionResult Index()
        {
            var usuario = Session["Usuario"] as Usuario;

            if (usuario == null)
                return RedirectToAction("Index", "Home"); 

            int idUsuarioLogueado = usuario.IdUsuario;
            var prestamosBD = prestamoDao.ListarPorUsuario(idUsuarioLogueado);

            List<LibroPrestado> listaLibrosPrestados = new List<LibroPrestado>();
            List<HistorialPrestamo> listaHistorial = new List<HistorialPrestamo>();

            foreach (var p in prestamosBD)
            {
                if (p.Estado == "Activo" || p.Estado == "Vencido")
                {
                    listaLibrosPrestados.Add(new LibroPrestado
                    {
                        Titulo = p.TituloLibro,
                        FechaVence = p.FechaVencimiento,
                        Estado = p.Estado
                    });
                }

                listaHistorial.Add(new HistorialPrestamo
                {
                    CodigoPrestamo = p.CodigoPrestamo,
                    Libro = p.TituloLibro, 
                    FechaPrestamo = p.FechaPrestamo,
                    FechaDevolucion = p.FechaDevolucion,
                    Estado = p.Estado
                });
            }

            var vm = new PerfilVM
            {
                Usuario = usuario,
                LibrosPrestados = listaLibrosPrestados,
                Historial = listaHistorial,            
                TieneMultas = false,
                MultaDetalle = ""
            };

            return View(vm);
        }
    }
}