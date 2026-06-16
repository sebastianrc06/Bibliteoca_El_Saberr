using System.Collections.Generic;

namespace BibliotecaElSaber.Models
{
    public class PerfilVM
    {
        public Usuario Usuario { get; set; }

        public List<LibroPrestado> LibrosPrestados { get; set; }
        public List<HistorialPrestamo> Historial { get; set; }

        public bool TieneMultas { get; set; }
        public string MultaDetalle { get; set; }
    }
}