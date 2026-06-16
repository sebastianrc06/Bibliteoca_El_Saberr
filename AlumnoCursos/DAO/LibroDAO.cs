using BibliotecaElSaber.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace BibliotecaElSaber.DAO
{
    public class LibroDAO
    {
        ConexionDB cn = new ConexionDB();

        public List<Libro> Listar()
        {
            List<Libro> lista = new List<Libro>();

            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                SELECT L.*,
                       C.Nombre Categoria
                FROM Libros L
                INNER JOIN Categorias C
                ON L.IdCategoria = C.IdCategoria";

                SqlCommand cmd = new SqlCommand(sql, con);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Libro()
                    {
                        IdLibro = (int)dr["IdLibro"],
                        Codigo = dr["Codigo"].ToString(),
                        ISBN = dr["ISBN"].ToString(),
                        Titulo = dr["Titulo"].ToString(),
                        Autor = dr["Autor"].ToString(),
                        Editorial = dr["Editorial"].ToString(),
                        AnioPublicacion = (int)dr["AnioPublicacion"],
                        EjemplaresTotales = (int)dr["EjemplaresTotales"],
                        EjemplaresDisponibles = (int)dr["EjemplaresDisponibles"],
                        IdCategoria = (int)dr["IdCategoria"],
                        NombreCategoria = dr["Categoria"].ToString()
                    });
                }
            }

            return lista;
        }

        public Libro ObtenerPorId(int id)
        {
            Libro libro = null;

            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = "SELECT * FROM Libros WHERE IdLibro=@IdLibro";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdLibro", id);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    libro = new Libro()
                    {
                        IdLibro = (int)dr["IdLibro"],
                        Codigo = dr["Codigo"].ToString(),
                        ISBN = dr["ISBN"].ToString(),
                        Titulo = dr["Titulo"].ToString(),
                        Autor = dr["Autor"].ToString(),
                        Editorial = dr["Editorial"].ToString(),
                        AnioPublicacion = (int)dr["AnioPublicacion"],
                        EjemplaresTotales = (int)dr["EjemplaresTotales"],
                        EjemplaresDisponibles = (int)dr["EjemplaresDisponibles"],
                        IdCategoria = (int)dr["IdCategoria"]
                    };
                }
            }

            return libro;
        }

        public void Registrar(Libro libro)
        {
            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                INSERT INTO Libros
                (
                    Codigo,
                    ISBN,
                    Titulo,
                    Autor,
                    Editorial,
                    AnioPublicacion,
                    EjemplaresTotales,
                    EjemplaresDisponibles,
                    IdCategoria
                )
                VALUES
                (
                    @Codigo,
                    @ISBN,
                    @Titulo,
                    @Autor,
                    @Editorial,
                    @AnioPublicacion,
                    @EjemplaresTotales,
                    @EjemplaresDisponibles,
                    @IdCategoria
                )";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@Codigo", libro.Codigo);
                cmd.Parameters.AddWithValue("@ISBN", libro.ISBN);
                cmd.Parameters.AddWithValue("@Titulo", libro.Titulo);
                cmd.Parameters.AddWithValue("@Autor", libro.Autor);
                cmd.Parameters.AddWithValue("@Editorial", libro.Editorial);
                cmd.Parameters.AddWithValue("@AnioPublicacion", libro.AnioPublicacion);
                cmd.Parameters.AddWithValue("@EjemplaresTotales", libro.EjemplaresTotales);
                cmd.Parameters.AddWithValue("@EjemplaresDisponibles", libro.EjemplaresDisponibles);
                cmd.Parameters.AddWithValue("@IdCategoria", libro.IdCategoria);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public void Editar(Libro libro)
        {
            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                UPDATE Libros
                SET Codigo=@Codigo,
                    ISBN=@ISBN,
                    Titulo=@Titulo,
                    Autor=@Autor,
                    Editorial=@Editorial,
                    AnioPublicacion=@AnioPublicacion,
                    EjemplaresTotales=@EjemplaresTotales,
                    EjemplaresDisponibles=@EjemplaresDisponibles,
                    IdCategoria=@IdCategoria
                WHERE IdLibro=@IdLibro";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdLibro", libro.IdLibro);
                cmd.Parameters.AddWithValue("@Codigo", libro.Codigo);
                cmd.Parameters.AddWithValue("@ISBN", libro.ISBN);
                cmd.Parameters.AddWithValue("@Titulo", libro.Titulo);
                cmd.Parameters.AddWithValue("@Autor", libro.Autor);
                cmd.Parameters.AddWithValue("@Editorial", libro.Editorial);
                cmd.Parameters.AddWithValue("@AnioPublicacion", libro.AnioPublicacion);
                cmd.Parameters.AddWithValue("@EjemplaresTotales", libro.EjemplaresTotales);
                cmd.Parameters.AddWithValue("@EjemplaresDisponibles", libro.EjemplaresDisponibles);
                cmd.Parameters.AddWithValue("@IdCategoria", libro.IdCategoria);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = "DELETE FROM Libros WHERE IdLibro=@IdLibro";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdLibro", id);

                con.Open();

                cmd.ExecuteNonQuery();
            }
        }
    }
}