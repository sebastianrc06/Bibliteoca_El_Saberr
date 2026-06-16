using BibliotecaElSaber.Models;
using System.Linq;


namespace BibliotecaElSaber.DAO
{
    public class DashboardDAO
    {
        LibroDAO libroDAO = new LibroDAO();
        UsuarioDAO usuarioDAO = new UsuarioDAO();
        PrestamoDAO prestamoDAO = new PrestamoDAO();
        MultaDAO multaDAO = new MultaDAO();

        public DashboardVM ObtenerDashboard()
        {
            var vm = new DashboardVM();

            // =========================
            // 📚 LIBROS
            // =========================
            var libros = libroDAO.Listar();

            vm.TotalLibros = libros.Count;
            vm.LibrosDisponibles = libros.Sum(x => x.EjemplaresDisponibles);
            vm.LibrosPrestados = libros.Sum(x => x.EjemplaresTotales - x.EjemplaresDisponibles);

            // =========================
            // 👤 USUARIOS
            // =========================
            vm.TotalUsuarios = usuarioDAO.Listar().Count;

            // =========================
            // 📦 PRÉSTAMOS (REALES)
            // =========================
            var prestamos = prestamoDAO.Listar();

            vm.PrestamosActivos = prestamos.Count(x => x.Estado == "ACTIVO");

            // =========================
            // 💰 MULTAS (REALES)
            // =========================
            vm.MultasPendientes = multaDAO.TotalPendiente();

            // =========================
            // 📊 GRÁFICOS DINÁMICOS
            // =========================
            vm.PrestamosPorMes = ObtenerPrestamosPorMes(prestamos);
            vm.DevolucionesPorMes = ObtenerDevolucionesPorMes(prestamos);

            vm.TopLibros = new string[]
            {
                "Cálculo",
                "Programación",
                "Economía",
                "Administración",
                "Química"
            };

            vm.TopSolicitudes = new int[] { 50, 40, 35, 30, 25 };

            return vm;
        }

        private int[] ObtenerPrestamosPorMes(System.Collections.Generic.List<Prestamo> lista)
        {
            int[] meses = new int[12];

            foreach (var p in lista)
            {
                meses[p.FechaPrestamo.Month - 1]++;
            }

            return meses;
        }

        private int[] ObtenerDevolucionesPorMes(System.Collections.Generic.List<Prestamo> lista)
        {
            int[] meses = new int[12];

            foreach (var p in lista)
            {
                if (p.FechaDevolucion != null)
                    meses[p.FechaDevolucion.Value.Month - 1]++;
            }

            return meses;
        }
    }
}