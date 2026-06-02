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
    public class Detalle_PrestamosBL  // 🔥 UNA SOLA CLASE, sin anidar
    {
        private readonly DetallePrestamoDal dal = new DetallePrestamoDal();

        public void InsertarDetalle(DetallePrestamo d)
        {
            if (d.id_prestamo <= 0)
                throw new ArgumentException("El préstamo no es válido.");

            if (d.id_libro <= 0)
                throw new ArgumentException("El libro no es válido.");

            dal.InsertarDetalle(d);
        }

        public void InsertarDetalles(int idPrestamo, List<DetallePrestamo> detalles)
        {
            if (detalles == null || detalles.Count == 0)
                throw new ArgumentException("Debe agregar al menos un libro.");

            foreach (DetallePrestamo item in detalles)
            {
                item.id_prestamo = idPrestamo;
                dal.InsertarDetalle(item);
            }
        }

        public DataTable MostrarDetalle(int idPrestamo)
        {
            if (idPrestamo <= 0)
                throw new ArgumentException("El préstamo no es válido.");

            return dal.MostrarDetalle(idPrestamo);
        }

        public DataTable ReportePorPrestamo(int idPrestamo)
        {
            if (idPrestamo <= 0)
                throw new ArgumentException("El préstamo no es válido.");

            return dal.ReportePorPrestamo(idPrestamo);
        }
    }  // 🔥 SOLO UN CIERRE DE LLAVE AQUÍ
}