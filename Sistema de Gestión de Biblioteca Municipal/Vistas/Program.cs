using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Vistas.Formularios;

namespace Vistas
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            string cadenaConexion = "Data Source = Lenovo\\SQLEXPRESS; Initial Catalog = SGBM2AS; Integrated Security = True";

            try
            {
                using (SqlConnection con = new SqlConnection(cadenaConexion))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("sp_existeUsuario", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    int total = Convert.ToInt32(cmd.ExecuteScalar());

                    if (total == 0)
                    {
                        // No hay admin → crear primer usuario
                        Application.Run(new frmPrimerUsuario());
                    }
                    else
                    {
                        // Ya existe admin → ir al login
                        Application.Run(new frmLogin());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
