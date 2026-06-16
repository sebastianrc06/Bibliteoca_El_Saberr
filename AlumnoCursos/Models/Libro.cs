namespace BibliotecaElSaber.Models
{
    public class Libro
    {
        public int IdLibro { get; set; }

        public string Codigo { get; set; }

        public string ISBN { get; set; }

        public string Titulo { get; set; }

        public string Autor { get; set; }

        public string Editorial { get; set; }

        public int AnioPublicacion { get; set; }

        public int EjemplaresTotales { get; set; }

        public int EjemplaresDisponibles { get; set; }

        public bool Estado { get; set; }

        public string EstadoTexto { get; set; }

        public int IdCategoria { get; set; }

        public string NombreCategoria { get; set; }
    }
}