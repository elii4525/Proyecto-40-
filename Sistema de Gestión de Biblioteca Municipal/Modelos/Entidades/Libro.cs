using Modelos.ConexionDB;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.Entidades
{
    public class Libro
    {
        private int idLibro;
        private string titulo;
        private string isbn;
        private int paginas;
        private DateTime fechaPublicacion;

        public static DataTable CargarCategorias()
        {
            SqlConnection con = Conexion.Conectar();
            string comando = "Select *from CargaLibros;";
            SqlDataAdapter add = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            add.Fill(dt);
            return dt;
        }
    }
}
