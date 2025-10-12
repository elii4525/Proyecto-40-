using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modelos.ConexionDB
{
    public class Conexion
    {
        //private static string servidor = "Orlando\\SQLEXPRESS";
        private static string servidor = "Lenovo\\SQLEXPRESS";
        private static string baseDatos = "SGBM2AS";

        public static SqlConnection Conectar()
        {
            try
            {
                string cadena = $"Data Source={servidor}; Initial Catalog={baseDatos}; Integrated Security=true;";

                SqlConnection con = new SqlConnection(cadena);
                con.Open();
                return con;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexion: " + ex.Message);
                return null;
            }
            
        }
    }
}
