using Capa.Entidades;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Datos
{
    public class DetallePrestamoDal
    {
        // 🔥 ESTA LÍNEA ES LA QUE FALTABA
        private readonly string conexion =
            ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

        // =============================================
        // INSERTAR DETALLE
        // =============================================
        public void InsertarDetalle(DetallePrestamo d)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_InsertarDetallePrestamo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_prestamo", d.id_prestamo);
                cmd.Parameters.AddWithValue("@id_libro", d.id_libro);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // =============================================
        // MOSTRAR DETALLE POR PRÉSTAMO
        // =============================================
        public DataTable MostrarDetalle(int idPrestamo)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_MostrarDetallePrestamo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_prestamo", idPrestamo);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            return tabla;
        }

        // =============================================
        // REPORTE / FACTURA POR PRÉSTAMO
        // =============================================
        public DataTable ReportePorPrestamo(int idPrestamo)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_FacturaPrestamo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_prestamo", idPrestamo);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            return tabla;
        }
    }
}

