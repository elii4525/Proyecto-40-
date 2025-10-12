using System;
using System.Data;
using System.Data.SqlClient;

namespace Modelos.Entidades
{
    public class Multa
    {
        public int IdMulta { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public string Causa { get; set; }
        public int IdPrestamo { get; set; }

        public static DataTable MostrarMultas()
        {
            using (SqlConnection con = ConexionDB.Conexion.Conectar())
            {
                string query = @"SELECT m.idMulta, u.nombre + ' ' + u.apellido AS Usuario, 
                                 m.monto AS Monto, m.fecha AS Fecha, m.causa AS Causa
                                 FROM Multa m
                                 INNER JOIN Prestamo p ON p.idPrestamo = m.id_prestamo
                                 INNER JOIN Usuario u ON u.idUsuario = p.id_usuario";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool InsertarMulta()
        {
            using (SqlConnection con = ConexionDB.Conexion.Conectar())
            {
                string query = @"INSERT INTO Multa (fecha, monto, causa, id_prestamo)
                                 VALUES (@fecha, @monto, @causa, @id_prestamo)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@fecha", Fecha);
                cmd.Parameters.AddWithValue("@monto", Monto);
                cmd.Parameters.AddWithValue("@causa", Causa);
                cmd.Parameters.AddWithValue("@id_prestamo", IdPrestamo);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}

