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
    public class Rol
    {
        private int idRol;
        private string nombreRol;
        private string descripcionRol;

        public int IdRol { get => idRol; set => idRol = value; }
        public string NombreRol { get => nombreRol; set => nombreRol = value; }
        public string DescripcionRol { get => descripcionRol; set => descripcionRol = value; }

       
    }
}
