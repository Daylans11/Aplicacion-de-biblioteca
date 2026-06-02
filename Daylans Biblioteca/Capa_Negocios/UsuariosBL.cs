using Capa.Datos;
using Capa.Entidades;
using System.Collections.Generic;

namespace Capa.Negocios
{
    public class UsuariosBL
    {
        UsuariosDAL datos = new UsuariosDAL();

        public List<Usuarios> Listar()
        {
            return datos.Listar();
        }

        public void Insertar(Usuarios u)
        {
            datos.Insertar(u);
        }

        public void Actualizar(Usuarios u)
        {
            datos.Actualizar(u);
        }

        public void Eliminar(int id)
        {
            datos.Eliminar(id);
        }
    }
}