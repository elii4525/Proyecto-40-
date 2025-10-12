using Modelos.Entidades;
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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtCorreo.Text) || string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                MessageBox.Show("Por favor ingrese su correo y contraseña.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string correo = txtCorreo.Text.Trim();
            string contrasena = txtContraseña.Text.Trim();

            try
            {
                using (SqlConnection con = new SqlConnection("TU_CADENA_DE_CONEXION"))
                {
                    con.Open();

                    // Consulta para verificar credenciales y obtener rol
                    string query = @"
                        SELECT u.contraseña, r.nombreRol 
                        FROM Usuario u
                        INNER JOIN Rol r ON r.idRol = u.id_rol
                        WHERE u.correo = @correo";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@correo", correo);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string passwordBD = reader["contraseña"].ToString();
                        string rol = reader["nombreRol"].ToString();

                        // Validar contraseña (si está en texto plano)
                        // Si usas BCrypt, reemplaza esta línea por:
                        // bool valido = BCrypt.Net.BCrypt.Verify(contrasena, passwordBD);
                        bool valido = passwordBD == contrasena;

                        if (valido)
                        {
                            MessageBox.Show("Inicio de sesión exitoso.", "Bienvenido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            if (rol == "Administrador")
                            {
                                frmMenu menu = new frmMenu();
                                menu.Show();
                                this.Hide();
                            }
                            else if (rol == "Bibliotecario")
                            {
                                frmMenuUsuario menu = new frmMenuUsuario();
                                menu.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Los usuarios normales no tienen acceso al sistema.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Contraseña incorrecta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("El correo no está registrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar sesión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



    }
}
