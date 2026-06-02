using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Entidades
{
    public class Autor
    {
            public int IdAutor { get; set; }
            public string NombreAutor { get; set; }
            public string Pais { get; set; }
            public string Email { get; set; }
            public bool Estado { get; set; }
            public string NombreLibro { get; set; } = string.Empty;
        public Autor()
            {
            }

            public Autor(int idAutor, string nombreAutor, string pais, string email, bool estado)
            {
                this.IdAutor = idAutor;
                this.NombreAutor = nombreAutor;
                this.Pais = pais;
                this.Email = email;
                this.Estado = estado;
            }
        }
    }

