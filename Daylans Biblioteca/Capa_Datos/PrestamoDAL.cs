using Capa.Datos;
using Capa.Entidades;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Capa.Datos
{
    public class PrestamoDAL
    {
        private readonly string conexion =
            ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

        // =============================================
        // 1. INSERTAR PRÉSTAMO — retorna el id generado
        // =============================================
        public int InsertarPrestamo(Prestamo p)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_insertar_prestamo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@fecha", p.fecha_prestamo);
                cmd.Parameters.AddWithValue("@id_lector", p.id_lector);
                cmd.Parameters.AddWithValue("@fecha_entrega", p.fecha_entrega);
                cmd.Parameters.AddWithValue("@fecha_devolucion", p.fecha_devolucion);
                cmd.Parameters.AddWithValue("@id_usuario", p.id_usuario);
                cmd.Parameters.AddWithValue("@estado", p.estado);

                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // =============================================
        // 2. INSERTAR DETALLE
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
        // 3. MOSTRAR TODOS LOS PRÉSTAMOS
        // =============================================
        public DataTable MostrarPrestamos()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_MostrarPrestamos", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            return tabla;
        }

        // =============================================
        // 4. MOSTRAR DETALLE DE UN PRÉSTAMO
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
        // 5. REGISTRAR DEVOLUCIÓN
        // =============================================
        public void RegistrarDevolucion(int idPrestamo)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_RegistrarDevolucion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_prestamo", idPrestamo);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // =============================================
        // 6. REPORTE / FACTURA POR PRÉSTAMO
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