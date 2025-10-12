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
    public class Editorial
    {
        private int idEditorial;
        private string nombre;

        public int IdEditorial { get => idEditorial; set => idEditorial = value; }
        public string Nombre { get => nombre; set => nombre = value; }

        public static DataTable CargarEditoriales()
        {
            SqlConnection con = Conexion.Conectar();
            string comando = "Select idEditorial as Código, nombre as Nombre from Editorial";
            SqlDataAdapter add = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            add.Fill(dt);
            return dt;
        }

        public bool EliminarEditorial(int idEditorial)
        {
            try
            {
                using (SqlConnection con = Conexion.Conectar())
                {
                    string query = "DELETE FROM Editorial WHERE idEditorial = @id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", idEditorial);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la editorial: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public bool InsertarEditorial()
        {
            try
            {
                SqlConnection con = Conexion.Conectar();
                {
                    string query = "INSERT INTO Editorial (nombre) VALUES (@nombre)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@nombre", Nombre);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar editorial: " + ex.Message);
                return false;
            }
        }

    }
}
