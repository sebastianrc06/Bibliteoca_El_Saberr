using BibliotecaElSaber.DAO;
using BibliotecaElSaber.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace BibliotecaElSaber.DAO
{
    public class DetallePrestamoDAO
    {
        ConexionDB cn = new ConexionDB();

        public List<DetallePrestamo> ListarPorPrestamo(int idPrestamo)
        {
            List<DetallePrestamo> lista = new List<DetallePrestamo>();

            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
            SELECT D.*, L.Titulo
            FROM DetallePrestamo D
            INNER JOIN Libros L ON D.IdLibro = L.IdLibro
            WHERE D.IdPrestamo = @Id";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Id", idPrestamo);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new DetallePrestamo()
                    {
                        IdDetalle = (int)dr["IdDetalle"],
                        IdPrestamo = (int)dr["IdPrestamo"],
                        IdLibro = (int)dr["IdLibro"],
                        Cantidad = (int)dr["Cantidad"],
                        TituloLibro = dr["Titulo"].ToString()
                    });
                }
            }

            return lista;
        }
    }
}