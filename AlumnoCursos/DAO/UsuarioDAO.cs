using BibliotecaElSaber.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace BibliotecaElSaber.DAO
{
    public class UsuarioDAO
    {
        ConexionDB cn = new ConexionDB();

        public List<Usuario> Listar()
        {
            List<Usuario> lista =
                new List<Usuario>();

            using (SqlConnection con =
                   cn.ObtenerConexion())
            {
                string sql = @"
                SELECT U.*,
                       R.NombreRol
                FROM Usuarios U
                INNER JOIN Roles R
                ON U.IdRol = R.IdRol";

                SqlCommand cmd =
                    new SqlCommand(sql, con);

                con.Open();

                SqlDataReader dr =
                    cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Usuario()
                    {
                        IdUsuario = (int)dr["IdUsuario"],
                        Codigo = dr["Codigo"].ToString(),
                        Nombres = dr["Nombres"].ToString(),
                        Apellidos = dr["Apellidos"].ToString(),
                        Correo = dr["Correo"].ToString(),
                        Telefono = dr["Telefono"].ToString(),
                        Carrera = dr["Carrera"].ToString(),
                        Ciclo = dr["Ciclo"].ToString(),
                        Estado = dr["Estado"].ToString(),
                        IdRol = (int)dr["IdRol"],
                        NombreRol = dr["NombreRol"].ToString()
                    });
                }
            }

            return lista;
        }

        public Usuario ObtenerPorId(int id)
        {
            Usuario u = null;

            using (SqlConnection con =
                   cn.ObtenerConexion())
            {
                string sql =
                    "SELECT * FROM Usuarios WHERE IdUsuario=@Id";

                SqlCommand cmd =
                    new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                SqlDataReader dr =
                    cmd.ExecuteReader();

                if (dr.Read())
                {
                    u = new Usuario()
                    {
                        IdUsuario = (int)dr["IdUsuario"],
                        Codigo = dr["Codigo"].ToString(),
                        Nombres = dr["Nombres"].ToString(),
                        Apellidos = dr["Apellidos"].ToString(),
                        Correo = dr["Correo"].ToString(),
                        Telefono = dr["Telefono"].ToString(),
                        Carrera = dr["Carrera"].ToString(),
                        Ciclo = dr["Ciclo"].ToString(),
                        Estado = dr["Estado"].ToString(),
                        IdRol = (int)dr["IdRol"]
                    };
                }
            }

            return u;
        }

        public void Registrar(Usuario u)
        {
            using (SqlConnection con =
                   cn.ObtenerConexion())
            {
                string sql = @"
                INSERT INTO Usuarios
                (
                    Codigo,
                    Nombres,
                    Apellidos,
                    Correo,
                    PasswordHash,
                    Telefono,
                    Carrera,
                    Ciclo,
                    Estado,
                    IdRol
                )
                VALUES
                (
                    @Codigo,
                    @Nombres,
                    @Apellidos,
                    @Correo,
                    @PasswordHash,
                    @Telefono,
                    @Carrera,
                    @Ciclo,
                    @Estado,
                    @IdRol
                )";

                SqlCommand cmd =
                    new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Codigo", u.Codigo);
                cmd.Parameters.AddWithValue("@Nombres", u.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", u.Apellidos);
                cmd.Parameters.AddWithValue("@Correo", u.Correo);
                cmd.Parameters.AddWithValue("@PasswordHash", "123456");
                cmd.Parameters.AddWithValue("@Telefono", u.Telefono);
                cmd.Parameters.AddWithValue("@Carrera", u.Carrera);
                cmd.Parameters.AddWithValue("@Ciclo", u.Ciclo);
                cmd.Parameters.AddWithValue("@Estado", u.Estado);
                cmd.Parameters.AddWithValue("@IdRol", u.IdRol);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public void Editar(Usuario u)
        {
            using (SqlConnection con =
                   cn.ObtenerConexion())
            {
                string sql = @"
                UPDATE Usuarios
                SET Codigo=@Codigo,
                    Nombres=@Nombres,
                    Apellidos=@Apellidos,
                    Correo=@Correo,
                    Telefono=@Telefono,
                    Carrera=@Carrera,
                    Ciclo=@Ciclo,
                    Estado=@Estado,
                    IdRol=@IdRol
                WHERE IdUsuario=@IdUsuario";

                SqlCommand cmd =
                    new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdUsuario", u.IdUsuario);
                cmd.Parameters.AddWithValue("@Codigo", u.Codigo);
                cmd.Parameters.AddWithValue("@Nombres", u.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", u.Apellidos);
                cmd.Parameters.AddWithValue("@Correo", u.Correo);
                cmd.Parameters.AddWithValue("@Telefono", u.Telefono);
                cmd.Parameters.AddWithValue("@Carrera", u.Carrera);
                cmd.Parameters.AddWithValue("@Ciclo", u.Ciclo);
                cmd.Parameters.AddWithValue("@Estado", u.Estado);
                cmd.Parameters.AddWithValue("@IdRol", u.IdRol);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection con =
                   cn.ObtenerConexion())
            {
                string sql =
                    "DELETE FROM Usuarios WHERE IdUsuario=@Id";

                SqlCommand cmd =
                    new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public Usuario Login(string correo, string password)
        {
            Usuario usuario = null;

            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                SELECT U.*, R.NombreRol
                FROM Usuarios U
                INNER JOIN Roles R
                    ON U.IdRol = R.IdRol
                WHERE U.Correo = @Correo
                AND U.PasswordHash = @PasswordHash";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Correo", correo);
                cmd.Parameters.AddWithValue("@PasswordHash", password);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    usuario = new Usuario()
                    {
                        IdUsuario = (int)dr["IdUsuario"],
                        Codigo = dr["Codigo"].ToString(),
                        Nombres = dr["Nombres"].ToString(),
                        Apellidos = dr["Apellidos"].ToString(),
                        Correo = dr["Correo"].ToString(),
                        Telefono = dr["Telefono"].ToString(),
                        Carrera = dr["Carrera"].ToString(),
                        Ciclo = dr["Ciclo"].ToString(),
                        Estado = dr["Estado"].ToString(),
                        IdRol = (int)dr["IdRol"],
                        NombreRol = dr["NombreRol"].ToString()
                    };
                }
            }

            return usuario;
        }
    }
}