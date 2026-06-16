namespace BibliotecaElSaber.Models
{


    public class Categoria
    {
        public int IdCategoria { get; set; }

        public string Codigo { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public string ColorEtiqueta { get; set; }

        public bool Estado { get; set; }
    }
}