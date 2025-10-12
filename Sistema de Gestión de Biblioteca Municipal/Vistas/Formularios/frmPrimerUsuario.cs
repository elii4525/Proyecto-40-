using Modelos.ConexionDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vistas.Formularios
{
    public partial class frmPrimerUsuario : Form
    {
        public frmPrimerUsuario()
        {
            InitializeComponent();
        }

        private void frmPrimerUsuario_Load(object sender, EventArgs e)
        {
            // Solo muestar el rol "Administrador" en el ComboBox
            cbRol.Items.Clear();
            cbRol.Items.Add("Administrador");
            cbRol.SelectedIndex = 0;

            // Limitar fechas: solo mayores de 18 años
            dtpFecha.MaxDate = DateTime.Now.AddYears(-18);
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtDui.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                MessageBox.Show("Complete todos los campos obligatorios.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // dtp
            int edad = DateTime.Now.Year - dtpFecha.Value.Year;
            if (dtpFecha.Value.Date > DateTime.Now.AddYears(-edad)) edad--;

            if (edad < 18)
            {
                MessageBox.Show("El usuario debe tener al menos 18 años.", "Edad inválida",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Insert
            try
            {
                using (SqlConnection con = Conexion.Conectar())
                {
                    if (con == null || con.State != ConnectionState.Open)
                    {
                        MessageBox.Show("No se pudo establecer conexión con la base de datos.",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    using (SqlCommand cmd = new SqlCommand("sp_insertarPrimerUsuario", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@apellido", txtApellido.Text.Trim());
                        cmd.Parameters.AddWithValue("@dui", txtDui.Text.Trim());
                        cmd.Parameters.AddWithValue("@fechaDeNacimiento", dtpFecha.Value.Date);
                        cmd.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());
                        cmd.Parameters.AddWithValue("@contraseña", txtContraseña.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Administrador creado correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Mostrar el menu
                frmMenu menu = new frmMenu();
                menu.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear el usuario: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    
}
