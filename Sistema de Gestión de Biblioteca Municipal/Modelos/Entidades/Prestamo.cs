using System;
using System.Data;
using System.Data.SqlClient;
using Modelos.ConexionDB;

namespace Modelos.Entidades
{
    public class Prestamo
    {
        public int IdPrestamo { get; set; }
        public string Duracion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaEntrega { get; set; }
        public int IdUsuario { get; set; }

        public static DataTable MostrarPrestamos()
        {
            using (SqlConnection con = ConexionDB.Conexion.Conectar())
            {
                string query = @"SELECT p.idPrestamo, u.nombre + ' ' + u.apellido AS Usuario,
                                 p.fechaInicio AS [Fecha Inicio], p.fechaEntrega AS [Fecha Entrega], p.duracion AS Duración
                                 FROM Prestamo p
                                 INNER JOIN Usuario u ON u.idUsuario = p.id_usuario";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool InsertarPrestamo()
        {
            using (SqlConnection con = Conexion.Conectar())
            {
                string query = @"INSERT INTO Prestamo (duracion, fechaInicio, fechaEntrega, id_usuario)
                                 VALUES (@duracion, @fechaInicio, @fechaEntrega, @id_usuario)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@duracion", Duracion);
                cmd.Parameters.AddWithValue("@fechaInicio", FechaInicio);
                cmd.Parameters.AddWithValue("@fechaEntrega", FechaEntrega);
                cmd.Parameters.AddWithValue("@id_usuario", IdUsuario);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}

