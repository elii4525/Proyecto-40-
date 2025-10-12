using System;
using System.Data.SqlClient;

namespace Modelos.Entidades
{
    public class Devolucion
    {
        public int IdDevolucion { get; set; }
        public int IdPrestamo { get; set; }
        public DateTime Fecha { get; set; }
        public string Causa { get; set; }
        public string EstadoEntrega { get; set; }

        public bool InsertarDevolucion()
        {
            using (SqlConnection conexion = ConexionDB.Conexion.Conectar())
            {
                string query = @"INSERT INTO Devolucion (idPrestamo, fecha, causa, estadoEntrega)
                                 VALUES (@idPrestamo, @fecha, @causa, @estadoEntrega)";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@idPrestamo", IdPrestamo);
                cmd.Parameters.AddWithValue("@fecha", Fecha);
                cmd.Parameters.AddWithValue("@causa", Causa);
                cmd.Parameters.AddWithValue("@estadoEntrega", EstadoEntrega);

                int filas = cmd.ExecuteNonQuery();

                // También puedes actualizar el estado del préstamo si se desea
                SqlCommand cmd2 = new SqlCommand("UPDATE Prestamo SET estado = 'Devuelto' WHERE idPrestamo = @idPrestamo", conexion);
                cmd2.Parameters.AddWithValue("@idPrestamo", IdPrestamo);
                cmd2.ExecuteNonQuery();

                // Y sumar stock al libro correspondiente
                SqlCommand cmd3 = new SqlCommand(@"
                    UPDATE Libro 
                    SET stock = stock + 1
                    WHERE idLibro IN (SELECT idLibro FROM DetallePrestamo WHERE idPrestamo = @idPrestamo)", conexion);
                cmd3.Parameters.AddWithValue("@idPrestamo", IdPrestamo);
                cmd3.ExecuteNonQuery();

                return filas > 0;
            }
        }
    }
}

