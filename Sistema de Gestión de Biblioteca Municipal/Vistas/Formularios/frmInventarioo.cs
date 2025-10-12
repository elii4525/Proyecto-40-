using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Modelos.Entidades;

namespace Vistas.Formularios
{
    public partial class frmInventarioo : Form
    {
        public frmInventarioo()
        {
            InitializeComponent();
        }

        private void frmInventarioo_Load(object sender, EventArgs e)
        {
            // Cargar todos los combos y vistas al iniciar
            CargarEditoriales();
            CargarAutores();
            CargarCategorias();
            MostrarLibros();
            MostrarEditoriales();
            VerLibros();
        }

        private void CargarEditoriales()
        {
            cbEditorial.DataSource = Editorial.CargarEditoriales();
            cbEditorial.DisplayMember = "Nombre";
            cbEditorial.ValueMember = "Código";
        }

        private void CargarAutores()
        {
            cbAutor.DataSource = Autor.CargarAutores();
            cbAutor.DisplayMember = "Nombre";
            cbAutor.ValueMember = "Código";
            dgvAutor.DataSource = null;
            dgvAutor.DataSource = Autor.CargarAutores();
        }

        private void CargarCategorias()
        {
            cbCategorias.DataSource = Categoria.CargarCategorias();
            cbCategorias.DisplayMember = "Nombre";
            cbCategorias.ValueMember = "Código";

            dgvCategorias.DataSource = null;
            dgvCategorias.DataSource = Categoria.CargarCategorias();

            dgvCategoria1.DataSource = null;
            dgvCategoria1.DataSource = Categoria.CargarCategorias();
        }
        

        // ===========================
        // ====== MOSTRAR DATOS ======
        // ===========================

        private void MostrarLibros()
        {
            try
            {
                SqlConnection con = Modelos.ConexionDB.Conexion.Conectar();
                string query = "SELECT * FROM CargaLibros"; // Vista de tu BD
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvLibrosVer.DataSource = dt;
                dgvLibros.DataSource = dt;
                dgvActualizarLi.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar libros: " + ex.Message);
            }
        }

        private void MostrarEditoriales()
        {
            dgvEditorial.DataSource = null;
            dgvEditorial.DataSource = Editorial.CargarEditoriales();

            dgvEditorial1.DataSource = null;
            dgvEditorial1.DataSource = Editorial.CargarEditoriales();
        }

        private void VerLibros()
        {
            dgvLibrosVer.DataSource = null;
            dgvLibrosVer.DataSource = Libro.CargarLibros();
        }

