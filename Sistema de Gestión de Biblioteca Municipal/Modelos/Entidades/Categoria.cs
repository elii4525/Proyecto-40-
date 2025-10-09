using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modelos.ConexionDB;

namespace Modelos.Entidades
{
    public class Categoria
    {
        private int idCategoria;
        private string nombreCategoria;

        public int IdCategoria { get => idCategoria; set => idCategoria = value; }
        public string NombreCategoria { get => nombreCategoria; set => nombreCategoria = value; }

        public static DataTable CargarCategorias()
        {
            SqlConnection con = Conexion.Conectar();
            string comando = "Select idCategoria as Código, nombreCategoria as Nombre from Categoria";
            SqlDataAdapter add = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            add.Fill(dt);
            return dt;
        }
    }
}
