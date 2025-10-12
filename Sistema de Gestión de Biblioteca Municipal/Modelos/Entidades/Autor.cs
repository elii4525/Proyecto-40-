using Modelos.ConexionDB;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modelos.Entidades
{
    public class Autor
    {
        private int idAutor;
        private string nombre;
        private string apellido;
        private DateTime fechaNacimiento;
        private string nacionalidad;

        public int IdAutor { get => idAutor; set => idAutor = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public DateTime FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }
        public string Nacionalidad { get => nacionalidad; set => nacionalidad = value; }

        public static DataTable Mostrar()
        {
            SqlConnection con = Conexion.Conectar();
            {
                string query = @"SELECT idAutor AS Código, nombre AS Nombre, apellido AS Apellido,
                                 fechaNacimiento AS [Fecha Nacimiento], nacionalidad AS Nacionalidad
                                 FROM Autor";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable CargarAutores()
        {
            SqlConnection con = Conexion.Conectar();
            string comando = @"SELECT 
                            idAutor AS Código,
                            nombre AS Nombre,
                            apellido AS Apellido,
                            fechaNacimiento AS [Fecha de Nacimiento],
                            nacionalidad AS Nacionalidad
                         FROM Autor";
            SqlDataAdapter add = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            add.Fill(dt);
            return dt;
        }
        

        public bool Insertar()
        {
            try
            {
                SqlConnection con = Conexion.Conectar();
                {
                    string query = @"INSERT INTO Autor (nombre, apellido, fechaNacimiento, nacionalidad)
                                     VALUES (@nombre, @apellido, @fechaNacimiento, @nacionalidad)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@nombre", Nombre);
                    cmd.Parameters.AddWithValue("@apellido", Apellido);
                    cmd.Parameters.AddWithValue("@fechaNacimiento", FechaNacimiento);
                    cmd.Parameters.AddWithValue("@nacionalidad", Nacionalidad);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar autor: " + ex.Message);
                return false;
            }
        }


        public bool EliminarAutor(int idAutor)
        {
            try
            {
                using (SqlConnection con = Conexion.Conectar())
                {
                    string query = @"
                DELETE FROM Libro WHERE id_autor = @id;
                DELETE FROM Autor WHERE idAutor = @id;
            ";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", idAutor);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el autor: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


    }
}
