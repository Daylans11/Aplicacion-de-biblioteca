using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Entidades
{
    public class Lectores
    {
        public int IdLector { get; set; }
        public string nombre_lector { get; set; }
        public string DireccionLector { get; set; }
        public string TelefonoLector { get; set; }
        public string EmailLector { get; set; }
        public bool Estado { get; set; }
    }
}
