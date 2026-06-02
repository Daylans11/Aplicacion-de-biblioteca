using Capa.Entidades;
using Capa.Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Capa.Negocios.GenerosBL;

namespace Capa.Negocios
{
    public class GenerosBL
    {
            GenerosDAL dal = new GenerosDAL();

            public List<Generos> Listar()
            {
                return dal.Listar();
            }

            public void Insertar(Generos g)
            {
                dal.Insertar(g);
            }

        public List<Generos> Buscar(string texto)
        {
            return dal.Buscar(texto);
        }

        public void Actualizar(Generos g)
            {
                dal.Actualizar(g);
            }

            public void Eliminar(int id)
            {
                dal.Eliminar(id);
            }
        }
}
