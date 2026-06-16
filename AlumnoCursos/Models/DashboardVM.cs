namespace BibliotecaElSaber.Models
{
    public class DashboardVM
    {
        public int TotalLibros { get; set; }

        public int TotalUsuarios { get; set; }

        public int PrestamosActivos { get; set; }

        public decimal MultasPendientes { get; set; }

        public int LibrosDisponibles { get; set; }
    }
}