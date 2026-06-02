using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Entidades
{
    public class DetallePrestamo
    {
        public int id_detalle { get; set; }
        public int id_prestamo { get; set; }
        public int id_libro { get; set; }
    }
}
