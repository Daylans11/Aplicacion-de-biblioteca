using Capa.Datos;
using Capa.Entidades;
using System.Data;

namespace Capa.Negocios
{
    public class UbicacionBL
    {
        UbicacionDAL dal = new UbicacionDAL();

        // Insertar
        public void InsertarUbicacion(Ubicacion obj)
        {
            dal.InsertarUbicacion(obj);
        }

        // Listar
        public DataTable ListarUbicaciones()
        {
            return dal.ListarUbicaciones();
        }

        // Buscar
        public DataTable BuscarUbicacion(string texto)
        {
            return dal.BuscarUbicacion(texto);
        }

        // Actualizar
        public void ActualizarUbicacion(string pasilloActual, string estanteriaActual, Ubicacion obj)
        {
            dal.ActualizarUbicacion(pasilloActual, estanteriaActual, obj);
        }

        // Eliminar
        public void EliminarUbicacion(string pasillo, string estanteria)
        {
            dal.EliminarUbicacion(pasillo, estanteria);
        }
    }
}