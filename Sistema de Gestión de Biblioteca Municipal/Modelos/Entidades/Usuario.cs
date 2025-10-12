using System;
using System.Data.SqlClient;
using Modelos.ConexionDB;

namespace Modelos.Entidades
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DUI { get; set; }
        public DateTime FechaDeNacimiento { get; set; }
        public string Direccion { get; set; }
        public string Correo { get; set; }
        public string Contrasena { get; set; }
        public int CantidadPrestamos { get; set; }
        public int IdRol { get; set; }

        // Método para generar contraseña aleatoria de 6 dígitos
        public static string GenerarContrasena()
        {
            Random rnd = new Random();
            return rnd.Next(100000, 999999).ToString();
        }

        // Insertar usuario en la BD
        public bool InsertarUsuario()
        {
            using (SqlConnection con = Conexion.Conectar())
            {
                string query = @"INSERT INTO Usuario (nombre, apellido, dui, fechaDeNacimiento, direccion, correo, contraseña, cantidadPrestamos, id_rol)
                                 VALUES (@nombre, @apellido, @dui, @fechaNacimiento, @direccion, @correo, @contrasena, @cantidadPrestamos, @idRol)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", Nombre);
                cmd.Parameters.AddWithValue("@apellido", Apellido ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@dui", DUI ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@fechaNacimiento", FechaDeNacimiento);
                cmd.Parameters.AddWithValue("@direccion", Direccion ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@correo", Correo ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@contrasena", Contrasena ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@cantidadPrestamos", CantidadPrestamos);
                cmd.Parameters.AddWithValue("@idRol", IdRol);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
