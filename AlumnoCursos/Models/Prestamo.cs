using System;

namespace BibliotecaElSaber.Models
{
    public class Prestamo
    {
        public int IdPrestamo { get; set; }

        public string CodigoPrestamo { get; set; }

        public int IdUsuario { get; set; }

        public string NombreUsuario { get; set; }

        public int IdLibro { get; set; }

        public string TituloLibro { get; set; }

        public DateTime FechaPrestamo { get; set; }

        public DateTime FechaVencimiento { get; set; }

        public DateTime? FechaDevolucion { get; set; }

        public string Observaciones { get; set; }

        public string Estado { get; set; }
    }
}