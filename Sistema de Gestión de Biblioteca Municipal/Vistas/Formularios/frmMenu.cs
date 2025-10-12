using System;
using System.Collections.Generic;
using System.ComponentModel;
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

        private void btnInventario_Click(object sender, EventArgs e)
        {
            MostrarInv();

        }

        private void MostrarInv()
        {
            pnlContenedor.Controls.Clear(); //Limpia lo que haya antes

            //Crear la instancia
            frmInventarioo inventario = new frmInventarioo();

            //La propiedad TopLevel basicamente es la que permite que los form sean independientes
            //Al ser false, se le quita como esa independencia y le permite ser un control mas dentro 
            //de un panel, un groupBox y asi. Siginifica que ya no puede moverse ni tiene esos controles
            //que una ventana normal tiene.
            inventario.TopLevel = false;
            inventario.FormBorderStyle = FormBorderStyle.None;
            inventario.Dock = DockStyle.Fill;    //Para que ocupe todo el panel.

            //Añado el form inventDit al panel contenedor
            pnlContenedor.Controls.Add(inventario);
            inventario.Show(); //Ya se muestra el formulario

            //Cambia los colores para el panel activo
            btnInventario.BackColor = Color.White;

            //Cambia los colores de los otros
            btnPrestamos.BackColor = Color.FromArgb(255, 192, 128);
            btnUsuario.BackColor = Color.FromArgb(255, 192, 128);
        }

        private void MostrarDYP()
        {
            frmDevolucionYPrestamo devo = new frmDevolucionYPrestamo();

            devo.TopLevel = false;
            devo.FormBorderStyle = FormBorderStyle.None;
            devo.Dock = DockStyle.Fill;   

           
            pnlContenedor.Controls.Add(devo);
            devo.Show(); 

            //Cambia los colores para el panel activo
            btnPrestamos.BackColor = Color.White;

            //Cambia los colores de los otros
            btnInventario.BackColor = Color.FromArgb(255, 192, 128);
            btnUsuario.BackColor = Color.FromArgb(255, 192, 128);
        }

        private void MostrarUsuario()
        {
            frmUsuario us = new frmUsuario();

            us.TopLevel = false;
            us.FormBorderStyle = FormBorderStyle.None;
            us.Dock = DockStyle.Fill;


            pnlContenedor.Controls.Add(us);
            us.Show();

            //Cambia los colores para el panel activo
            btnUsuario.BackColor = Color.White;

            //Cambia los colores de los otros
            btnInventario.BackColor = Color.FromArgb(255, 192, 128);
            btnPrestamos.BackColor = Color.FromArgb(255, 192, 128);
        }

        private void btnPrestamos_Click(object sender, EventArgs e)
        {
            MostrarDYP();
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            MostrarUsuario();
        }

        private void frmMenu_Load(object sender, EventArgs e)
        {
            MostrarInv();
        }
    }
}
