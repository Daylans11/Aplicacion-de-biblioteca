using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Entidades
{
    public class Prestamo
    {
        public int id_prestamo { get; set; }
        public DateTime fecha_prestamo { get; set; }
        public int id_lector { get; set; }
        public DateTime fecha_entrega { get; set; }
        public DateTime fecha_devolucion { get; set; }
        public int id_usuario { get; set; }
        public string estado { get; set; }
    }

}

