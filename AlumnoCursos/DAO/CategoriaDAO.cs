using BibliotecaElSaber.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace BibliotecaElSaber.DAO
{
    public class CategoriaDAO
    {
        ConexionDB cn = new ConexionDB();

        public List<Categoria> Listar()
        {
            List<Categoria> lista = new List<Categoria>();

            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = "SELECT * FROM Categorias ORDER BY IdCategoria";

                SqlCommand cmd = new SqlCommand(sql, con);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Categoria()
                    {
                        IdCategoria = (int)dr["IdCategoria"],
                        Nombre = dr["Nombre"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Estado = (bool)dr["Estado"]
                    });
                }
            }

            return lista;
        }

        public Categoria ObtenerPorId(int id)
        {
            Categoria categoria = null;

            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"SELECT *
                               FROM Categorias
                               WHERE IdCategoria=@IdCategoria";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdCategoria", id);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    categoria = new Categoria()
                    {
                        IdCategoria = (int)dr["IdCategoria"],
                        Nombre = dr["Nombre"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Estado = (bool)dr["Estado"]
                    };
                }
            }

            return categoria;
        }

        public void Registrar(Categoria c)
        {
            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"INSERT INTO Categorias
                               (
                                   Nombre,
                                   Descripcion
                               )
                               VALUES
                               (
                                   @Nombre,
                                   @Descripcion
                               )";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", c.Descripcion);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public void Editar(Categoria c)
        {
            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"UPDATE Categorias
                               SET Nombre=@Nombre,
                                   Descripcion=@Descripcion
                               WHERE IdCategoria=@IdCategoria";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", c.Descripcion);
                cmd.Parameters.AddWithValue("@IdCategoria", c.IdCategoria);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"DELETE FROM Categorias
                               WHERE IdCategoria=@IdCategoria";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdCategoria", id);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }
    }
}