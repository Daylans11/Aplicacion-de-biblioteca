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
    public class AutorDAL
    {

        private readonly string conexion = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

        public void InsertarAutor(Autor autor)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_insertar_autor", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre_autor", autor.NombreAutor);
                cmd.Parameters.AddWithValue("@pais", autor.Pais);
                cmd.Parameters.AddWithValue("@email", autor.Email);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable ListarAutores()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_listar_autores", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }

            return tabla;
        }

        public DataTable BuscarAutor(string nombre)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_buscar_autor_nombre", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre_autor", nombre);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }

            return tabla;
        }

        public void ActualizarAutor(string nombreActual, Autor autor)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_actualizar_autor", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre_actual", nombreActual);
                cmd.Parameters.AddWithValue("@nombre_nuevo", autor.NombreAutor);
                cmd.Parameters.AddWithValue("@pais", autor.Pais);
                cmd.Parameters.AddWithValue("@email", autor.Email);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarAutor(string nombre)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_autor", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre_autor", nombre);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
