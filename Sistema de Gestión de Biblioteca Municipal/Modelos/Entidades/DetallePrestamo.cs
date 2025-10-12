using System.Data.SqlClient;
using Modelos.ConexionDB;

namespace Modelos.Entidades
{
    public class DetallePrestamo
    {
        public int IdLibro { get; set; }
        public int IdPrestamo { get; set; }
        public int CantidadLibro { get; set; }
        public string EstadoLibro { get; set; }

        public bool InsertarDetallePrestamo()
        {
            using (SqlConnection con = Conexion.Conectar())
            {
                string query = @"INSERT INTO DetallePrestamo (id_libro, id_Prestamo, cantidadLibro, estadoLibro)
                                 VALUES (@id_libro, @id_Prestamo, @cantidadLibro, @estadoLibro)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id_libro", IdLibro);
                cmd.Parameters.AddWithValue("@id_Prestamo", IdPrestamo);
                cmd.Parameters.AddWithValue("@cantidadLibro", CantidadLibro);
                cmd.Parameters.AddWithValue("@estadoLibro", EstadoLibro);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
