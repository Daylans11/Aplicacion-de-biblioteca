using Capa.Entidades;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Capa.Entidades.Libros;

namespace Capa.Datos
{
    public class LibrosDAL
    {
        private readonly string conexion =
            ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

        // =============================================
        // LISTAR
        // =============================================
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_listarlibros", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            return tabla;
        }

        // =============================================
        // INSERTAR
        // =============================================
        public void Insertar(Libro l)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_insertar_libro", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@titulo_libro", l.titulo_libro);
                cmd.Parameters.AddWithValue("@id_genero", l.id_genero);
                cmd.Parameters.AddWithValue("@id_autor", l.id_autor);
                cmd.Parameters.AddWithValue("@isbn", l.isbn);
                cmd.Parameters.AddWithValue("@cant_paginas", l.cant_paginas);
                cmd.Parameters.AddWithValue("@id_ubicacion", l.id_ubicacion);
                cmd.Parameters.AddWithValue("@stock", l.stock);
                cmd.Parameters.AddWithValue("@id_usuario", l.id_usuario);
                cmd.Parameters.AddWithValue("@estado", l.estado);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // =============================================
        // ACTUALIZAR
        // =============================================
        public void Actualizar(Libro l)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_actualizar_libro", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_libro", l.id_libro);
                cmd.Parameters.AddWithValue("@titulo_libro", l.titulo_libro);
                cmd.Parameters.AddWithValue("@id_genero", l.id_genero);
                cmd.Parameters.AddWithValue("@id_autor", l.id_autor);
                cmd.Parameters.AddWithValue("@isbn", l.isbn);
                cmd.Parameters.AddWithValue("@cant_paginas", l.cant_paginas);
                cmd.Parameters.AddWithValue("@id_ubicacion", l.id_ubicacion);
                cmd.Parameters.AddWithValue("@stock", l.stock);
                cmd.Parameters.AddWithValue("@estado", l.estado);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // =============================================
        // ELIMINAR
        // =============================================
        public void Eliminar(int idLibro)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_eliminar_libro", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id_libro", idLibro);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
