using System;

namespace BibliotecaElSaber.Models
{
    public class Multa
    {
        public int IdMulta { get; set; }

        public int IdPrestamo { get; set; }

        public int DiasRetraso { get; set; }

        public decimal Monto { get; set; }

        public string Estado { get; set; }

        public string CodigoMulta { get; set; }

        public string Fecha { get; set; }

        public DateTime FechaGeneracion { get; set; }

        public string CodigoPrestamo { get; set; }
        public string TituloLibro { get; set; }
    }
}