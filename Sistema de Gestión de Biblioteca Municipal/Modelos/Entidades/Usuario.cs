using Modelos.ConexionDB;
using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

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
            try
            {
                using (SqlConnection con = Conexion.Conectar())
                {
                    // Encriptar contraseña antes de guardar (si no está vacía)
                    string contrasenaHash = string.IsNullOrWhiteSpace(Contrasena)
                        ? null
                        : BCrypt.Net.BCrypt.HashPassword(Contrasena);

                    string query = @"INSERT INTO Usuario 
                (nombre, apellido, dui, fechaDeNacimiento, direccion, correo, contraseña, cantidadPrestamos, id_rol)
                VALUES (@nombre, @apellido, @dui, @fechaNacimiento, @direccion, @correo, @contrasena, @cantidadPrestamos, @idRol)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@nombre", Nombre);
                    cmd.Parameters.AddWithValue("@apellido", Apellido ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@dui", DUI ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechaNacimiento", FechaDeNacimiento);
                    cmd.Parameters.AddWithValue("@direccion", Direccion ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@correo", Correo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@contrasena", contrasenaHash ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@cantidadPrestamos", CantidadPrestamos);
                    cmd.Parameters.AddWithValue("@idRol", IdRol);

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al insertar usuario: {ex.Message}");
                return false;
            }


        }

        public int VerificarLogin(string correo, string clave)
        {
            using (SqlConnection conn = Conexion.Conectar())
            {
                string query = "SELECT contraseña, id_rol FROM Usuario WHERE correo = @correo";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@correo", correo);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string hashEnBaseDeDatos = reader["contraseña"].ToString();
                        int idRol = Convert.ToInt32(reader["id_rol"]);

                        if (BCrypt.Net.BCrypt.Verify(clave, hashEnBaseDeDatos))
                        {
                            return idRol; 
                        }
                    }
                }
            }

            return -1; 
        }
    }
}
