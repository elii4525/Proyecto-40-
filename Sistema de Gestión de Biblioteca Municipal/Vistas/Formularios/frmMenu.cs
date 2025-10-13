using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vistas.Formularios
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        // 🔹 Método genérico para cargar cualquier formulario dentro del panel
        private void CargarFormulario(Form formulario)
        {
            pnlContenedor.Controls.Clear(); // Limpia el panel
            formulario.TopLevel = false; // Permite que el form actúe como control
            formulario.FormBorderStyle = FormBorderStyle.None; // Sin bordes
            formulario.Dock = DockStyle.Fill; // Que ocupe todo el panel
            pnlContenedor.Controls.Add(formulario);
            formulario.Show(); // Muestra el form
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            CargarFormulario(new frmInventarioo());
            CambiarColorActivo(btnInventario);
        }

        private void btnPrestamos_Click(object sender, EventArgs e)
        {
            CargarFormulario(new frmDevolucionYPrestamo());
            CambiarColorActivo(btnPrestamos);
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            CargarFormulario(new frmUsuario());
            CambiarColorActivo(btnUsuario);
        }

        // 🔹 Método para cambiar colores de los botones
        private void CambiarColorActivo(Button botonActivo)
        {
            // Colores base
            Color colorNormal = Color.FromArgb(255, 192, 128);
            Color colorActivo = Color.White;

            // Reiniciar todos los botones
            btnInventario.BackColor = colorNormal;
            btnPrestamos.BackColor = colorNormal;
            btnUsuario.BackColor = colorNormal;

            // Activar el seleccionado
            botonActivo.BackColor = colorActivo;
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            // Al iniciar, muestra el inventario por defecto
            CargarFormulario(new frmInventarioo());
            CambiarColorActivo(btnInventario);
        }
    }
}
