using Capa.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Negocios
{
    public class RolesBL
    {
        RolesDAL dal = new RolesDAL();

        public List<Roles> Listar()
        {
            return dal.Listar();
        }

        public void Insertar(Roles r)
        {
            dal.Insertar(r);
        }

        public void Actualizar(Roles r)
        {
            dal.Actualizar(r);
        }

        public void Eliminar(int id)
        {
            dal.Eliminar(id);
        }
    }
}
