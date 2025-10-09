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
    public class Autor
    {
        private int idAutor;
        private string nombre;

        public int IdAutor { get => idAutor; set => idAutor = value; }
        public string Nombre { get => nombre; set => nombre = value; }

        public static DataTable CargarAutores()
        {
            SqlConnection con = Conexion.Conectar();
            string comando = "Select idAutor as Código, nombre as Nombre, apellido as Apellido, fechaNacimiento \r\nas [Fecha de Nacimiento], nacionalidad as Nacionalidad from Autor";
            SqlDataAdapter add = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            add.Fill(dt);
            return dt;
        }
    }
}
