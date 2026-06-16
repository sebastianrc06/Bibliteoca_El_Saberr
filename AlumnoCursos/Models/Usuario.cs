namespace BibliotecaElSaber.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }

        public string Codigo { get; set; }

        public string Nombres { get; set; }

        public string Apellidos { get; set; }

        public string Correo { get; set; }

        public string PasswordHash { get; set; }

        public string Telefono { get; set; }

        // NUEVOS CAMPOS
        public string Carrera { get; set; }

        public string Ciclo { get; set; }

        public string Estado { get; set; }

        public System.DateTime FechaRegistro { get; set; }

        public int IdRol { get; set; }

        public string NombreRol { get; set; }

        public string NombreCompleto
        {
            get
            {
                return Nombres + " " + Apellidos;
            }
        }
    }
}