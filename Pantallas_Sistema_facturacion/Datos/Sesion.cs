using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pantallas_Sistema_facturacion.Datos
{
    // Clase estática para almacenar la sesión del usuario actual en la aplicación.
    public static class Sesion
    {
        public static string UsuarioActual { get; set; } = "";
        public static string NombreEmpleado { get; set; } = "";
        public static string RolActual { get; set; } = "";
    }
}
