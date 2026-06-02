using Capa.Datos;
using Capa.Entidades;
using System.Collections.Generic;
using System.Data;

namespace CapaNegocios
{
    public class PrestamoBL
    {
        private readonly PrestamoDAL dal = new PrestamoDAL();

        public int InsertarPrestamo(Prestamo p, List<DetallePrestamo> detalles)
        {
            int idPrestamo = dal.InsertarPrestamo(p);

            foreach (DetallePrestamo item in detalles)
            {
                item.id_prestamo = idPrestamo;
                dal.InsertarDetalle(item);
            }

            return idPrestamo;
        }

        public void RegistrarDevolucion(int idPrestamo)
        {
            dal.RegistrarDevolucion(idPrestamo);
        }

        public DataTable MostrarPrestamos()
        {
            return dal.MostrarPrestamos();
        }

        public DataTable MostrarDetalle(int idPrestamo)
        {
            return dal.MostrarDetalle(idPrestamo);
        }

        public DataTable ReportePorPrestamo(int idPrestamo)
        {
            return dal.ReportePorPrestamo(idPrestamo);
        }
    }
}