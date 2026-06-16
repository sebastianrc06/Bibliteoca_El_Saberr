using System.Configuration;
using System.Data.SqlClient;

namespace BibliotecaElSaber.DAO
{
    public class ConexionDB
    {
        private readonly string cadena =
            ConfigurationManager
            .ConnectionStrings["cn"]
            .ConnectionString;

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}