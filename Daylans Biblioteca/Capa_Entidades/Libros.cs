using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Entidades
{
    public class Libros
    {
        public class Libro
        {
            public int id_libro { get; set; }
            public string titulo_libro { get; set; }
            public int id_genero { get; set; }
            public int id_autor { get; set; }
            public string isbn { get; set; }
            public int cant_paginas { get; set; }
            public int id_ubicacion { get; set; }
            public int stock { get; set; }
            public int id_usuario { get; set; }
            public DateTime fecha_creacion { get; set; }
            public bool estado { get; set; }
        }
    }
}
