using Capa.Datos;
using Capa.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Negocios
{
    public class LectoresBL
    {
        LectoresDAL dal = new LectoresDAL();

        LectoresDAL d = new LectoresDAL();

        public DataTable Listar()
        {
            return d.Listar();
        }

        public void Insertar(Lectores l)
        {
            dal.Insertar(l);
        }

        public void Actualizar(Lectores l)
        {
            dal.Actualizar(l);
        }

        public void Eliminar(int id)
        {
            d.Eliminar(id);
        }
    }
}
