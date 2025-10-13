using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using BCrypt.Net;
using Modelos.ConexionDB;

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
            string correo = txtCorreo.Text.Trim();
            string contrasena = txtContraseña.Text;

            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(contrasena))
            {
                MessageBox.Show("Por favor, completa todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conexion = Conexion.Conectar())
            {
                string query = @"SELECT u.contraseña, r.nombreRol 
                                 FROM Usuario u 
                                 INNER JOIN Rol r ON r.idRol = u.id_rol 
                                 WHERE u.correo = @correo";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@correo", correo);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string passwordBD = reader["contraseña"].ToString();
                    string rol = reader["nombreRol"].ToString();
                    bool valido = false;

                    try
                    {
                        // Caso 1: Contraseña encriptada con BCrypt
                        valido = BCrypt.Net.BCrypt.Verify(contrasena, passwordBD);
                    }
                    catch
                    {
                        // Caso 2: Contraseña no encriptada (texto plano)
                        valido = passwordBD == contrasena;
                    }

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
                    MessageBox.Show("Correo no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
