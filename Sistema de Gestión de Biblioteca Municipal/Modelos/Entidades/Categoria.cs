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
    public class Categoria
    {
        private int idCategoria;
        private string nombreCategoria;

        public int IdCategoria { get => idCategoria; set => idCategoria = value; }
        public string NombreCategoria { get => nombreCategoria; set => nombreCategoria = value; }

        public static DataTable CargarCategorias()
        {
            SqlConnection con = Conexion.Conectar();
            string comando = "Select idCategoria as Código, nombreCategoria as Nombre from Categoria";
            SqlDataAdapter add = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            add.Fill(dt);
            return dt;
        }

        public bool EliminarCategoria(int idCategoria)
        {
            try
            {
                using (SqlConnection con = Conexion.Conectar())
                {
                    string query = "DELETE FROM Categoria WHERE idCategoria = @id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", idCategoria);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    return filasAfectadas > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la categoría: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        public static DataTable Mostrar()
        {
            try
            {
                SqlConnection con = Conexion.Conectar();
                {
                    string query = "SELECT idCategoria AS Código, nombreCategoria AS Nombre FROM Categoria";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message);
                return null;
            }
        }

        public bool Insertar()
        {
            try
            {
                SqlConnection con = Conexion.Conectar();
                {
                    string query = "INSERT INTO Categoria (nombreCategoria) VALUES (@nombre)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@nombre", NombreCategoria);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar categoría: " + ex.Message);
                return false;
            }
        }
    }
}
