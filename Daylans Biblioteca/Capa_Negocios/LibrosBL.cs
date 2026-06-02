using Capa.Datos;
using Capa.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Capa.Entidades.Libros;

namespace Capa.Negocios
{
    public class LibrosBL
    {
        private readonly LibrosDAL dal = new LibrosDAL();

        public DataTable Listar()
        {
            return dal.Listar();
        }

        public void Insertar(Libro l)
        {
            if (string.IsNullOrWhiteSpace(l.titulo_libro))
                throw new ArgumentException("El título del libro es requerido.");

            if (l.id_genero <= 0)
                throw new ArgumentException("Selecciona un género.");

            if (l.id_autor <= 0)
                throw new ArgumentException("Selecciona un autor.");

            if (l.id_ubicacion <= 0)
                throw new ArgumentException("Selecciona una ubicación.");

            dal.Insertar(l);
        }

        public void Actualizar(Libro l)
        {
            if (l.id_libro <= 0)
                throw new ArgumentException("El libro no es válido.");

            if (string.IsNullOrWhiteSpace(l.titulo_libro))
                throw new ArgumentException("El título del libro es requerido.");

            dal.Actualizar(l);
        }

        public void Eliminar(int idLibro)
        {
            if (idLibro <= 0)
                throw new ArgumentException("El libro no es válido.");

            dal.Eliminar(idLibro);
        }
    }
}

