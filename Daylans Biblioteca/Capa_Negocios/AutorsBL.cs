using Capa.Datos;
using Capa.Entidades;
using System.Data;

namespace Capa.Negocios
{
    public class AutorBL
    {
        AutorDAL dal = new AutorDAL();

        public void InsertarAutor(Autor autor)
        {
            dal.InsertarAutor(autor);
        }

        public DataTable ListarAutores()
        {
            return dal.ListarAutores();
        }

        public DataTable BuscarAutor(string nombre)
        {
            return dal.BuscarAutor(nombre);
        }

        public void ActualizarAutor(string nombreActual, Autor autor)
        {
            dal.ActualizarAutor(nombreActual, autor);
        }

        public void EliminarAutor(string nombre)
        {
            dal.EliminarAutor(nombre);
        }
    }
}