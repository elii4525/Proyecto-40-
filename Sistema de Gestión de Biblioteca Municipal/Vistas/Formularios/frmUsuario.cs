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
using Modelos.ConexionDB;
using Modelos.Entidades;

namespace Vistas.Formularios
{
    public partial class frmUsuario : Form
    {
        public frmUsuario()
        {
            InitializeComponent();
        }

        // =========================
        // Empleados (Bibliotecarios)
        // =========================
        private void btnAgregarEmpleado_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreEmpleado.Text) ||
                string.IsNullOrWhiteSpace(txtApellidoEmpleado.Text) ||
                string.IsNullOrWhiteSpace(txtDUIEmpleado.Text) ||
                string.IsNullOrWhiteSpace(txtCorreoEmpleado.Text))
            {
                MessageBox.Show("Complete todos los campos obligatorios.");
                return;
            }

            Usuario u = new Usuario()
            {
                Nombre = txtNombreEmpleado.Text.Trim(),
                Apellido = txtApellidoEmpleado.Text.Trim(),
                DUI = txtDUIEmpleado.Text.Trim(),
                FechaDeNacimiento = dtpFechaNacimientoEmpleado.Value,
                Direccion = txtDireccionEmpleado.Text.Trim(),
                Correo = txtCorreoEmpleado.Text.Trim(),
                Contrasena = Usuario.GenerarContrasena(),
                CantidadPrestamos = 0,
                IdRol = 2 // Bibliotecario
            };

            if (u.InsertarUsuario())
            {
                MessageBox.Show($"Bibliotecario registrado con éxito.\nContraseña generada: {u.Contrasena}");
                CargarEmpleados();
                LimpiarCamposEmpleado();
            }
            else
            {
                MessageBox.Show("Error al registrar el bibliotecario.");
            }
        }

        private void CargarEmpleados()
        {
            using (SqlConnection con = Conexion.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT idUsuario, nombre, apellido, dui, fechaDeNacimiento, direccion, correo FROM Usuario WHERE id_rol = 2", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEmpleados.DataSource = dt;
            }
        }

        private void LimpiarCamposEmpleado()
        {
            txtNombreEmpleado.Clear();
            txtApellidoEmpleado.Clear();
            txtDUIEmpleado.Clear();
            txtDireccionEmpleado.Clear();
            txtCorreoEmpleado.Clear();
            dtpFechaNacimientoEmpleado.Value = DateTime.Now;
        }

        // =========================
        // Usuarios (Clientes)
        // =========================
        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtDUIUsuario.Text))
            {
                MessageBox.Show("Complete todos los campos obligatorios.");
                return;
            }

            Usuario u = new Usuario()
            {
                Nombre = txtNombreUsuario.Text.Trim(),
                Apellido = "", // Opcional
                DUI = txtDUIUsuario.Text.Trim(),
                FechaDeNacimiento = dtpFechaNacimientoUsuario.Value,
                Direccion = "",
                Correo = "",
                Contrasena = "",
                CantidadPrestamos = 0,
                IdRol = 3 // Usuario
            };

            if (u.InsertarUsuario())
            {
                MessageBox.Show("Usuario registrado correctamente.");
                CargarUsuarios();
                LimpiarCamposUsuario();
            }
            else
            {
                MessageBox.Show("Error al registrar el usuario.");
            }
        }

        private void CargarUsuarios()
        {
            using (SqlConnection con = Conexion.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT idUsuario, nombre, dui, fechaDeNacimiento FROM Usuario WHERE id_rol = 3", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUsuarios.DataSource = dt;
            }
        }

        private void LimpiarCamposUsuario()
        {
            txtNombreUsuario.Clear();
            txtDUIUsuario.Clear();
            dtpFechaNacimientoUsuario.Value = DateTime.Now;
        }

        private void frmUsuario_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
            CargarUsuarios();
        }
    }
}
