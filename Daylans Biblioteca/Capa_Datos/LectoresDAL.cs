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

    public class LectoresDAL
    {
        int idSeleccionado = 0;
        string conexion = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

        public DataTable Listar()
        {
            DataTable dt = new DataTable();

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlDataAdapter da = new SqlDataAdapter("sp_listar_lectores", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.Fill(dt);
            }

            return dt;
        }

        public void Insertar(Lectores l)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_insertar_lector", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@nombre", l.nombre_lector);
                cmd.Parameters.AddWithValue("@direccion", l.DireccionLector);
                cmd.Parameters.AddWithValue("@telefono", l.TelefonoLector);
                cmd.Parameters.AddWithValue("@email", l.EmailLector);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Lectores l)
          {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_actualizar_lector", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id", l.IdLector);
                cmd.Parameters.AddWithValue("@nombre", l.nombre_lector);
                cmd.Parameters.AddWithValue("@direccion", l.DireccionLector);
                cmd.Parameters.AddWithValue("@telefono", l.TelefonoLector);
                cmd.Parameters.AddWithValue("@email", l.EmailLector);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }



        public void Eliminar(int id)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_lector", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Clear(); // opcional pero seguro
                cmd.Parameters.AddWithValue("@id", id); // 🔥 SOLO ESTE

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

