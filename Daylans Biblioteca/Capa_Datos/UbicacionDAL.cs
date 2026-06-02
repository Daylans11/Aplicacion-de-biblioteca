using Capa.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capa.Datos
{
    public class UbicacionDAL
    {
        private string conexion = "Server=DESKTOP-ICARL7K\\SQLEXPRESS;Database=Biblioteca;Trusted_Connection=True;";

        // 🔸 Insertar
        public void InsertarUbicacion(Ubicacion obj)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_insertar_ubicacion", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@pasillo", obj.Pasillo);
                cmd.Parameters.AddWithValue("@estanteria", obj.Estanteria);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // 🔸 Listar
        public DataTable ListarUbicaciones()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_listar_ubicaciones", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }

            return tabla;
        }

        // 🔸 Buscar
        public DataTable BuscarUbicacion(string texto)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_buscar_ubicacion", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@texto", texto);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabla);
            }

            return tabla;
        }

        // 🔸 Actualizar
        public void ActualizarUbicacion(string pasilloActual, string estanteriaActual, Ubicacion obj)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_actualizar_ubicacion", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@pasillo_actual", pasilloActual);
                cmd.Parameters.AddWithValue("@estanteria_actual", estanteriaActual);
                cmd.Parameters.AddWithValue("@pasillo_nuevo", obj.Pasillo);
                cmd.Parameters.AddWithValue("@estanteria_nueva", obj.Estanteria);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // 🔸 Eliminación lógica
        public void EliminarUbicacion(string pasillo, string estanteria)
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_ubicacion", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@pasillo", pasillo);
                cmd.Parameters.AddWithValue("@estanteria", estanteria);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

