using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Entidades
{
    public class Usuarios
    {
            public int IdUsuario { get; set; }
            public string NombreUsuario { get; set; }
            public string Email { get; set; }
            public string Telefono { get; set; }
            public string Usuario { get; set; }
            public string Clave { get; set; }
            public int IdRol { get; set; }
            public bool Estado { get; set; }
        }
    }