        // ===========================
        // ====== INSERTAR DATOS =====
        // ===========================

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtISBN.Text) ||
                    string.IsNullOrWhiteSpace(txtTitulo.Text) ||
                    string.IsNullOrWhiteSpace(txtPaginas.Text) ||
                    string.IsNullOrWhiteSpace(txtStock.Text))
                {
                    MessageBox.Show("Por favor, completa todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Libro l = new Libro();
                l.Isbn = txtISBN.Text.Trim();
                l.Titulo = txtTitulo.Text.Trim();
                l.FechaPublicacion = dtpFechaIng.Value;
                l.Paginas = int.Parse(txtPaginas.Text);
                l.Stock = int.Parse(txtStock.Text);
                l.IdAutor = Convert.ToInt32(cbAutor.SelectedValue);
                l.IdEditorial = Convert.ToInt32(cbEditorial.SelectedValue);
                l.IdCategoria = Convert.ToInt32(cbCategorias.SelectedValue);

                if (l.InsertarLibro())
                {
                    MessageBox.Show("Libro registrado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MostrarLibros();
                    VerLibros();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar el libro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar libro: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInsertarEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtNombreEditorial.Text))
                {
                    MessageBox.Show("No se puede agregar un campo vacío", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    Editorial m = new Editorial();
                    m.Nombre = txtNombreEditorial.Text.Trim();

                    if (m.InsertarEditorial())
                    {
                        txtNombreEditorial.Clear();
                        MessageBox.Show("El registro fue exitoso", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MostrarEditoriales();
                        CargarEditoriales(); 
                    }
                    else
                    {
                        MessageBox.Show("No se pudo añadir la editorial.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar editorial: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInsertarCat_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtNombreCategoria.Text))
                {
                    MessageBox.Show("Debe escribir un nombre de categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Categoria c = new Categoria();
                c.NombreCategoria = txtNombreCategoria.Text.Trim();

                if (c.Insertar())
                {
                    MessageBox.Show("Categoría registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtNombreCategoria.Clear();
                    CargarCategorias();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar categoría: " + ex.Message);
            }
        }

        private void btnInsertarAutor_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtNombre.Text)||string.IsNullOrEmpty(txtApellido.Text)||string.IsNullOrEmpty(txtNacionalidad.Text))
                {
                    MessageBox.Show("No deje campos vacios.", "Aviso", MessageBoxButtons.OK);
                    return;
                }

                Autor c = new Autor();
                c.Nombre = txtNombre.Text.Trim();
                c.Apellido = txtApellido.Text.Trim();
                c.FechaNacimiento = dtpFechaNacimiento.Value;
                c.Nacionalidad = txtNacionalidad.Text.Trim();

                if(c.Insertar())
                {
                    MessageBox.Show("Autor registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtNombre.Clear();
                    txtApellido.Clear();
                    txtNacionalidad.Clear();
                    CargarAutores();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar el autor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar autor: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string titulo = txtBuscar.Text.Trim();

                if (string.IsNullOrEmpty(titulo))
                {
                    MessageBox.Show("Por favor ingresa un título para buscar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    VerLibros();
                    return;
                }

                DataTable resultados = Libro.BuscarLibro(titulo);


                if (resultados != null && resultados.Rows.Count > 0)
                {
                    dgvLibrosVer.DataSource = null;
                    dgvLibrosVer.Rows.Clear();
                    dgvLibrosVer.Columns.Clear();
                    dgvLibrosVer.Refresh();
                    dgvLibrosVer.DataSource = resultados;
                    dgvLibrosVer.AutoResizeColumns();
                }
                else
                {
                    MessageBox.Show("No se encontraron libros con ese título.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvLibros.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al realizar la búsqueda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarB_Click(object sender, EventArgs e)
        {
            VerLibros();
            txtBuscar.Clear();
        }


        private void btnEliminarEditorials_Click(object sender, EventArgs e)
        {
            if (dgvEditorial.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvEditorial.CurrentRow.Cells["Código"].Value);
                string nombre = dgvEditorial.CurrentRow.Cells["Nombre"].Value.ToString();

                DialogResult confirmar = MessageBox.Show(
                    $"¿Deseas eliminar la editorial '{nombre}'?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmar == DialogResult.Yes)
                {
                    Editorial editorial = new Editorial();
                    if (editorial.EliminarEditorial(id))
                    {
                        MessageBox.Show("Editorial eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MostrarEditoriales(); 
                        CargarEditoriales();  
                        VerLibros();
                        MostrarLibros();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar la editorial.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminarCategoria_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["Código"].Value);
                string nombre = dgvCategorias.CurrentRow.Cells["Nombre"].Value.ToString();

                DialogResult confirmar = MessageBox.Show(
                    $"¿Deseas eliminar la categoría '{nombre}'?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmar == DialogResult.Yes)
                {
                    Categoria categoria = new Categoria();
                    if (categoria.EliminarCategoria(id))
                    {
                        MessageBox.Show("Categoría eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarCategorias(); // Refresca el DataGridView y ComboBox
                        VerLibros();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnActualizarL_Click(object sender, EventArgs e)
        {
            if (dgvActualizarLi.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvActualizarLi.CurrentRow.Cells["Código"].Value);
                string titulo = dgvActualizarLi.CurrentRow.Cells["Título"].Value.ToString();

                if (int.TryParse(txtStockNuevo.Text, out int nuevoStock) && nuevoStock >= 0)
                {
                    Libro libro = new Libro();
                    if (libro.ActualizarStock(id, nuevoStock))
                    {
                        MessageBox.Show($"Stock del libro '{titulo}' actualizado correctamente.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        MostrarLibros();
                        VerLibros();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Ingrese un valor de stock válido (entero y mayor o igual a 0).",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un libro de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminarL_Click(object sender, EventArgs e)
        {
            if (dgvLibrosVer.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvLibrosVer.CurrentRow.Cells["Código"].Value);
                string titulo = dgvLibrosVer.CurrentRow.Cells["Título"].Value.ToString();

                DialogResult confirmar = MessageBox.Show(
                    $"¿Deseas eliminar el libro '{titulo}'?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmar == DialogResult.Yes)
                {
                    Libro libro = new Libro();
                    if (libro.EliminarLibro(id))
                    {
                        MessageBox.Show("Libro eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        MostrarLibros(); // Refresca el DataGridView
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el libro.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEliminarA_Click(object sender, EventArgs e)
        {
            if (dgvAutor.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvAutor.CurrentRow.Cells["Código"].Value);
                string nombre = dgvAutor.CurrentRow.Cells["Nombre"].Value.ToString();

                DialogResult confirmar = MessageBox.Show(
                    $"¿Deseas eliminar al autor '{nombre}' y todos sus libros?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmar == DialogResult.Yes)
                {
                    Autor autor = new Autor();
                    if (autor.EliminarAutor(id))
                    {
                        MessageBox.Show("Autor eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarAutores(); // Refresca el DataGridView
                        MostrarLibros();  // Refresca los libros si alguno fue eliminado
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el autor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvActualizarLi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                int stockActual = Convert.ToInt32(dgvActualizarLi.CurrentRow.Cells["stock"].Value);
                txtStockNuevo.Text = stockActual.ToString();
            }
        }
    }
}
