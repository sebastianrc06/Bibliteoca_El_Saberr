namespace BibliotecaElSaber.Models
{
    public class DetallePrestamo
    {
        public int IdDetalle { get; set; }

        public int IdPrestamo { get; set; }

        public int IdLibro { get; set; }

        public int Cantidad { get; set; }

        public string TituloLibro { get; set; }
    }
}