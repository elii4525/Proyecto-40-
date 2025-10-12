using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Modelos;
using Modelos.ConexionDB;
using Modelos.Entidades;

namespace Vistas.Formularios
{
    public partial class frmDevolucionYPrestamo : Form
    {
        private bool cargando = false;

        public frmDevolucionYPrestamo()
        {
            InitializeComponent();
        }

        private void frmDevolucionYPrestamo_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
            CargarLibros();
            CargarPrestamos();
            CargarMultas();
            CargarDevoluciones();
        }

        // ---------------------------
        // CARGA DE DATOS
        // ---------------------------

        private void CargarUsuarios()
        {
            using (SqlConnection con = Conexion.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT idUsuario, nombre + ' ' + apellido AS Usuario FROM Usuario", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Para préstamos
                cmbUsuarios.DisplayMember = "Usuario";
                cmbUsuarios.ValueMember = "idUsuario";
                cmbUsuarios.DataSource = dt.Copy();
                cmbUsuarios.SelectedIndex = -1;

                // Para multas
                cmbUsuario.DisplayMember = "Usuario";
                cmbUsuario.ValueMember = "idUsuario";
                cmbUsuario.DataSource = dt.Copy();
                cmbUsuario.SelectedIndex = -1;

                // Para devoluciones
                cmbUsuarioss.DisplayMember = "Usuario";
                cmbUsuarioss.ValueMember = "idUsuario";
                cmbUsuarioss.DataSource = dt.Copy();
                cmbUsuarioss.SelectedIndex = -1;
            }
        }

        private void CargarLibros()
        {
            using (SqlConnection con = Conexion.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT idLibro, titulo FROM Libro", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Prestamos
                cmbLibros.DisplayMember = "titulo";
                cmbLibros.ValueMember = "idLibro";
                cmbLibros.DataSource = dt.Copy();

                // Multas (no usa libros)

                // Devoluciones
                cmbLibross.DisplayMember = "titulo";
                cmbLibross.ValueMember = "idLibro";
                cmbLibross.DataSource = dt.Copy();
            }
        }

        private void CargarPrestamos()
        {
            using (SqlConnection con = Conexion.Conectar())
            {
                string query = @"SELECT p.idPrestamo, 
                                        u.nombre + ' ' + u.apellido AS Usuario,
                                        p.fechaInicio AS [Fecha Inicio], 
                                        p.fechaEntrega AS [Fecha Entrega], 
                                        p.duracion AS Duración
                                 FROM Prestamo p
                                 INNER JOIN Usuario u ON u.idUsuario = p.id_usuario";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPrestamos.DataSource = dt;
            }
        }

        private void CargarMultas()
        {
            using (SqlConnection con = Conexion.Conectar())
            {
                string query = @"SELECT m.idMulta, 
                                        u.nombre + ' ' + u.apellido AS Usuario, 
                                        m.monto AS Monto, 
                                        m.fecha AS Fecha, 
                                        m.causa AS Causa
                                 FROM Multa m
                                 INNER JOIN Prestamo p ON p.idPrestamo = m.id_prestamo
                                 INNER JOIN Usuario u ON u.idUsuario = p.id_usuario";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMultasAsignadas.DataSource = dt;
            }
        }

