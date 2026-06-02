using Capa.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Negocios
{
    public class LoginBL
    {
        LoginDAL dal = new LoginDAL();

        public Login Validar(string usuario, string clave)
        {
            return dal.Validar(usuario, clave);
        }
    }
}
