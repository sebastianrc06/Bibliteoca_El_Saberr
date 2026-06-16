namespace BibliotecaElSaber.Models
{
    public class HistorialPrestamo
    {
        public string CodigoPrestamo { get; set; }
        public string Libro { get; set; }
        public System.DateTime FechaPrestamo { get; set; }
        public System.DateTime? FechaDevolucion { get; set; }
        public string Estado { get; set; }
    }
}