        private void CargarDevoluciones()
        {
            using (SqlConnection con = Conexion.Conectar())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM CargaDevoluciones", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDevolucionesUsuarios.DataSource = dt;
            }
        }

        // ---------------------------
        // GESTIONAR PRÉSTAMOS
        // ---------------------------

        private void btnAsignarPrestamo_Click(object sender, EventArgs e)
        {
            if (cmbUsuarios.SelectedValue == null ||
                cmbLibros.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtDuracion.Text))
            {
                MessageBox.Show("Debe completar todos los campos del préstamo.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpFechaDeEntrega.Value <= dttpFechaDeInicio.Value)
            {
                MessageBox.Show("La fecha de entrega debe ser posterior a la fecha de inicio.");
                return;
            }

            Prestamo p = new Prestamo()
            {
                IdUsuario = Convert.ToInt32(cmbUsuarios.SelectedValue),
                FechaInicio = dttpFechaDeInicio.Value,
                FechaEntrega = dtpFechaDeEntrega.Value,
                Duracion = txtDuracion.Text.Trim()
            };

            if (p.InsertarPrestamo())
            {
                int idPrestamo = ObtenerUltimoIdPrestamo();
                DetallePrestamo dp = new DetallePrestamo()
                {
                    IdPrestamo = idPrestamo,
                    IdLibro = Convert.ToInt32(cmbLibros.SelectedValue),
                    CantidadLibro = (int)nudCantidad.Value,
                    EstadoLibro = clbEstado.CheckedItems.Contains("Bueno") ? "Bueno" : "Dañado"
                };
                dp.InsertarDetallePrestamo();

                MessageBox.Show("Préstamo registrado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarPrestamos();
            }
            else
            {
                MessageBox.Show("Error al registrar el préstamo.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ObtenerUltimoIdPrestamo()
        {
            using (SqlConnection con = Conexion.Conectar())
            {
                SqlCommand cmd = new SqlCommand("SELECT MAX(idPrestamo) FROM Prestamo", con);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void cmbUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargando) return;
            if (cmbUsuarios.SelectedValue == null) return;
            if (cmbUsuarios.SelectedValue is DataRowView) return;

            CargarPrestamosUsuario(Convert.ToInt32(cmbUsuarios.SelectedValue));
        }

        private void CargarPrestamosUsuario(int idUsuario)
        {
            cargando = true;
            using (SqlConnection con = Conexion.Conectar())
            {
                string query = "SELECT idPrestamo FROM Prestamo WHERE id_usuario = @id";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@id", idUsuario);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbPrestamo.DataSource = dt;
                cmbPrestamo.DisplayMember = "idPrestamo";
                cmbPrestamo.ValueMember = "idPrestamo";
                cmbPrestamo.SelectedIndex = -1;
            }
            cargando = false;
        }

        // ---------------------------
        // GESTIONAR MULTAS
        // ---------------------------

        private void btnAsignarMultas_Click(object sender, EventArgs e)
        {
            if (cmbUsuario.SelectedValue == null || cmbPrestamo.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar usuario y préstamo.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtMonto.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Monto inválido."); return;
            }

            if (string.IsNullOrWhiteSpace(txtCausa.Text))
            {
                MessageBox.Show("Debe ingresar la causa de la multa."); return;
            }

            Multa m = new Multa()
            {
                Fecha = dtpFecha.Value,
                Monto = monto,
                Causa = txtCausa.Text.Trim(),
                IdPrestamo = Convert.ToInt32(cmbPrestamo.SelectedValue)
            };

            if (m.InsertarMulta())
            {
                MessageBox.Show("Multa registrada correctamente.");
                CargarMultas();
            }
            else
            {
                MessageBox.Show("Error al registrar la multa.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------
        // CONTROL DE DEVOLUCIONES
        // ---------------------------

        private void cmbUsuarioss_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUsuarioss.SelectedValue == null || cmbUsuarioss.SelectedValue is DataRowView)
                return;

            using (SqlConnection con = Conexion.Conectar())
            {
                string query = "SELECT idPrestamo FROM Prestamo WHERE id_usuario = @id";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@id", Convert.ToInt32(cmbUsuarioss.SelectedValue));
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Llenamos un combo independiente para devoluciones (NO el de libros)
                cmbPrestamo.DataSource = dt;
                cmbPrestamo.DisplayMember = "idPrestamo";
                cmbPrestamo.ValueMember = "idPrestamo";
                cmbPrestamo.SelectedIndex = -1;
            }
        }

        private void btnRegistrarDevolucion_Click(object sender, EventArgs e)
        {
            if (cmbUsuarioss.SelectedValue == null ||
                cmbPrestamo.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtCausaa.Text))
            {
                MessageBox.Show("Complete todos los campos de devolución.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (clbEstadoo.CheckedItems.Count == 0)
            {
                MessageBox.Show("Seleccione el estado del libro (Bueno o Dañado).", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string estado = clbEstadoo.CheckedItems.Contains("Bueno") ? "Bueno" : "Dañado";

            Devolucion d = new Devolucion()
            {
                Fecha = dtpFechaEntrega.Value,
                Causa = txtCausaa.Text.Trim(),
                EstadoEntrega = estado,
                IdPrestamo = Convert.ToInt32(cmbPrestamo.SelectedValue)
            };

            if (d.InsertarDevolucion())
            {
                MessageBox.Show("Devolución registrada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDevoluciones();
            }
            else
            {
                MessageBox.Show("Error al registrar la devolución.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------
        // BÚSQUEDA DE DEVOLUCIONES
        // ---------------------------

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombre = txtUsuario.Text.Trim();
            using (SqlConnection con = Conexion.Conectar())
            {
                string query = @"SELECT * FROM CargaDevoluciones WHERE Usuario LIKE '%' + @nombre + '%'";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@nombre", nombre);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDevolucionesUsuarios.DataSource = dt;
            }
        }
    }
}
