using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.Entidades
{
    public class Usuario
    {
        private int idUsuario;
        private string nombre;
        private string apellido;
        private string dui;
        private DateTime fechaNacimiento;
        private string correo;
        private string direccion;
        private string contrasenia;
        private int cantidadPrestamos;
        private int id_rol;

        public int IdUsuario { get => idUsuario; set => idUsuario = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public string Dui { get => dui; set => dui = value; }
        public DateTime FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }
        public string Correo { get => correo; set => correo = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public string Contrasenia { get => contrasenia; set => contrasenia = value; }
        public int CantidadPrestamos { get => cantidadPrestamos; set => cantidadPrestamos = value; }
        public int Id_rol { get => id_rol; set => id_rol = value; }
    }
}
