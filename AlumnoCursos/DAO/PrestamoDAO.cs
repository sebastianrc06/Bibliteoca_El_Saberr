using BibliotecaElSaber.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace BibliotecaElSaber.DAO
{
    public class PrestamoDAO
    {
        ConexionDB cn = new ConexionDB();

        public List<Prestamo> ListarPorUsuario(int idUsuario)
        {
            List<Prestamo> lista = new List<Prestamo>();

            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                SELECT P.*,
                       U.Nombres + ' ' + U.Apellidos AS Usuario,
                       L.Titulo AS TituloLibro
                FROM Prestamos P
                INNER JOIN Usuarios U ON P.IdUsuario = U.IdUsuario
                LEFT JOIN Libros L ON P.Id_libro = L.IdLibro
                WHERE P.IdUsuario = @IdUsuario";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Prestamo()
                    {
                        IdPrestamo = (int)dr["IdPrestamo"],
                        CodigoPrestamo = dr["CodigoPrestamo"].ToString(),
                        IdUsuario = (int)dr["IdUsuario"],
                        NombreUsuario = dr["Usuario"].ToString(),
                        IdLibro = dr["Id_libro"] != DBNull.Value ? (int)dr["Id_libro"] : 0,
                        TituloLibro = dr["TituloLibro"] != DBNull.Value ? dr["TituloLibro"].ToString() : "Sin Especificar",
                        FechaPrestamo = Convert.ToDateTime(dr["FechaPrestamo"]),
                        FechaVencimiento = Convert.ToDateTime(dr["FechaVencimiento"]),
                        FechaDevolucion = dr["FechaDevolucion"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaDevolucion"]),
                        Observaciones = dr["Observaciones"].ToString(),
                        Estado = dr["Estado"].ToString()
                    });
                }
            }
            return lista;
        }

        public List<Prestamo> Listar()
        {
            List<Prestamo> lista = new List<Prestamo>();

            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                SELECT P.*,
                       U.Nombres + ' ' + U.Apellidos AS Usuario,
                       L.Titulo AS TituloLibro
                FROM Prestamos P
                INNER JOIN Usuarios U ON P.IdUsuario = U.IdUsuario
                LEFT JOIN Libros L ON P.Id_libro = L.IdLibro";

                SqlCommand cmd = new SqlCommand(sql, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Prestamo()
                    {
                        IdPrestamo = (int)dr["IdPrestamo"],
                        CodigoPrestamo = dr["CodigoPrestamo"].ToString(),
                        IdUsuario = (int)dr["IdUsuario"],
                        NombreUsuario = dr["Usuario"].ToString(),
                        IdLibro = dr["Id_libro"] != DBNull.Value ? (int)dr["Id_libro"] : 0,
                        TituloLibro = dr["TituloLibro"] != DBNull.Value ? dr["TituloLibro"].ToString() : "Sin Especificar",
                        FechaPrestamo = Convert.ToDateTime(dr["FechaPrestamo"]),
                        FechaVencimiento = Convert.ToDateTime(dr["FechaVencimiento"]),
                        FechaDevolucion = dr["FechaDevolucion"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaDevolucion"]),
                        Observaciones = dr["Observaciones"].ToString(),
                        Estado = dr["Estado"].ToString()
                    });
                }
            }
            return lista;
        }

        public Prestamo ObtenerPorId(int id)
        {
            Prestamo p = null;

            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                SELECT P.*, L.Titulo AS TituloLibro 
                FROM Prestamos P 
                LEFT JOIN Libros L ON P.Id_libro = L.IdLibro 
                WHERE P.IdPrestamo = @IdPrestamo";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@IdPrestamo", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    p = new Prestamo()
                    {
                        IdPrestamo = (int)dr["IdPrestamo"],
                        CodigoPrestamo = dr["CodigoPrestamo"].ToString(),
                        IdUsuario = (int)dr["IdUsuario"],
                        IdLibro = dr["Id_libro"] != DBNull.Value ? (int)dr["Id_libro"] : 0,
                        TituloLibro = dr["TituloLibro"] != DBNull.Value ? dr["TituloLibro"].ToString() : "Sin Especificar",
                        FechaPrestamo = Convert.ToDateTime(dr["FechaPrestamo"]),
                        FechaVencimiento = Convert.ToDateTime(dr["FechaVencimiento"]),
                        FechaDevolucion = dr["FechaDevolucion"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["FechaDevolucion"]),
                        Observaciones = dr["Observaciones"].ToString(),
                        Estado = dr["Estado"].ToString()
                    };
                }
            }
            return p;
        }

        public void Registrar(Prestamo p)
        {
            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                INSERT INTO Prestamos
                (
                    CodigoPrestamo,
                    IdUsuario,
                    Id_libro,
                    FechaPrestamo,
                    FechaVencimiento,
                    FechaDevolucion,
                    Observaciones,
                    Estado
                )
                VALUES
                (
                    @CodigoPrestamo,
                    @IdUsuario,
                    @Id_libro,
                    @FechaPrestamo,
                    @FechaVencimiento,
                    @FechaDevolucion,
                    @Observaciones,
                    @Estado
                )";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@CodigoPrestamo", p.CodigoPrestamo);
                cmd.Parameters.AddWithValue("@IdUsuario", p.IdUsuario);
                cmd.Parameters.AddWithValue("@Id_libro", p.IdLibro);
                cmd.Parameters.AddWithValue("@FechaPrestamo", p.FechaPrestamo);
                cmd.Parameters.AddWithValue("@FechaVencimiento", p.FechaVencimiento);

                if (p.FechaDevolucion == null)
                    cmd.Parameters.AddWithValue("@FechaDevolucion", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@FechaDevolucion", p.FechaDevolucion);

                cmd.Parameters.AddWithValue("@Observaciones",
                    string.IsNullOrEmpty(p.Observaciones) ? (object)DBNull.Value : p.Observaciones);

                cmd.Parameters.AddWithValue("@Estado", p.Estado);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Editar(Prestamo p)
        {
            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                UPDATE Prestamos
                SET CodigoPrestamo = @CodigoPrestamo,
                    IdUsuario = @IdUsuario,
                    Id_libro = @Id_libro,
                    FechaPrestamo = @FechaPrestamo,
                    FechaVencimiento = @FechaVencimiento,
                    FechaDevolucion = @FechaDevolucion,
                    Observaciones = @Observaciones,
                    Estado = @Estado
                WHERE IdPrestamo = @IdPrestamo";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@IdPrestamo", p.IdPrestamo);
                cmd.Parameters.AddWithValue("@CodigoPrestamo", p.CodigoPrestamo);
                cmd.Parameters.AddWithValue("@IdUsuario", p.IdUsuario);
                cmd.Parameters.AddWithValue("@Id_libro", p.IdLibro);
                cmd.Parameters.AddWithValue("@FechaPrestamo", p.FechaPrestamo);
                cmd.Parameters.AddWithValue("@FechaVencimiento", p.FechaVencimiento);

                if (p.FechaDevolucion == null)
                    cmd.Parameters.AddWithValue("@FechaDevolucion", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@FechaDevolucion", p.FechaDevolucion);

                cmd.Parameters.AddWithValue("@Observaciones",
                    string.IsNullOrEmpty(p.Observaciones) ? (object)DBNull.Value : p.Observaciones);

                cmd.Parameters.AddWithValue("@Estado", p.Estado);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = "DELETE FROM Prestamos WHERE IdPrestamo = @IdPrestamo";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@IdPrestamo", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}