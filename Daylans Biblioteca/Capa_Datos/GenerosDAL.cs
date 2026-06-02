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
    public class GenerosDAL
    {
        private readonly string conexion = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

        public List<Generos> Listar()
        {
            List<Generos> lista = new List<Generos>();

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_listar_generos", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Generos()
                    {
                        IdGenero = Convert.ToInt32(dr["id_genero"]),
                        NombreGenero = dr["nombre_genero"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Estado = Convert.ToBoolean(dr["estado"])
                    });
                }
            }

            return lista;
        }


        public List<Generos> Buscar(string texto)
        {
            List<Generos> lista = new List<Generos>();

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_buscar_genero", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@texto", texto);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Generos()
                    {
                        IdGenero = Convert.ToInt32(dr["id_genero"]),
                        NombreGenero = dr["nombre_genero"].ToString(),
                        Descripcion = dr["descripcion"].ToString(),
                        Estado = Convert.ToBoolean(dr["estado"])
                    });
                }
            }

            return lista;
        }
        public void Insertar(Generos g)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_insertar_genero", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre_genero", g.NombreGenero);
                cmd.Parameters.AddWithValue("@descripcion", g.Descripcion);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_genero", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_genero", id);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Generos g)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_actualizar_genero", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id_genero", g.IdGenero);
                cmd.Parameters.AddWithValue("@nombre_genero", g.NombreGenero);
                cmd.Parameters.AddWithValue("@descripcion", g.Descripcion);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
