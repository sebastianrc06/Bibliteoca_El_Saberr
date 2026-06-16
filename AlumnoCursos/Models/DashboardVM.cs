namespace BibliotecaElSaber.Models
{
    public class DashboardVM
    {
        public int TotalLibros { get; set; }
        public int LibrosDisponibles { get; set; }
        public int LibrosPrestados { get; set; }

        public int TotalUsuarios { get; set; }
        public int PrestamosActivos { get; set; }

        public decimal MultasPendientes { get; set; }

        public int[] PrestamosPorMes { get; set; } = new int[12];
        public int[] DevolucionesPorMes { get; set; } = new int[12];

        public string[] TopLibros { get; set; } = new string[5];
        public int[] TopSolicitudes { get; set; } = new int[5];
    }
}