using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Entidades
{
        public class Ubicacion
        {
            public int IdUbicacion { get; set; }
            public string Pasillo { get; set; }
            public string Estanteria { get; set; }
            public bool Estado { get; set; }

            public Ubicacion()
            {
            }

            public Ubicacion(int idUbicacion, string pasillo, string estanteria, bool estado)
            {
                this.IdUbicacion = idUbicacion;
                this.Pasillo = pasillo;
                this.Estanteria = estanteria;
                this.Estado = estado;
            }
        }
    }

