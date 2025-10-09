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
    public class Devolucion
    {
        private int idDevolucion;
        private DateTime fecha;
        private string causa;
        private string estadoEntrega;
        private int id_Prestamo;

        public int IdDevolucion { get => idDevolucion; set => idDevolucion = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }
        public string Causa { get => causa; set => causa = value; }
        public string EstadoEntrega { get => estadoEntrega; set => estadoEntrega = value; }
        public int Id_Prestamo { get => id_Prestamo; set => id_Prestamo = value; }

        public static DataTable CargarDevoluciones()
        {
            SqlConnection con = Conexion.Conectar();
            string comando = "Select *from CargaDevoluciones;";
            SqlDataAdapter add = new SqlDataAdapter(comando, con);
            DataTable dt = new DataTable();
            add.Fill(dt);
            return dt;
        }
    }
}
