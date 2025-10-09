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
    public class Editorial
    {
        private int idEditorial;
        private string nombre;

        public int IdEditorial { get => idEditorial; set => idEditorial = value; }
        public string Nombre { get => nombre; set => nombre = value; }

        public static DataTable CargarEditoriales()
        {
            SqlConnection con = Conexion.Conectar();
            string comando = "Select idEditorial as Código, nombre as Nombre from Editorial";
            SqlDataAdapter add = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            add.Fill(dt);
            return dt;
        }
    }
}
