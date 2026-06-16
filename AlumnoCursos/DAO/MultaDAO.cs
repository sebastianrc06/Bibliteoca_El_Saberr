using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using BibliotecaElSaber.Models;

namespace BibliotecaElSaber.DAO
{
    public class MultaDAO
    {
        ConexionDB cn = new ConexionDB();

        public List<Multa> Listar()
        {
            List<Multa> lista = new List<Multa>();

            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                SELECT M.*, P.CodigoPrestamo, ISNULL(L.Titulo, 'Sin Especificar') AS TituloLibro
                FROM Multas M
                INNER JOIN Prestamos P ON M.IdPrestamo = P.IdPrestamo
                LEFT JOIN Libros L ON P.Id_libro = L.IdLibro";

                SqlCommand cmd = new SqlCommand(sql, con);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Multa()
                    {
                        IdMulta = (int)dr["IdMulta"],
                        CodigoMulta = dr["CodigoMulta"].ToString(),
                        IdPrestamo = (int)dr["IdPrestamo"],
                        DiasRetraso = (int)dr["DiasRetraso"],
                        Monto = Convert.ToDecimal(dr["Monto"]),
                        Fecha = dr["Fecha"].ToString(),
                        Estado = dr["Estado"].ToString(),

                        CodigoPrestamo = dr["CodigoPrestamo"].ToString(),
                        TituloLibro = dr["TituloLibro"].ToString()
                    });
                }
            }

            return lista;
        }

        public void Registrar(Multa m)
        {
            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                INSERT INTO Multas
                (CodigoMulta, IdPrestamo, DiasRetraso, Monto, Fecha, Estado, FechaGeneracion)
                VALUES
                (@CodigoMulta, @IdPrestamo, @DiasRetraso, @Monto, @Fecha, @Estado, GETDATE())";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@CodigoMulta", m.CodigoMulta);
                cmd.Parameters.AddWithValue("@IdPrestamo", m.IdPrestamo);
                cmd.Parameters.AddWithValue("@DiasRetraso", m.DiasRetraso);
                cmd.Parameters.AddWithValue("@Monto", m.Monto);
                cmd.Parameters.AddWithValue("@Fecha", m.Fecha);
                cmd.Parameters.AddWithValue("@Estado", m.Estado);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public decimal TotalPendiente()
        {
            decimal total = 0;

            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = "SELECT ISNULL(SUM(Monto),0) FROM Multas WHERE Estado='PENDIENTE'";
                SqlCommand cmd = new SqlCommand(sql, con);
                con.Open();
                total = Convert.ToDecimal(cmd.ExecuteScalar());
            }

            return total;
        }

        public void Pagar(int id)
        {
            using (SqlConnection con = cn.ObtenerConexion())
            {
                string sql = @"
                UPDATE Multas
                SET Estado = 'Pagado'
                WHERE IdMulta = @IdMulta";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@IdMulta", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}